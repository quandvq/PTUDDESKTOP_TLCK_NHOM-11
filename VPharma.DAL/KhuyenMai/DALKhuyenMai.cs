// Lớp truy cập dữ liệu KhuyenMaiDAL
// Chức năng:
// - Đọc danh sách chương trình khuyến mãi, voucher và sản phẩm áp dụng cho màn hình Khuyến mãi.
// - Thêm, sửa, bật/tắt chương trình khuyến mãi.
// - Cung cấp khuyến mãi đang chạy và voucher hợp lệ cho màn hình Bán hàng.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.KhuyenMai;

namespace VPharma.DAL.KhuyenMai
{
    // Lớp truy cập dữ liệu bảng KhuyenMai, KhuyenMaiSanPham và Voucher.
    public class KhuyenMaiDAL
    {
        // Lấy toàn bộ chương trình khuyến mãi kèm các cột hiển thị sẵn cho lưới, mới kết thúc xếp trước.
        public DataTable LayTatCaKhuyenMai()
        {
            const string sql = @"
                SELECT
                    MaKhuyenMai,
                    TenKhuyenMai AS [Tên chương trình],
                    LoaiApDung AS [Loại],
                    CASE
                        WHEN HinhThucGiam = N'Phần trăm' THEN CAST(CAST(GiaTriGiam AS INT) AS NVARCHAR(20)) + N'%'
                        ELSE FORMAT(GiaTriGiam, 'N0') + N'₫'
                    END AS [Giảm],
                    FORMAT(TuNgay, 'dd/MM') + N' – ' + FORMAT(DenNgay, 'dd/MM') AS [Thời gian],
                    CASE
                        WHEN DangBat = 0 THEN N'Đã tắt'
                        WHEN GETDATE() < TuNgay THEN N'Sắp diễn ra'
                        WHEN GETDATE() > DenNgay THEN N'Đã kết thúc'
                        ELSE N'Đang chạy'
                    END AS [TT],
                    LoaiApDung, HinhThucGiam, GiaTriGiam, GiamToiDa, TuNgay, DenNgay, DangBat
                FROM dbo.KhuyenMai
                ORDER BY DenNgay DESC";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Lấy toàn bộ voucher, mới kết thúc xếp trước.
        public DataTable LayTatCaVoucher()
        {
            const string sql = @"
                SELECT MaVoucher, MaCode, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu,
                       SoLuotToiDa, SoLuotDaDung, TuNgay, DenNgay, DangBat
                FROM dbo.Voucher
                ORDER BY DenNgay DESC";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Bật hoặc tắt một chương trình khuyến mãi.
        public void BatTatKhuyenMai(int maKM, bool dangBat)
        {
            const string sql = "UPDATE dbo.KhuyenMai SET DangBat = @Bat WHERE MaKhuyenMai = @Ma";

            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Bat", dangBat),
                new SqlParameter("@Ma", maKM));
        }

        // Thêm mới (MaKhuyenMai = 0) hoặc cập nhật một chương trình khuyến mãi.
        public void LuuKhuyenMai(KhuyenMaiDTO km)
        {
            string sql = km.MaKhuyenMai == 0
                ? @"INSERT INTO dbo.KhuyenMai (TenKhuyenMai, LoaiApDung, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu, TuNgay, DenNgay, DangBat)
                    VALUES (@Ten, @Loai, @HinhThuc, @GiaTri, @ToiDa, @DonMin, @Tu, @Den, @Bat)"
                : @"UPDATE dbo.KhuyenMai SET TenKhuyenMai=@Ten, LoaiApDung=@Loai, HinhThucGiam=@HinhThuc,
                    GiaTriGiam=@GiaTri, GiamToiDa=@ToiDa, DonToiThieu=@DonMin, TuNgay=@Tu, DenNgay=@Den, DangBat=@Bat
                    WHERE MaKhuyenMai=@Ma";

            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ma", km.MaKhuyenMai),
                new SqlParameter("@Ten", km.TenKhuyenMai),
                new SqlParameter("@Loai", km.LoaiApDung),
                new SqlParameter("@HinhThuc", km.HinhThucGiam),
                new SqlParameter("@GiaTri", km.GiaTriGiam),
                new SqlParameter("@ToiDa", km.GiamToiDa),
                new SqlParameter("@DonMin", km.DonToiThieu),
                new SqlParameter("@Tu", km.TuNgay.Date),
                new SqlParameter("@Den", km.DenNgay.Date),
                new SqlParameter("@Bat", km.DangBat));
        }

