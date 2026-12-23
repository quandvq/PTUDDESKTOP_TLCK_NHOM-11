using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class TonKhoDAL
    {
        // Số ngày cảnh báo hạn dùng, lấy từ ThamSoHeThong (mặc định 90).
        public int LayNgayCanhBao()
        {
            const string sql = @"
                SELECT GiaTri
                FROM ThamSoHeThong
                WHERE MaThamSo = @MaThamSo";

            object ketQua = DataProvider.Instance.ExecuteScalar(
                sql, new SqlParameter("@MaThamSo", SqlDbType.VarChar, 50)
                { Value = "NGAY_CANH_BAO_HSD" });

            int soNgay;
            if (ketQua != null && ketQua != DBNull.Value &&
                int.TryParse(Convert.ToString(ketQua), out soNgay))
                return soNgay;

            return 90;
        }

        // Danh sách nhóm cho combobox.
        public List<NhomDTO> LayDanhSachNhom()
        {
            const string sql = @"
                SELECT MaNhom, TenNhom
                FROM NhomSanPham
                ORDER BY TenNhom";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            List<NhomDTO> danhSach = new List<NhomDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new NhomDTO
                {
                    MaNhom = Convert.ToInt32(row["MaNhom"]),
                    TenNhom = Convert.ToString(row["TenNhom"])
                });
            }
            return danhSach;
        }

        // Tham số tìm kiếm dùng chung cho các tab (mỗi lần gọi tạo mảng mới, không dùng lại SqlParameter).
        // Chọn nhóm cha sẽ bao gồm sản phẩm thuộc nhóm con trực tiếp.
        // @Ngay là ngày hôm nay của máy chạy ứng dụng, để khớp với TonKhoBLL (tính số ngày còn theo DateTime.Today).
        private SqlParameter[] TaoThamSoLoc(string tuKhoa, int? maNhom, params SqlParameter[] them)
        {
            SqlParameter pTuKhoa = new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 200);
            pTuKhoa.Value = string.IsNullOrWhiteSpace(tuKhoa)
                ? (object)DBNull.Value : tuKhoa.Trim();

            SqlParameter pMaNhom = new SqlParameter("@MaNhom", SqlDbType.Int);
            pMaNhom.Value = maNhom.HasValue
                ? (object)maNhom.Value : DBNull.Value;

            SqlParameter pNgay = new SqlParameter("@Ngay", SqlDbType.Date);
            pNgay.Value = DateTime.Today;

            var ds = new List<SqlParameter> { pTuKhoa, pMaNhom, pNgay };
            ds.AddRange(them);
            return ds.ToArray();
        }

        private string DieuKienLoc(string aliasSanPham, string aliasNhom)
        {
            return @"
                AND (@TuKhoa IS NULL
                     OR " + aliasSanPham + @".TenSanPham LIKE N'%' + @TuKhoa + N'%'
                     OR " + aliasSanPham + @".MaVach LIKE '%' + @TuKhoa + '%')
                AND (@MaNhom IS NULL
                     OR " + aliasSanPham + @".MaNhom = @MaNhom
                     OR " + aliasNhom + @".MaNhomCha = @MaNhom)";
        }

        // ===== Tab 1: Theo sản phẩm =====
        public List<TonKhoSanPhamDTO> LayTheoSanPham(string tuKhoa, int? maNhom)
        {
            string sql = @"
                SELECT
                    sp.MaSanPham,
                    sp.TenSanPham,
                    nh.TenNhom,
                    sp.MucTonToiThieu,
                    ISNULL((
                        SELECT SUM(l.SoLuongTon)
                        FROM LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham
                          AND l.HanSuDung >= @Ngay
                    ), 0) AS TonBanDuoc,
                    ISNULL((
                        SELECT SUM(l.SoLuongTon)
                        FROM LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham
                          AND l.HanSuDung < @Ngay
                    ), 0) AS TonHetHan
                FROM SanPham sp
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE sp.TrangThai = @TrangThaiDangKD
                " + DieuKienLoc("sp", "nh") + @"
                ORDER BY sp.TenSanPham";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, TaoThamSoLoc(tuKhoa, maNhom,
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDangKinhDoanh }));
            List<TonKhoSanPhamDTO> danhSach = new List<TonKhoSanPhamDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new TonKhoSanPhamDTO
                {
                    MaSanPham = Convert.ToInt32(row["MaSanPham"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    TenNhom = Convert.ToString(row["TenNhom"]),
                    MucTonToiThieu = Convert.ToInt32(row["MucTonToiThieu"]),
                    TonBanDuoc = Convert.ToInt32(row["TonBanDuoc"]),
                    TonHetHan = Convert.ToInt32(row["TonHetHan"])
                });
            }
            return danhSach;
        }

        // ===== Tab 2: Theo lô =====
        public List<TonKhoLoDTO> LayTheoLo(string tuKhoa, int? maNhom)
        {
            string sql = @"
                SELECT
                    l.MaLo,
                    sp.TenSanPham,
                    l.SoLo,
                    l.HanSuDung,
                    l.SoLuongTon,
                    l.GiaNhap,
                    (
                        SELECT MIN(pn.NgayNhap)
                        FROM ChiTietPhieuNhap ct
                        INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
                        WHERE ct.MaLo = l.MaLo
                    ) AS NgayNhap
                FROM LoHang l
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE l.SoLuongTon > 0
                " + DieuKienLoc("sp", "nh") + @"
                ORDER BY l.HanSuDung";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, TaoThamSoLoc(tuKhoa, maNhom));
            List<TonKhoLoDTO> danhSach = new List<TonKhoLoDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new TonKhoLoDTO
                {
                    MaLo = Convert.ToInt32(row["MaLo"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = Convert.ToString(row["SoLo"]),
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    NgayNhap = row["NgayNhap"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(row["NgayNhap"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                    GiaNhap = Convert.ToDecimal(row["GiaNhap"])
                });
            }
            return danhSach;
        }

        // ===== Tab 4: Lịch sử nhập – xuất =====
        // Gộp 4 nguồn trong một câu UNION ALL rồi mới lấy 200 dòng mới nhất,
        // để không sót giao dịch khi một nguồn có nhiều hơn phần được lấy riêng.
        public List<LichSuKhoDTO> LayLichSu(string tuKhoa, int? maNhom)
        {
            string loc = DieuKienLoc("sp", "nh");
            string sql = @"
                SELECT TOP 200 LS.Ngay, LS.Loai, LS.SoChungTu, LS.TenSanPham, LS.SoLo, LS.SoLuong
                FROM (
                    -- 1. Nhập kho (+)
                    SELECT pn.NgayNhap AS Ngay, N'Nhập kho' AS Loai,
                           pn.SoPhieu AS SoChungTu, sp.TenSanPham, l.SoLo, ct.SoLuong AS SoLuong
                    FROM ChiTietPhieuNhap ct
                    INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
                    INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                    INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                    INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                    WHERE 1 = 1 " + loc + @"

                    UNION ALL

                    -- 2. Bán hàng (-), chỉ hóa đơn đã thanh toán
                    SELECT hd.NgayLap, N'Bán hàng',
                           hd.SoHoaDon, sp.TenSanPham, l.SoLo, -ct.SoLuong
                    FROM ChiTietHoaDon ct
                    INNER JOIN HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                    INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                    INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                    INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                    WHERE hd.TrangThai = @TrangThaiDaThanhToan " + loc + @"

                    UNION ALL

                    -- 3. Xuất hủy (-)
                    SELECT ph.NgayLap, N'Xuất hủy',
                           ph.SoPhieu, sp.TenSanPham, l.SoLo, -ct.SoLuong
                    FROM ChiTietXuatHuy ct
                    INNER JOIN PhieuXuatHuy ph ON ph.MaPhieuHuy = ct.MaPhieuHuy
                    INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                    INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                    INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                    WHERE 1 = 1 " + loc + @"

                    UNION ALL

                    -- 4. Khách trả hàng nguyên vẹn đã nhập lại kho (+)
                    SELECT pt.NgayTra, N'Khách trả hàng',
                           pt.SoPhieu, sp.TenSanPham, l.SoLo, tr.SoLuongTra
                    FROM ChiTietTraHang tr
                    INNER JOIN PhieuTraHang pt ON pt.MaPhieuTra = tr.MaPhieuTra
                    INNER JOIN ChiTietHoaDon cthd ON cthd.MaCTHD = tr.MaCTHD
                    INNER JOIN LoHang l ON l.MaLo = cthd.MaLo
                    INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                    INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                    WHERE tr.DaNhapLaiKho = 1 " + loc + @"
                ) AS LS
                ORDER BY LS.Ngay DESC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, TaoThamSoLoc(tuKhoa, maNhom,
                new SqlParameter("@TrangThaiDaThanhToan", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDaThanhToan }));

            List<LichSuKhoDTO> ketQua = new List<LichSuKhoDTO>();
            ThemLichSu(ketQua, dt);
            return ketQua;
        }

        private void ThemLichSu(List<LichSuKhoDTO> danhSach, DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new LichSuKhoDTO
                {
                    Ngay = Convert.ToDateTime(row["Ngay"]),
                    Loai = Convert.ToString(row["Loai"]),
                    SoChungTu = Convert.ToString(row["SoChungTu"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = Convert.ToString(row["SoLo"]),
                    SoLuong = Convert.ToInt32(row["SoLuong"])
                });
            }
        }
    }
}
