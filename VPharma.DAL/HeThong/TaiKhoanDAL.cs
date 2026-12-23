using System;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL.HeThong
{
    public class TaiKhoanDAL
    {
        public NhanVienDTO LayThongTinTheoTenDangNhap(string tenDangNhap)
        {
            const string cauLenhSql = @"
                SELECT nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.GioiTinh, nv.SoDienThoai,
                       nv.Email, nv.DiaChi, nv.NgayVaoLam, nv.TenDangNhap,
                       nv.MatKhauHash, nv.MatKhauSalt, nv.MaVaiTro, vt.TenVaiTro,
                       nv.TrangThai, nv.SoLanSaiMatKhau, nv.LanDangNhapCuoi
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON vt.MaVaiTro = nv.MaVaiTro
                WHERE nv.TenDangNhap = @TenDangNhap";

            DataTable bangDuLieu = DataProvider.Instance.ExecuteQuery(
                cauLenhSql,
                new SqlParameter("@TenDangNhap", tenDangNhap));

            if (bangDuLieu.Rows.Count == 0) return null;
            return ChuyenDongThanhNhanVien(bangDuLieu.Rows[0]);
        }

        public NhanVienDTO LayThongTinTheoMaNhanVien(int maNhanVien)
        {
            const string cauLenhSql = @"
                SELECT nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.GioiTinh, nv.SoDienThoai,
                       nv.Email, nv.DiaChi, nv.NgayVaoLam, nv.TenDangNhap,
                       nv.MatKhauHash, nv.MatKhauSalt, nv.MaVaiTro, vt.TenVaiTro,
                       nv.TrangThai, nv.SoLanSaiMatKhau, nv.LanDangNhapCuoi
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON vt.MaVaiTro = nv.MaVaiTro
                WHERE nv.MaNhanVien = @MaNhanVien";

            DataTable bangDuLieu = DataProvider.Instance.ExecuteQuery(
                cauLenhSql,
                new SqlParameter("@MaNhanVien", maNhanVien));

            if (bangDuLieu.Rows.Count == 0) return null;
            return ChuyenDongThanhNhanVien(bangDuLieu.Rows[0]);
        }

        private static NhanVienDTO ChuyenDongThanhNhanVien(DataRow dongDuLieu)
        {
            return new NhanVienDTO
            {
                MaNhanVien = Convert.ToInt32(dongDuLieu["MaNhanVien"]),
                HoTen = Convert.ToString(dongDuLieu["HoTen"]),
                NgaySinh = dongDuLieu["NgaySinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dongDuLieu["NgaySinh"]),
                GioiTinh = dongDuLieu["GioiTinh"] == DBNull.Value ? null : Convert.ToString(dongDuLieu["GioiTinh"]),
                SoDienThoai = Convert.ToString(dongDuLieu["SoDienThoai"]),
                Email = dongDuLieu["Email"] == DBNull.Value ? null : Convert.ToString(dongDuLieu["Email"]),
                DiaChi = dongDuLieu["DiaChi"] == DBNull.Value ? null : Convert.ToString(dongDuLieu["DiaChi"]),
                NgayVaoLam = Convert.ToDateTime(dongDuLieu["NgayVaoLam"]),
                TenDangNhap = Convert.ToString(dongDuLieu["TenDangNhap"]),
                MatKhauHash = dongDuLieu["MatKhauHash"] == DBNull.Value ? null : (byte[])dongDuLieu["MatKhauHash"],
                MatKhauSalt = dongDuLieu["MatKhauSalt"] == DBNull.Value ? null : (byte[])dongDuLieu["MatKhauSalt"],
                MaVaiTro = Convert.ToInt32(dongDuLieu["MaVaiTro"]),
                TenVaiTro = Convert.ToString(dongDuLieu["TenVaiTro"]),
                TrangThai = Convert.ToString(dongDuLieu["TrangThai"]),
                SoLanSaiMatKhau = Convert.ToInt32(dongDuLieu["SoLanSaiMatKhau"]),
                LanDangNhapCuoi = dongDuLieu["LanDangNhapCuoi"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dongDuLieu["LanDangNhapCuoi"])
            };
        }

        public int LaySoLanSaiMatKhauToiDa()
        {
            const string cauLenhSql = "SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";
            object giaTriToiDa = DataProvider.Instance.ExecuteScalar(
                cauLenhSql,
                new SqlParameter("@MaThamSo", "SO_LAN_SAI_TOI_DA"));

            int soLanSaiToiDa;
            if (giaTriToiDa != null && giaTriToiDa != DBNull.Value &&
                int.TryParse(Convert.ToString(giaTriToiDa), out soLanSaiToiDa) && soLanSaiToiDa > 0)
            {
                return soLanSaiToiDa;
            }
            return 5;
        }

        public void CapNhatSoLanSaiMatKhau(int maNhanVien, int soLanSaiMoi, string trangThaiMoi)
        {
            const string cauLenhSql = @"
                UPDATE dbo.NhanVien
                SET SoLanSaiMatKhau = @SoLanSaiMatKhau,
                    TrangThai = @TrangThai
                WHERE MaNhanVien = @MaNhanVien";

            DataProvider.Instance.ExecuteNonQuery(
                cauLenhSql,
                new SqlParameter("@SoLanSaiMatKhau", soLanSaiMoi),
                new SqlParameter("@TrangThai", trangThaiMoi),
                new SqlParameter("@MaNhanVien", maNhanVien));
        }

        public void CapNhatDangNhapThanhCong(int maNhanVien)
        {
            const string cauLenhSql = @"
                UPDATE dbo.NhanVien
                SET SoLanSaiMatKhau = 0,
                    LanDangNhapCuoi = GETDATE()
                WHERE MaNhanVien = @MaNhanVien";

            DataProvider.Instance.ExecuteNonQuery(
                cauLenhSql,
                new SqlParameter("@MaNhanVien", maNhanVien));
        }

        public void CapNhatMatKhau(int maNhanVien, byte[] matKhauHash, byte[] matKhauSalt)
        {
            const string cauLenhSql = @"
                UPDATE dbo.NhanVien
                SET MatKhauHash = @MatKhauHash,
                    MatKhauSalt = @MatKhauSalt
                WHERE MaNhanVien = @MaNhanVien";

            DataProvider.Instance.ExecuteNonQuery(
                cauLenhSql,
                new SqlParameter("@MatKhauHash", matKhauHash),
                new SqlParameter("@MatKhauSalt", matKhauSalt),
                new SqlParameter("@MaNhanVien", maNhanVien));
        }
    }
}
