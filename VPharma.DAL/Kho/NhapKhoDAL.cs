// Lớp truy cập dữ liệu NhapKhoDAL
// Chức năng:
// - Lấy danh sách nhà cung cấp, sản phẩm, nhân viên cho các ô chọn của FrmNhapKho.
// - Lưu phiếu nhập trong một giao dịch: khóa số phiếu, thêm PhieuNhap, tạo hoặc cộng tồn LoHang,
//   thêm ChiTietPhieuNhap. Lỗi ở bất kỳ bước nào thì hoàn tác toàn bộ.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
{
    public class NhapKhoDAL
    {
        // Nhà cung cấp đang hợp tác, sắp theo tên.
        public DataTable LayDanhSachNCC()
        {
            const string sql = @"
                SELECT MaNCC, TenNCC
                FROM dbo.NhaCungCap
                WHERE TrangThai = @TrangThai
                ORDER BY TenNCC";
            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@TrangThai", AppConstants.TrangThaiDangHopTac));
        }

        // Sản phẩm đang kinh doanh, sắp theo tên.
        public DataTable LayDanhSachSanPham()
        {
            const string sql = @"
                SELECT MaSanPham, TenSanPham, MaVach
                FROM dbo.SanPham
                WHERE TrangThai = @TrangThai
                ORDER BY TenSanPham";
            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@TrangThai", AppConstants.TrangThaiDangKinhDoanh));
        }

        // Nhân viên đang hoạt động, sắp theo họ tên.
        public DataTable LayDanhSachNhanVien()
        {
            const string sql = @"
                SELECT MaNhanVien, HoTen
                FROM dbo.NhanVien
                WHERE TrangThai = @TrangThai
                ORDER BY HoTen";
            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@TrangThai", AppConstants.TrangThaiHoatDong));
        }

        // Lưu phiếu nhập, tạo hoặc cộng tồn lô hàng trong một giao dịch; trả về MaPhieuNhap vừa tạo.
        public int LuuPhieuNhap(PhieuNhapDTO phieu)
        {
            if (phieu == null) throw new ArgumentNullException("phieu");

            int maPhieuNhap = 0;
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                string soPhieu = phieu.SoPhieu.Trim();

                // 1. Giữ khóa số phiếu đến hết giao dịch để hai máy lưu cùng lúc không trùng số.
                const string sqlKhoaSoPhieu = @"
                    SELECT COUNT(1)
                    FROM dbo.PhieuNhap WITH (UPDLOCK, HOLDLOCK)
                    WHERE SoPhieu = @SoPhieu";
                int daCo = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlKhoaSoPhieu,
                    new SqlParameter("@SoPhieu", soPhieu)));
                if (daCo > 0)
                    throw new InvalidOperationException("Số phiếu '" + soPhieu + "' đã được dùng. Hãy tạo phiếu mới rồi lưu lại.");

                // 2. Thêm PhieuNhap, lấy MaPhieuNhap bằng SCOPE_IDENTITY().
                const string sqlPhieu = @"
                    INSERT INTO dbo.PhieuNhap (SoPhieu, NgayNhap, MaNCC, SoHoaDonNCC, MaNhanVien, TongTien, GhiChu)
                    VALUES (@SoPhieu, @NgayNhap, @MaNCC, @SoHoaDonNCC, @MaNhanVien, @TongTien, @GhiChu);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                maPhieuNhap = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlPhieu,
                    new SqlParameter("@SoPhieu", soPhieu),
                    new SqlParameter("@NgayNhap", phieu.NgayNhap),
                    new SqlParameter("@MaNCC", phieu.MaNCC),
                    new SqlParameter("@SoHoaDonNCC", ChuoiHoacNull(phieu.SoHoaDonNCC)),
                    new SqlParameter("@MaNhanVien", phieu.MaNhanVien),
                    new SqlParameter("@TongTien", phieu.TongTien),
                    new SqlParameter("@GhiChu", ChuoiHoacNull(phieu.GhiChu))));

                // 3. Mỗi dòng: tạo lô mới hoặc cộng tồn lô đã có, rồi thêm ChiTietPhieuNhap.
                foreach (ChiTietNhapDTO ct in phieu.ChiTiet)
                {
                    // Tìm lô theo (MaSanPham, SoLo): chưa có thì thêm mới, đã có thì cộng tồn.
                    int maLo;
                    string soLo = ct.SoLo.Trim();

                    const string sqlTimLo = @"
                        SELECT MaLo, HanSuDung
                        FROM dbo.LoHang WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaSanPham = @MaSanPham AND SoLo = @SoLo";
                    DataTable dtLo = DataProvider.Instance.ExecuteQuery(conn, tran, sqlTimLo,
                        new SqlParameter("@MaSanPham", ct.MaSanPham),
                        new SqlParameter("@SoLo", soLo));

                    if (dtLo.Rows.Count == 0)
                    {
                        const string sqlThemLo = @"
                            INSERT INTO dbo.LoHang (MaSanPham, SoLo, NgaySanXuat, HanSuDung, GiaNhap, SoLuongTon)
                            VALUES (@MaSanPham, @SoLo, @NgaySanXuat, @HanSuDung, @GiaNhap, @SoLuongTon);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        object ngaySanXuat = ct.NgaySanXuat.HasValue ? (object)ct.NgaySanXuat.Value.Date : DBNull.Value;
                        maLo = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlThemLo,
                            new SqlParameter("@MaSanPham", ct.MaSanPham),
                            new SqlParameter("@SoLo", soLo),
                            new SqlParameter("@NgaySanXuat", ngaySanXuat),
                            new SqlParameter("@HanSuDung", ct.HanSuDung.Date),
                            new SqlParameter("@GiaNhap", ct.GiaNhap),
                            new SqlParameter("@SoLuongTon", ct.SoLuong)));
                    }
                    else
                    {
                        maLo = Convert.ToInt32(dtLo.Rows[0]["MaLo"]);
                        DateTime hanSuDungLoCu = Convert.ToDateTime(dtLo.Rows[0]["HanSuDung"]);

                        // Cùng số lô thì phải cùng hạn sử dụng, nếu không thứ tự FEFO sẽ sai.
                        if (hanSuDungLoCu.Date != ct.HanSuDung.Date)
                            throw new InvalidOperationException(string.Format(
                                "Số lô '{0}' của sản phẩm '{1}' đã có trong kho với hạn sử dụng {2:dd/MM/yyyy}, khác hạn {3:dd/MM/yyyy} vừa nhập.",
                                soLo, ct.TenSanPham, hanSuDungLoCu, ct.HanSuDung));

                        const string sqlCongTon = @"
                            UPDATE dbo.LoHang
                            SET SoLuongTon = SoLuongTon + @SoLuong,
                                GiaNhap = @GiaNhap
                            WHERE MaLo = @MaLo";
                        int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlCongTon,
                            new SqlParameter("@SoLuong", ct.SoLuong),
                            new SqlParameter("@GiaNhap", ct.GiaNhap),
                            new SqlParameter("@MaLo", maLo));
                        if (soDong == 0)
                            throw new InvalidOperationException("Không cập nhật được tồn của lô '" + soLo + "'.");
                    }

                    // Không ghi ThanhTien vì là cột tính toán PERSISTED.
                    const string sqlChiTiet = @"
                        INSERT INTO dbo.ChiTietPhieuNhap (MaPhieuNhap, MaLo, SoLuong, GiaNhap)
                        VALUES (@MaPhieuNhap, @MaLo, @SoLuong, @GiaNhap)";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlChiTiet,
                        new SqlParameter("@MaPhieuNhap", maPhieuNhap),
                        new SqlParameter("@MaLo", maLo),
                        new SqlParameter("@SoLuong", ct.SoLuong),
                        new SqlParameter("@GiaNhap", ct.GiaNhap));
                }
            });
            return maPhieuNhap;
        }

        // Chuỗi rỗng hoặc toàn khoảng trắng thì lưu NULL.
        private static object ChuoiHoacNull(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return DBNull.Value;
            return giaTri.Trim();
        }
    }
}
