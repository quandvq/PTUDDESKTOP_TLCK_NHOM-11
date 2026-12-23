// Lớp truy cập dữ liệu BaoCaoDAL
// Chức năng:
// - Lấy số liệu cho 5 báo cáo của FrmBaoCao: doanh thu (bán và trả hàng theo ngày), doanh số theo nhân viên,
//   sản phẩm bán chạy, tồn kho theo lô, nhập hàng theo nhà cung cấp.
// - Khoảng ngày truyền vào dạng [tu, truocNgay): lấy từ đầu ngày "tu" đến trước 0 giờ ngày "truocNgay".
// - Tên thuộc tính DTO giữ nguyên vì các file RDLC bind theo tên.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class BaoCaoDAL
    {
        // Số hóa đơn và doanh thu (TongThanhToan) theo từng ngày lập, chỉ hóa đơn có trạng thái truyền vào.
        public List<DoanhThuDTO> LayBanHang(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT CAST(h.NgayLap AS DATE) AS Ngay, COUNT(1) AS SoHoaDon, SUM(h.TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon h
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY CAST(h.NgayLap AS DATE)
                ORDER BY Ngay";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, ThamSoKhoangNgay(tu, truocNgay, trangThai));

            var ketQua = new List<DoanhThuDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapBanHang(row));
            }
            return ketQua;
        }

        // Tổng tiền hoàn của phiếu trả hàng theo từng ngày trả.
        public List<DoanhThuDTO> LayTraHang(DateTime tu, DateTime truocNgay)
        {
            const string sql = @"
                SELECT CAST(p.NgayTra AS DATE) AS Ngay, SUM(p.TongTienHoan) AS TraHang
                FROM dbo.PhieuTraHang p
                WHERE p.NgayTra >= @Tu AND p.NgayTra < @TruocNgay
                GROUP BY CAST(p.NgayTra AS DATE)
                ORDER BY Ngay";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, ThamSoKhoangNgay(tu, truocNgay, null));

            var ketQua = new List<DoanhThuDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapTraHang(row));
            }
            return ketQua;
        }

        // Số hóa đơn và doanh thu theo nhân viên lập, doanh thu cao nhất lên trước.
        public List<BaoCaoNhanVienDTO> LayTheoNhanVien(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT nv.HoTen AS TenNhanVien, COUNT(1) AS SoHoaDon, SUM(h.TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon h
                INNER JOIN dbo.NhanVien nv ON nv.MaNhanVien = h.MaNhanVien
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY nv.MaNhanVien, nv.HoTen
                ORDER BY DoanhThu DESC, nv.HoTen";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, ThamSoKhoangNgay(tu, truocNgay, trangThai));

            var ketQua = new List<BaoCaoNhanVienDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapNhanVien(row));
            }
            return ketQua;
        }

        // 20 sản phẩm bán nhiều nhất theo số lượng thực bán (đã trừ phần khách trả lại).
        public List<BaoCaoBanChayDTO> LayBanChay(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT TOP 20 s.TenSanPham,
                       SUM(ct.SoLuong - ct.SoLuongDaTra) AS SoLuongBan,
                       SUM((ct.SoLuong - ct.SoLuongDaTra) * ct.DonGia) AS DoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.HoaDon h ON h.MaHoaDon = ct.MaHoaDon
                INNER JOIN dbo.LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN dbo.SanPham s ON s.MaSanPham = l.MaSanPham
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY s.MaSanPham, s.TenSanPham
                ORDER BY SoLuongBan DESC, s.TenSanPham";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, ThamSoKhoangNgay(tu, truocNgay, trangThai));

            var ketQua = new List<BaoCaoBanChayDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapBanChay(row));
            }
            return ketQua;
        }

        // Các lô còn tồn, hạn sử dụng gần nhất lên trước; giá trị tồn = số lượng × giá nhập.
        public List<BaoCaoTonKhoDTO> LayTonKho()
        {
            const string sql = @"
                SELECT s.TenSanPham, l.SoLo, l.HanSuDung, l.SoLuongTon, l.SoLuongTon * l.GiaNhap AS GiaTri
                FROM dbo.LoHang l
                INNER JOIN dbo.SanPham s ON s.MaSanPham = l.MaSanPham
                WHERE l.SoLuongTon > 0
                ORDER BY l.HanSuDung, l.MaLo";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);

            var ketQua = new List<BaoCaoTonKhoDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapTonKho(row));
            }
            return ketQua;
        }

        // Số phiếu nhập và tổng tiền nhập theo nhà cung cấp, tổng tiền cao nhất lên trước.
        public List<BaoCaoNhapHangDTO> LayNhapHang(DateTime tu, DateTime truocNgay)
        {
            const string sql = @"
                SELECT n.TenNCC, COUNT(1) AS SoPhieu, SUM(p.TongTien) AS TongTien
                FROM dbo.PhieuNhap p
                INNER JOIN dbo.NhaCungCap n ON n.MaNCC = p.MaNCC
                WHERE p.NgayNhap >= @Tu AND p.NgayNhap < @TruocNgay
                GROUP BY n.MaNCC, n.TenNCC
                ORDER BY TongTien DESC, n.TenNCC";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, ThamSoKhoangNgay(tu, truocNgay, null));

            var ketQua = new List<BaoCaoNhapHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ketQua.Add(MapNhapHang(row));
            }
            return ketQua;
        }

        // Giá trị tham số trong ThamSoHeThong; không có thì trả về null.
        public string LayThamSo(string maThamSo)
        {
            const string sql = "SELECT TOP 1 GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";
            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaThamSo", maThamSo));
            if (giaTri == null || giaTri == DBNull.Value) return null;
            return Convert.ToString(giaTri);
        }

        // Tham số khoảng ngày [@Tu, @TruocNgay) và trạng thái hóa đơn (bỏ qua khi null).
        private static SqlParameter[] ThamSoKhoangNgay(DateTime tu, DateTime truocNgay, string trangThai)
        {
            var thamSo = new List<SqlParameter>();
            thamSo.Add(new SqlParameter("@Tu", SqlDbType.DateTime) { Value = tu });
            thamSo.Add(new SqlParameter("@TruocNgay", SqlDbType.DateTime) { Value = truocNgay });
            if (trangThai != null)
                thamSo.Add(new SqlParameter("@TrangThai", trangThai));
            return thamSo.ToArray();
        }

        private static DoanhThuDTO MapBanHang(DataRow row)
        {
            return new DoanhThuDTO
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        private static DoanhThuDTO MapTraHang(DataRow row)
        {
            return new DoanhThuDTO
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                TraHang = Convert.ToDecimal(row["TraHang"])
            };
        }

        private static BaoCaoNhanVienDTO MapNhanVien(DataRow row)
        {
            return new BaoCaoNhanVienDTO
            {
                TenNhanVien = Convert.ToString(row["TenNhanVien"]),
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        private static BaoCaoBanChayDTO MapBanChay(DataRow row)
        {
            return new BaoCaoBanChayDTO
            {
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                SoLuongBan = Convert.ToInt32(row["SoLuongBan"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        private static BaoCaoTonKhoDTO MapTonKho(DataRow row)
        {
            return new BaoCaoTonKhoDTO
            {
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                SoLo = Convert.ToString(row["SoLo"]),
                HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                GiaTri = Convert.ToDecimal(row["GiaTri"])
            };
        }

        private static BaoCaoNhapHangDTO MapNhapHang(DataRow row)
        {
            return new BaoCaoNhapHangDTO
            {
                TenNCC = Convert.ToString(row["TenNCC"]),
                SoPhieu = Convert.ToInt32(row["SoPhieu"]),
                TongTien = Convert.ToDecimal(row["TongTien"])
            };
        }
    }
}
