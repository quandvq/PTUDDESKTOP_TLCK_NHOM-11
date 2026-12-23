// Lớp truy cập dữ liệu XuatHuyDAL
// Chức năng:
// - Lấy các lô còn tồn để chọn hủy, sắp theo hạn sử dụng gần nhất trước.
// - Gợi ý số phiếu hủy kế tiếp (định dạng XH00001).
// - Lưu phiếu hủy trong một giao dịch: thêm PhieuXuatHuy, ChiTietXuatHuy và trừ tồn từng lô.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
{
    public class XuatHuyDAL
    {
        private const string TienToSoPhieu = "XH";

        // Các lô còn tồn (SoLuongTon > 0), hạn sử dụng gần nhất lên trước.
        public List<LoHangDTO> LayLoConTon()
        {
            const string sql = @"
                SELECT l.MaLo, l.SoLo, s.TenSanPham, l.HanSuDung, l.GiaNhap, l.SoLuongTon
                FROM dbo.LoHang l
                INNER JOIN dbo.SanPham s ON s.MaSanPham = l.MaSanPham
                WHERE l.SoLuongTon > 0
                ORDER BY l.HanSuDung, l.MaLo";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);

            var ketQua = new List<LoHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapLoHang(row));
            }
            return ketQua;
        }

        // Số phiếu hủy kế tiếp, chỉ để hiển thị; khi lưu, số phiếu được khóa lại trong giao dịch.
        public string LaySoPhieuMoi()
        {
            const string sql = "SELECT MAX(SoPhieu) FROM dbo.PhieuXuatHuy";
            return TaoSoPhieuKeTiep(DataProvider.Instance.ExecuteScalar(sql));
        }

        // Lưu phiếu hủy, chi tiết và trừ tồn từng lô trong một giao dịch.
        public void LuuPhieu(string soPhieu, DateTime ngayLap, int maNhanVien, string ghiChu,
                             decimal tongGiaTri, List<ChiTietHuyDTO> dsHuy)
        {
            if (string.IsNullOrWhiteSpace(soPhieu)) throw new ArgumentException("Số phiếu không được để trống.", "soPhieu");
            if (dsHuy == null) throw new ArgumentNullException("dsHuy");

            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                string so = soPhieu.Trim();

                // 1. Giữ khóa bảng số phiếu đến hết giao dịch; số đã có người dùng thì báo để tạo phiếu mới.
                const string sqlKhoaSoPhieu = @"
                    SELECT COUNT(1)
                    FROM dbo.PhieuXuatHuy WITH (UPDLOCK, HOLDLOCK)
                    WHERE SoPhieu = @SoPhieu";
                int daCo = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlKhoaSoPhieu,
                    new SqlParameter("@SoPhieu", so)));
                if (daCo > 0)
                    throw new InvalidOperationException("Số phiếu '" + so + "' đã được dùng. Bấm \"Phiếu mới\" để lấy số khác.");

                // 2. Thêm PhieuXuatHuy, lấy MaPhieuHuy bằng SCOPE_IDENTITY().
                const string sqlPhieu = @"
                    INSERT INTO dbo.PhieuXuatHuy (SoPhieu, NgayLap, MaNhanVien, TongGiaTri, GhiChu)
                    VALUES (@SoPhieu, @NgayLap, @MaNhanVien, @TongGiaTri, @GhiChu);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                object giaTriGhiChu = string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim();
                int maPhieuHuy = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlPhieu,
                    new SqlParameter("@SoPhieu", so),
                    new SqlParameter("@NgayLap", ngayLap),
                    new SqlParameter("@MaNhanVien", maNhanVien),
                    new SqlParameter("@TongGiaTri", tongGiaTri),
                    new SqlParameter("@GhiChu", giaTriGhiChu)));

                // 3. Mỗi dòng: trừ tồn lô (chỉ khi đủ tồn), rồi thêm ChiTietXuatHuy.
                foreach (ChiTietHuyDTO dong in dsHuy)
                {
                    const string sqlTruTon = @"
                        UPDATE dbo.LoHang
                        SET SoLuongTon = SoLuongTon - @SoLuong
                        WHERE MaLo = @MaLo AND SoLuongTon >= @SoLuong";
                    int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruTon,
                        new SqlParameter("@SoLuong", dong.SoLuong),
                        new SqlParameter("@MaLo", dong.MaLo));
                    if (soDong == 0)
                        throw new InvalidOperationException("Số lượng hủy vượt quá tồn của lô " + dong.SoLo + ".");

                    const string sqlChiTiet = @"
                        INSERT INTO dbo.ChiTietXuatHuy (MaPhieuHuy, MaLo, SoLuong, GiaNhap, LyDo)
                        VALUES (@MaPhieuHuy, @MaLo, @SoLuong, @GiaNhap, @LyDo)";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlChiTiet,
                        new SqlParameter("@MaPhieuHuy", maPhieuHuy),
                        new SqlParameter("@MaLo", dong.MaLo),
                        new SqlParameter("@SoLuong", dong.SoLuong),
                        new SqlParameter("@GiaNhap", dong.GiaNhap),
                        new SqlParameter("@LyDo", dong.LyDo));
                }
            });
        }

        // Từ số phiếu lớn nhất (hoặc NULL khi chưa có phiếu) tạo số kế tiếp: XH00001, XH00002...
        private static string TaoSoPhieuKeTiep(object soLonNhat)
        {
            if (soLonNhat == null || soLonNhat == DBNull.Value)
                return TienToSoPhieu + 1.ToString("D5");

            int so = int.Parse(Convert.ToString(soLonNhat).Substring(TienToSoPhieu.Length));
            return TienToSoPhieu + (so + 1).ToString("D5");
        }

        private static LoHangDTO MapLoHang(DataRow row)
        {
            return new LoHangDTO
            {
                MaLo = Convert.ToInt32(row["MaLo"]),
                SoLo = Convert.ToString(row["SoLo"]),
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                GiaNhap = Convert.ToDecimal(row["GiaNhap"]),
                SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
            };
        }
    }
}