        // Lấy tên các sản phẩm thuộc một chương trình khuyến mãi, xếp theo tên.
        public DataTable LaySanPhamTheoKhuyenMai(int maKhuyenMai)
        {
            const string sql = @"
                SELECT sp.TenSanPham
                FROM dbo.KhuyenMaiSanPham kmsp
                INNER JOIN dbo.SanPham sp ON kmsp.MaSanPham = sp.MaSanPham
                WHERE kmsp.MaKhuyenMai = @MaKM
                ORDER BY sp.TenSanPham";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@MaKM", maKhuyenMai));
        }

        // ===== Dùng cho Bán hàng =====

        // Các KM "Sản phẩm" đang bật, còn hiệu lực hôm nay và áp dụng cho sản phẩm này.
        public DataTable LayKMSanPhamDangChay(int maSanPham)
        {
            const string sql = @"
                SELECT km.MaKhuyenMai, km.TenKhuyenMai, km.HinhThucGiam, km.GiaTriGiam, km.GiamToiDa
                FROM dbo.KhuyenMai km
                INNER JOIN dbo.KhuyenMaiSanPham kmsp ON kmsp.MaKhuyenMai = km.MaKhuyenMai
                WHERE kmsp.MaSanPham = @MaSP
                  AND km.LoaiApDung = N'Sản phẩm'
                  AND km.DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN km.TuNgay AND km.DenNgay";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@MaSP", maSanPham));
        }

        // Các KM "Đơn hàng" đang bật và còn hiệu lực hôm nay.
        public DataTable LayKMDonHangDangChay()
        {
            const string sql = @"
                SELECT MaKhuyenMai, TenKhuyenMai, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu
                FROM dbo.KhuyenMai
                WHERE LoaiApDung = N'Đơn hàng'
                  AND DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN TuNgay AND DenNgay";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Voucher dùng được: đúng mã, đang bật, còn hạn, còn lượt. Không có thì trả về null.
        public VoucherDTO LayVoucherTheoCode(string maCode)
        {
            if (string.IsNullOrWhiteSpace(maCode)) return null;

            const string sql = @"
                SELECT MaVoucher, MaCode, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu,
                       SoLuotToiDa, SoLuotDaDung, TuNgay, DenNgay, DangBat
                FROM dbo.Voucher
                WHERE MaCode = @Code
                  AND DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN TuNgay AND DenNgay
                  AND SoLuotDaDung < SoLuotToiDa";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Code", SqlDbType.VarChar, 20) { Value = maCode.Trim() });

            if (dt.Rows.Count == 0) return null;
            return MapVoucher(dt.Rows[0]);
        }

        // Chuyển một dòng bảng Voucher thành VoucherDTO.
        private static VoucherDTO MapVoucher(DataRow row)
        {
            return new VoucherDTO
            {
                MaVoucher = Convert.ToInt32(row["MaVoucher"]),
                MaCode = Convert.ToString(row["MaCode"]),
                HinhThucGiam = Convert.ToString(row["HinhThucGiam"]),
                GiaTriGiam = Convert.ToDecimal(row["GiaTriGiam"]),
                GiamToiDa = row["GiamToiDa"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(row["GiamToiDa"]),
                DonToiThieu = Convert.ToDecimal(row["DonToiThieu"]),
                SoLuotToiDa = Convert.ToInt32(row["SoLuotToiDa"]),
                SoLuotDaDung = Convert.ToInt32(row["SoLuotDaDung"]),
                TuNgay = Convert.ToDateTime(row["TuNgay"]),
                DenNgay = Convert.ToDateTime(row["DenNgay"]),
                DangBat = Convert.ToBoolean(row["DangBat"])
            };
        }
    }
}
