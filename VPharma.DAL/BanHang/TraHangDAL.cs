// Lớp truy cập dữ liệu TraHangDAL
// Chức năng:
// - Đọc tham số hệ thống, tra cứu hóa đơn và chi tiết hóa đơn cho FrmTraHang.
// - Lưu phiếu trả trong một giao dịch: thêm PhieuTraHang, ChiTietTraHang, tăng số lượng đã trả,
//   nhập lại kho các dòng nguyên vẹn và trừ điểm tích lũy của khách.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class TraHangDAL
    {
        private const string TienToSoPhieu = "TH";
        private const string TenKhachLe = "Khách lẻ";

        // Giá trị tham số trong ThamSoHeThong; không có thì trả về giá trị mặc định.
        public string LayThamSo(string maThamSo, string macDinh)
        {
            const string sql = "SELECT TOP 1 GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";
            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaThamSo", maThamSo));
            if (giaTri == null || giaTri == DBNull.Value) return macDinh;
            return Convert.ToString(giaTri);
        }

        // Hóa đơn theo số hóa đơn kèm tên khách (khách lẻ khi không gắn khách hàng); không có thì trả về null.
        public HoaDonTraDTO LayHoaDon(string soHoaDon)
        {
            const string sql = @"
                SELECT h.MaHoaDon, h.SoHoaDon, h.NgayLap, h.MaKhachHang, k.HoTen, h.TrangThai
                FROM dbo.HoaDon h
                LEFT JOIN dbo.KhachHang k ON k.MaKhachHang = h.MaKhachHang
                WHERE h.SoHoaDon = @SoHoaDon";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@SoHoaDon", soHoaDon));
            if (dt.Rows.Count == 0) return null;
            return MapHoaDon(dt.Rows[0]);
        }

        // Chi tiết hóa đơn; đơn giá hoàn chia theo tỷ lệ số tiền khách thực trả sau mọi khoản giảm.
        public List<ChiTietTraDTO> LayChiTiet(int maHoaDon)
        {
            const string sql = @"
                SELECT ct.MaCTHD, ct.MaLo, s.TenSanPham, s.LaThuocKeDon,
                       ct.SoLuong, ct.SoLuongDaTra, ct.SoLuong * ct.DonGia - ct.TienGiam AS ThanhTien
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN dbo.SanPham s ON s.MaSanPham = l.MaSanPham
                WHERE ct.MaHoaDon = @MaHoaDon
                ORDER BY ct.MaCTHD";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@MaHoaDon", maHoaDon));

            const string sqlKhachTra = "SELECT TongThanhToan FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon";
            object khachTra = DataProvider.Instance.ExecuteScalar(sqlKhachTra, new SqlParameter("@MaHoaDon", maHoaDon));
            if (khachTra == null || khachTra == DBNull.Value)
                throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            decimal khachDaTra = Convert.ToDecimal(khachTra);

            decimal tongCacDong = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongCacDong += Convert.ToDecimal(row["ThanhTien"]);
            }

            var ketQua = new List<ChiTietTraDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapChiTiet(row, khachDaTra, tongCacDong));
            }
            return ketQua;
        }

        // Lưu phiếu trả hàng trong một giao dịch; trả về số phiếu vừa tạo.
        public string LuuPhieuTra(HoaDonTraDTO hd, List<ChiTietTraDTO> dsTra, string lyDo,
                                  decimal tongTienHoan, int diemThuHoi, int maNhanVien, string tinhTrangNguyenVen)
        {
            if (hd == null) throw new ArgumentNullException("hd");
            if (dsTra == null) throw new ArgumentNullException("dsTra");

            string soPhieu = null;
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                // 1. Sinh số phiếu trong giao dịch, khóa bảng để hai máy lưu cùng lúc không trùng số.
                const string sqlSoLonNhat = "SELECT MAX(SoPhieu) FROM dbo.PhieuTraHang WITH (UPDLOCK, HOLDLOCK)";
                soPhieu = TaoSoPhieuKeTiep(DataProvider.Instance.ExecuteScalar(conn, tran, sqlSoLonNhat));

                // 2. Thêm PhieuTraHang, lấy MaPhieuTra bằng SCOPE_IDENTITY().
                const string sqlPhieu = @"
                    INSERT INTO dbo.PhieuTraHang (SoPhieu, MaHoaDon, MaNhanVien, NgayTra, TongTienHoan, DiemThuHoi, LyDo)
                    VALUES (@SoPhieu, @MaHoaDon, @MaNhanVien, @NgayTra, @TongTienHoan, @DiemThuHoi, @LyDo);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                int maPhieuTra = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlPhieu,
                    new SqlParameter("@SoPhieu", soPhieu),
                    new SqlParameter("@MaHoaDon", hd.MaHoaDon),
                    new SqlParameter("@MaNhanVien", maNhanVien),
                    new SqlParameter("@NgayTra", DateTime.Now),
                    new SqlParameter("@TongTienHoan", tongTienHoan),
                    new SqlParameter("@DiemThuHoi", diemThuHoi),
                    new SqlParameter("@LyDo", lyDo)));

                // 3. Mỗi dòng trả: thêm chi tiết, tăng số đã trả, nhập lại kho nếu hàng nguyên vẹn.
                foreach (ChiTietTraDTO dong in dsTra)
                {
                    bool nguyenVen = dong.TinhTrang == tinhTrangNguyenVen;

                    const string sqlChiTiet = @"
                        INSERT INTO dbo.ChiTietTraHang (MaPhieuTra, MaCTHD, SoLuongTra, TienHoan, TinhTrangHang, DaNhapLaiKho)
                        VALUES (@MaPhieuTra, @MaCTHD, @SoLuongTra, @TienHoan, @TinhTrangHang, @DaNhapLaiKho)";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlChiTiet,
                        new SqlParameter("@MaPhieuTra", maPhieuTra),
                        new SqlParameter("@MaCTHD", dong.MaCTHD),
                        new SqlParameter("@SoLuongTra", dong.SoLuongTra),
                        new SqlParameter("@TienHoan", dong.TienHoan),
                        new SqlParameter("@TinhTrangHang", dong.TinhTrang),
                        new SqlParameter("@DaNhapLaiKho", nguyenVen));

                    // Chỉ tăng khi tổng đã trả không vượt số đã mua; máy khác vừa trả trước thì hoàn tác.
                    const string sqlDaTra = @"
                        UPDATE dbo.ChiTietHoaDon
                        SET SoLuongDaTra = SoLuongDaTra + @SoLuongTra
                        WHERE MaCTHD = @MaCTHD AND SoLuongDaTra + @SoLuongTra <= SoLuong";
                    int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlDaTra,
                        new SqlParameter("@SoLuongTra", dong.SoLuongTra),
                        new SqlParameter("@MaCTHD", dong.MaCTHD));
                    if (soDong == 0)
                        throw new InvalidOperationException("Số lượng trả của \"" + dong.TenSanPham
                            + "\" vượt quá số đã mua. Hãy tra cứu lại hóa đơn.");

                    if (nguyenVen)
                    {
                        const string sqlCongTon = "UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaLo = @MaLo";
                        int soDongLo = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlCongTon,
                            new SqlParameter("@SoLuong", dong.SoLuongTra),
                            new SqlParameter("@MaLo", dong.MaLo));
                        if (soDongLo == 0)
                            throw new InvalidOperationException("Không tìm thấy lô hàng để nhập lại kho.");
                    }
                }

                // 4. Thu hồi điểm tích lũy đã cộng cho phần hàng trả, không để điểm âm.
                if (hd.MaKhachHang.HasValue)
                {
                    const string sqlTruDiem = @"
                        UPDATE dbo.KhachHang
                        SET DiemTichLuy = CASE WHEN DiemTichLuy > @Diem THEN DiemTichLuy - @Diem ELSE 0 END
                        WHERE MaKhachHang = @MaKhachHang";
                    int soDongKhach = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruDiem,
                        new SqlParameter("@Diem", diemThuHoi),
                        new SqlParameter("@MaKhachHang", hd.MaKhachHang.Value));
                    if (soDongKhach == 0)
                        throw new InvalidOperationException("Không tìm thấy khách hàng của hóa đơn.");
                }
            });
            return soPhieu;
        }

        // Từ số phiếu lớn nhất (hoặc NULL khi chưa có phiếu) tạo số kế tiếp: TH00001, TH00002...
        private static string TaoSoPhieuKeTiep(object soLonNhat)
        {
            if (soLonNhat == null || soLonNhat == DBNull.Value)
                return TienToSoPhieu + 1.ToString("D5");

            int so = int.Parse(Convert.ToString(soLonNhat).Substring(TienToSoPhieu.Length));
            return TienToSoPhieu + (so + 1).ToString("D5");
        }

        private static HoaDonTraDTO MapHoaDon(DataRow row)
        {
            int? maKhachHang = null;
            string tenKhach = TenKhachLe;
            if (row["MaKhachHang"] != DBNull.Value)
            {
                maKhachHang = Convert.ToInt32(row["MaKhachHang"]);
                tenKhach = Convert.ToString(row["HoTen"]);
            }

            return new HoaDonTraDTO
            {
                MaHoaDon = Convert.ToInt32(row["MaHoaDon"]),
                SoHoaDon = Convert.ToString(row["SoHoaDon"]),
                NgayLap = Convert.ToDateTime(row["NgayLap"]),
                MaKhachHang = maKhachHang,
                TenKhachHang = tenKhach,
                TrangThai = Convert.ToString(row["TrangThai"])
            };
        }

        private static ChiTietTraDTO MapChiTiet(DataRow row, decimal khachDaTra, decimal tongCacDong)
        {
            int soLuong = Convert.ToInt32(row["SoLuong"]);
            decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

            // Phần tiền khách thực trả cho dòng này, sau khi chia đều giảm giá cấp hóa đơn theo tỷ lệ.
            decimal tienThucTra = 0;
            if (tongCacDong > 0)
                tienThucTra = thanhTien * khachDaTra / tongCacDong;

            return new ChiTietTraDTO
            {
                MaCTHD = Convert.ToInt32(row["MaCTHD"]),
                MaLo = Convert.ToInt32(row["MaLo"]),
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                KeDon = Convert.ToBoolean(row["LaThuocKeDon"]),
                DaMua = soLuong,
                DaTra = Convert.ToInt32(row["SoLuongDaTra"]),
                DonGiaHoan = Math.Round(tienThucTra / soLuong, 4)
            };
        }
    }
}
