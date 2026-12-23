using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class KhachHangDAL
    {
        private string TaoMauTim(string tuKhoa)
        {
            tuKhoa = tuKhoa.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + tuKhoa + "%";
        }

        public int DemKhachHang(string tuKhoa)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE HoTen LIKE @TuKhoa OR SoDienThoai LIKE @TuKhoa";
            object kq = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@TuKhoa", TaoMauTim(tuKhoa)));
            return Convert.ToInt32(kq);
        }

        public List<KhachHangDTO> LayTrang(string tuKhoa, int trang, int soDong)
        {
            string sql =
                "SELECT k.MaKhachHang, k.HoTen, k.SoDienThoai, k.NgaySinh, k.GioiTinh, k.DiaChi, k.DiemTichLuy, " +
                "  (SELECT MAX(h.NgayLap) FROM HoaDon h " +
                "   WHERE h.MaKhachHang = k.MaKhachHang AND h.TrangThai = @TrangThai) AS LanMuaGanNhat " +
                "FROM KhachHang k " +
                "WHERE k.HoTen LIKE @TuKhoa OR k.SoDienThoai LIKE @TuKhoa " +
                "ORDER BY LanMuaGanNhat DESC, k.HoTen, k.MaKhachHang " +
                "OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY";

            DataTable bang = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@TrangThai", AppConstants.TrangThaiDaThanhToan),
                new SqlParameter("@TuKhoa", TaoMauTim(tuKhoa)),
                new SqlParameter("@BoQua", (trang - 1) * soDong),
                new SqlParameter("@SoDong", soDong));

            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();
            foreach (DataRow dong in bang.Rows)
            {
                danhSach.Add(DocKhachHang(dong));
            }
            return danhSach;
        }

        private KhachHangDTO DocKhachHang(DataRow dong)
        {
            KhachHangDTO k = new KhachHangDTO();
            k.MaKhachHang = Convert.ToInt32(dong["MaKhachHang"]);
            k.HoTen = dong["HoTen"].ToString();
            k.SoDienThoai = dong["SoDienThoai"].ToString();
            if (dong["NgaySinh"] != DBNull.Value) k.NgaySinh = Convert.ToDateTime(dong["NgaySinh"]);
            if (dong["GioiTinh"] != DBNull.Value) k.GioiTinh = dong["GioiTinh"].ToString();
            if (dong["DiaChi"] != DBNull.Value) k.DiaChi = dong["DiaChi"].ToString();
            k.DiemTichLuy = Convert.ToInt32(dong["DiemTichLuy"]);
            if (dong["LanMuaGanNhat"] != DBNull.Value) k.LanMuaGanNhat = Convert.ToDateTime(dong["LanMuaGanNhat"]);
            return k;
        }

        public int TimMaTheoSDT(string soDienThoai)
        {
            string sql = "SELECT MaKhachHang FROM KhachHang WHERE SoDienThoai = @Sdt";
            object kq = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@Sdt", soDienThoai));
            if (kq == null) return 0;
            return Convert.ToInt32(kq);
        }

        public int Them(KhachHangDTO k)
        {
            string sql =
                "INSERT INTO KhachHang (HoTen, SoDienThoai, NgaySinh, GioiTinh, DiaChi) " +
                "VALUES (@HoTen, @Sdt, @NgaySinh, @GioiTinh, @DiaChi); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object kq = DataProvider.Instance.ExecuteScalar(sql,
                new SqlParameter("@HoTen", k.HoTen),
                new SqlParameter("@Sdt", k.SoDienThoai),
                new SqlParameter("@NgaySinh", (object)k.NgaySinh ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object)k.GioiTinh ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)k.DiaChi ?? DBNull.Value));
            return Convert.ToInt32(kq);
        }

        public void Sua(KhachHangDTO k)
        {
            string sql =
                "UPDATE KhachHang SET HoTen = @HoTen, SoDienThoai = @Sdt, NgaySinh = @NgaySinh, " +
                "GioiTinh = @GioiTinh, DiaChi = @DiaChi WHERE MaKhachHang = @Ma";

            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@HoTen", k.HoTen),
                new SqlParameter("@Sdt", k.SoDienThoai),
                new SqlParameter("@NgaySinh", (object)k.NgaySinh ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object)k.GioiTinh ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)k.DiaChi ?? DBNull.Value),
                new SqlParameter("@Ma", k.MaKhachHang));
        }

        public void Xoa(int maKhachHang)
        {
            string sql = "DELETE FROM KhachHang WHERE MaKhachHang = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@Ma", maKhachHang));
        }

        public int DemHoaDon(int maKhachHang)
        {
            string sql = "SELECT COUNT(*) FROM HoaDon WHERE MaKhachHang = @Ma";
            object kq = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@Ma", maKhachHang));
            return Convert.ToInt32(kq);
        }

        public List<LichSuMuaDTO> LayLichSuMua(int maKhachHang)
        {
            string sql =
                "SELECT SoHoaDon, NgayLap, TongThanhToan FROM HoaDon " +
                "WHERE MaKhachHang = @Ma AND TrangThai = @TrangThai " +
                "ORDER BY NgayLap DESC";

            DataTable bang = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Ma", maKhachHang),
                new SqlParameter("@TrangThai", AppConstants.TrangThaiDaThanhToan));

            List<LichSuMuaDTO> danhSach = new List<LichSuMuaDTO>();
            foreach (DataRow dong in bang.Rows)
            {
                LichSuMuaDTO ls = new LichSuMuaDTO();
                ls.SoHoaDon = dong["SoHoaDon"].ToString();
                ls.NgayLap = Convert.ToDateTime(dong["NgayLap"]);
                ls.TongThanhToan = Convert.ToDecimal(dong["TongThanhToan"]);
                danhSach.Add(ls);
            }
            return danhSach;
        }
    }
}