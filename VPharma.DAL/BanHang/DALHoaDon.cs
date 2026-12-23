// Lớp truy cập dữ liệu DALHoaDon
// Chức năng:
// - Tra cứu hóa đơn theo khoảng ngày, nhân viên, số điện thoại khách và trạng thái; xem chi tiết hóa đơn.
// - Hóa đơn đang có yêu cầu hủy chờ duyệt hiển thị trạng thái "Chờ duyệt hủy"; trạng thái này chỉ nằm ở
//   bảng YeuCauHuyHoaDon, cột HoaDon.TrangThai vẫn là "Đã thanh toán" cho đến khi được duyệt.
// - Gửi yêu cầu hủy và duyệt hủy (hoàn tồn, trừ điểm, hoàn lượt voucher) trong giao dịch.
// - Các điều kiện nghiệp vụ kiểm tra ở HoaDonBLL; DAL chỉ giữ điều kiện trong câu UPDATE để chặn hai máy làm cùng lúc.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL.BanHang
{
    // Lớp truy cập dữ liệu cho màn hình Tra cứu hóa đơn.
    public class DALHoaDon
    {
        private const string TatCa = "Tất cả";

        // Trạng thái hiển thị: hóa đơn đã thanh toán mà có yêu cầu hủy chờ duyệt thì là "Chờ duyệt hủy".
        private const string SqlTrangThaiHienThi = @"
            CASE WHEN hd.TrangThai = @DaThanhToan AND EXISTS (
                     SELECT 1 FROM dbo.YeuCauHuyHoaDon yc
                     WHERE yc.MaHoaDon = hd.MaHoaDon AND yc.TrangThai = @ChoDuyet)
                 THEN @ChoDuyetHuy ELSE hd.TrangThai END";

        // Tra cứu hóa đơn theo bộ lọc, mới nhất xếp trước.
        public DataTable TraCuuHoaDon(DateTime tuNgay, DateTime denNgay, int? maNV, string sdtKH, string trangThai)
        {
            string sql = @"
                SELECT MaHoaDon, SoHoaDon, NgayLap, TenNhanVien, TenKhachHang, TongThanhToan, PhuongThucTT, TrangThai
                FROM (
                    SELECT hd.MaHoaDon, hd.SoHoaDon, hd.NgayLap, nv.HoTen AS TenNhanVien,
                           ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
                           hd.TongThanhToan, hd.PhuongThucTT, " + SqlTrangThaiHienThi + @" AS TrangThai
                    FROM dbo.HoaDon hd
                    INNER JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                    LEFT JOIN dbo.KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                    WHERE hd.NgayLap >= @Tu AND hd.NgayLap < @TruocNgay
                      AND (@MaNV IS NULL OR hd.MaNhanVien = @MaNV)
                      AND (@SDT = '' OR kh.SoDienThoai LIKE '%' + @SDT + '%')
                ) x
                WHERE @TT = @TatCa OR x.TrangThai = @TT
                ORDER BY x.NgayLap DESC";

            object giaTriMaNV = maNV.HasValue ? (object)maNV.Value : DBNull.Value;
            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tuNgay.Date),
                new SqlParameter("@TruocNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@MaNV", giaTriMaNV),
                new SqlParameter("@SDT", sdtKH ?? ""),
                new SqlParameter("@TT", trangThai ?? TatCa),
                new SqlParameter("@TatCa", TatCa),
                new SqlParameter("@DaThanhToan", AppConstants.TrangThaiDaThanhToan),
                new SqlParameter("@ChoDuyet", AppConstants.TrangThaiChoDuyet),
                new SqlParameter("@ChoDuyetHuy", AppConstants.TrangThaiChoDuyetHuy));
        }

        // Các hóa đơn đang có yêu cầu hủy chờ duyệt (không giới hạn ngày), yêu cầu cũ nhất lên trước.
        public DataTable LayYeuCauHuyChoDuyet()
        {
            const string sql = @"
                SELECT hd.MaHoaDon, hd.SoHoaDon, hd.NgayLap, nv.HoTen AS TenNhanVien,
                       ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
                       hd.TongThanhToan, hd.PhuongThucTT, @ChoDuyetHuy AS TrangThai,
                       nvyc.HoTen AS NguoiYeuCau, yc.NgayYeuCau, yc.LyDo
                FROM dbo.YeuCauHuyHoaDon yc
                INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = yc.MaHoaDon
                INNER JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                INNER JOIN dbo.NhanVien nvyc ON yc.MaNVYeuCau = nvyc.MaNhanVien
                LEFT JOIN dbo.KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                WHERE yc.TrangThai = @ChoDuyet AND hd.TrangThai = @DaThanhToan
                ORDER BY yc.NgayYeuCau";
            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@ChoDuyetHuy", AppConstants.TrangThaiChoDuyetHuy),
                new SqlParameter("@ChoDuyet", AppConstants.TrangThaiChoDuyet),
                new SqlParameter("@DaThanhToan", AppConstants.TrangThaiDaThanhToan));
        }

        // Lấy các dòng chi tiết của một hóa đơn.
        public DataTable LayChiTietHoaDon(int maHoaDon)
        {
            const string sql = @"
                SELECT sp.TenSanPham, l.SoLo, ct.SoLuong, ct.DonGia, ct.TienGiam, ct.ThanhTien, ct.SoLuongDaTra
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN dbo.SanPham sp ON l.MaSanPham = sp.MaSanPham
                WHERE ct.MaHoaDon = @MaHD
                ORDER BY ct.MaCTHD";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@MaHD", maHoaDon));
        }

        // Trạng thái lưu trong bảng HoaDon; không có hóa đơn thì trả về null.
        public string LayTrangThaiHoaDon(int maHoaDon)
        {
            const string sql = "SELECT TrangThai FROM dbo.HoaDon WHERE MaHoaDon = @MaHD";
            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaHD", maHoaDon));
            if (giaTri == null || giaTri == DBNull.Value) return null;
            return Convert.ToString(giaTri);
        }

        // Hóa đơn đang có yêu cầu hủy chờ duyệt hay không.
        public bool CoYeuCauHuyChoDuyet(int maHoaDon)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.YeuCauHuyHoaDon WHERE MaHoaDon = @MaHD AND TrangThai = @ChoDuyet";
            object soDong = DataProvider.Instance.ExecuteScalar(sql,
                new SqlParameter("@MaHD", maHoaDon),
                new SqlParameter("@ChoDuyet", AppConstants.TrangThaiChoDuyet));
            return Convert.ToInt32(soDong) > 0;
        }

        // Tên vai trò của nhân viên; không có nhân viên thì trả về null.
        public string LayTenVaiTro(int maNhanVien)
        {
            const string sql = @"
                SELECT vt.TenVaiTro
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON vt.MaVaiTro = nv.MaVaiTro
                WHERE nv.MaNhanVien = @MaNV";
            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaNV", maNhanVien));
            if (giaTri == null || giaTri == DBNull.Value) return null;
            return Convert.ToString(giaTri);
        }

        // Gửi yêu cầu hủy: thêm một yêu cầu "Chờ duyệt"; hóa đơn giữ trạng thái "Đã thanh toán".
        public void GuiYeuCauHuy(int maHoaDon, int maNhanVien, string lyDo)
        {
            // Chỉ thêm khi hóa đơn còn "Đã thanh toán" và chưa có yêu cầu chờ duyệt (chặn hai máy gửi cùng lúc).
            const string sql = @"
                INSERT INTO dbo.YeuCauHuyHoaDon (MaHoaDon, MaNVYeuCau, NgayYeuCau, LyDo, TrangThai)
                SELECT hd.MaHoaDon, @MaNV, GETDATE(), @LyDo, @ChoDuyet
                FROM dbo.HoaDon hd WITH (UPDLOCK, HOLDLOCK)
                WHERE hd.MaHoaDon = @MaHD AND hd.TrangThai = @DaThanhToan
                  AND NOT EXISTS (SELECT 1 FROM dbo.YeuCauHuyHoaDon yc WITH (UPDLOCK, HOLDLOCK)
                                  WHERE yc.MaHoaDon = hd.MaHoaDon AND yc.TrangThai = @ChoDuyet)";
            int soDong = DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@MaHD", maHoaDon),
                new SqlParameter("@MaNV", maNhanVien),
                new SqlParameter("@LyDo", lyDo),
                new SqlParameter("@ChoDuyet", AppConstants.TrangThaiChoDuyet),
                new SqlParameter("@DaThanhToan", AppConstants.TrangThaiDaThanhToan));
            if (soDong == 0)
                throw new InvalidOperationException("Hóa đơn vừa được thay đổi ở nơi khác. Hãy tải lại danh sách.");
        }

        // Duyệt hủy hóa đơn: đổi trạng thái yêu cầu và hóa đơn, hoàn tồn lô, trừ điểm đã cộng, hoàn lượt voucher.
        public void DuyetHuyHoaDon(int maHoaDon, int maQuanLy)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                // 1. Duyệt yêu cầu đang chờ; không còn yêu cầu chờ duyệt thì hoàn tác.
                const string sqlDuyet = @"
                    UPDATE dbo.YeuCauHuyHoaDon
                    SET TrangThai = @DaDuyet, MaNVDuyet = @QL, NgayDuyet = GETDATE()
                    WHERE MaHoaDon = @MaHD AND TrangThai = @ChoDuyet";
                int soYeuCau = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlDuyet,
                    new SqlParameter("@DaDuyet", AppConstants.TrangThaiDaDuyet),
                    new SqlParameter("@QL", maQuanLy),
                    new SqlParameter("@MaHD", maHoaDon),
                    new SqlParameter("@ChoDuyet", AppConstants.TrangThaiChoDuyet));
                if (soYeuCau == 0)
                    throw new InvalidOperationException("Hóa đơn không còn yêu cầu hủy chờ duyệt.");

                // 2. Đổi hóa đơn sang "Đã hủy" chỉ khi còn "Đã thanh toán", để không hoàn tồn hai lần.
                const string sqlHuy = "UPDATE dbo.HoaDon SET TrangThai = @DaHuy WHERE MaHoaDon = @MaHD AND TrangThai = @DaThanhToan";
                int soHoaDon = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlHuy,
                    new SqlParameter("@DaHuy", AppConstants.TrangThaiDaHuy),
                    new SqlParameter("@MaHD", maHoaDon),
                    new SqlParameter("@DaThanhToan", AppConstants.TrangThaiDaThanhToan));
                if (soHoaDon == 0)
                    throw new InvalidOperationException("Hóa đơn đã bị hủy hoặc không còn ở trạng thái Đã thanh toán.");

                DataTable dtHD = DataProvider.Instance.ExecuteQuery(conn, tran,
                    "SELECT MaKhachHang, MaVoucher, DiemCong FROM dbo.HoaDon WHERE MaHoaDon = @MaHD",
                    new SqlParameter("@MaHD", maHoaDon));
                DataRow row = dtHD.Rows[0];

                // 3. Hoàn tồn toàn bộ số lượng đã bán của từng lô.
                const string sqlHoanTon = @"
                    UPDATE l SET l.SoLuongTon = l.SoLuongTon + ct.SoLuong
                    FROM dbo.LoHang l
                    INNER JOIN dbo.ChiTietHoaDon ct ON l.MaLo = ct.MaLo
                    WHERE ct.MaHoaDon = @MaHD";
                DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlHoanTon, new SqlParameter("@MaHD", maHoaDon));

                // 4. Trừ điểm đã cộng cho khách (không để âm).
                int diemCong = Convert.ToInt32(row["DiemCong"]);
                if (row["MaKhachHang"] != DBNull.Value && diemCong > 0)
                {
                    const string sqlTruDiem = @"
                        UPDATE dbo.KhachHang
                        SET DiemTichLuy = CASE WHEN DiemTichLuy >= @Diem THEN DiemTichLuy - @Diem ELSE 0 END
                        WHERE MaKhachHang = @MaKH";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruDiem,
                        new SqlParameter("@Diem", diemCong),
                        new SqlParameter("@MaKH", Convert.ToInt32(row["MaKhachHang"])));
                }

                // 5. Hoàn một lượt dùng voucher.
                if (row["MaVoucher"] != DBNull.Value)
                {
                    const string sqlHoanVC = @"
                        UPDATE dbo.Voucher
                        SET SoLuotDaDung = CASE WHEN SoLuotDaDung > 0 THEN SoLuotDaDung - 1 ELSE 0 END
                        WHERE MaVoucher = @MaVC";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlHoanVC,
                        new SqlParameter("@MaVC", Convert.ToInt32(row["MaVoucher"])));
                }
            });
        }
    }
}
