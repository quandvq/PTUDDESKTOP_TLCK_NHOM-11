using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class NhanVienDAL
    {
        public DataTable GetDanhSachVaiTro()
        {
            string sql = "SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro";
            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public DataTable GetDanhSachNhanVien(string tuKhoa, int? maVaiTro, string trangThai)
        {
            string sql = @"
                SELECT nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.GioiTinh,
                       nv.SoDienThoai, nv.Email, nv.DiaChi, nv.NgayVaoLam,
                       nv.TenDangNhap, nv.MaVaiTro, vt.TenVaiTro, nv.TrangThai,
                       nv.SoLanSaiMatKhau, nv.LanDangNhapCuoi
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON nv.MaVaiTro = vt.MaVaiTro
                WHERE 1 = 1";

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql += " AND (nv.HoTen LIKE @TuKhoa OR nv.SoDienThoai LIKE @TuKhoa OR nv.TenDangNhap LIKE @TuKhoa)";
                parameters.Add(new SqlParameter("@TuKhoa", "%" + tuKhoa.Trim() + "%"));
            }

            if (maVaiTro.HasValue && maVaiTro.Value > 0)
            {
                sql += " AND nv.MaVaiTro = @MaVaiTro";
                parameters.Add(new SqlParameter("@MaVaiTro", maVaiTro.Value));
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            {
                sql += " AND nv.TrangThai = @TrangThai";
                parameters.Add(new SqlParameter("@TrangThai", trangThai));
            }

            sql += " ORDER BY nv.MaNhanVien DESC";
            return DataProvider.Instance.ExecuteQuery(sql, parameters.ToArray());
        }

        public DataTable GetDoanhSoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT nv.MaNhanVien,
                       nv.HoTen,
                       vt.TenVaiTro,
                       COUNT(hd.MaHoaDon) AS SoHoaDon,
                       ISNULL(SUM(hd.TongThanhToan), 0) AS TongDoanhSo
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON nv.MaVaiTro = vt.MaVaiTro
                LEFT JOIN dbo.HoaDon hd ON nv.MaNhanVien = hd.MaNhanVien
                    AND hd.TrangThai = N'Đã thanh toán'
                    AND hd.NgayLap >= @TuNgay AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
                GROUP BY nv.MaNhanVien, nv.HoTen, vt.TenVaiTro
                ORDER BY TongDoanhSo DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };
            return DataProvider.Instance.ExecuteQuery(sql, parameters);
        }

        public int DemChuNhaThuocHoatDong(int? truMaNhanVien = null)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM dbo.NhanVien nv
                INNER JOIN dbo.VaiTro vt ON nv.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'Chủ nhà thuốc'
                  AND nv.TrangThai = N'Hoạt động'";

            var parameters = new List<SqlParameter>();
            if (truMaNhanVien.HasValue)
            {
                sql += " AND nv.MaNhanVien <> @MaNhanVien";
                parameters.Add(new SqlParameter("@MaNhanVien", truMaNhanVien.Value));
            }

            object result = DataProvider.Instance.ExecuteScalar(sql, parameters.ToArray());
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public bool LaChuNhaThuoc(int maVaiTro)
        {
            string sql = "SELECT COUNT(*) FROM dbo.VaiTro WHERE MaVaiTro = @MaVaiTro AND TenVaiTro = N'Chủ nhà thuốc'";
            object result = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter[] { new SqlParameter("@MaVaiTro", maVaiTro) });
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool KiemTraTrungSoDienThoai(string sdt, int? truMaNhanVien = null)
        {
            string sql = "SELECT COUNT(*) FROM dbo.NhanVien WHERE SoDienThoai = @SDT";
            var parameters = new List<SqlParameter> { new SqlParameter("@SDT", sdt) };
            if (truMaNhanVien.HasValue)
            {
                sql += " AND MaNhanVien <> @MaNV";
                parameters.Add(new SqlParameter("@MaNV", truMaNhanVien.Value));
            }
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, parameters.ToArray())) > 0;
        }

        public bool KiemTraTrungTenDangNhap(string tenDangNhap)
        {
            string sql = "SELECT COUNT(*) FROM dbo.NhanVien WHERE TenDangNhap = @TenDN";
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new SqlParameter[] { new SqlParameter("@TenDN", tenDangNhap) })) > 0;
        }

        public int ThemNhanVien(NhanVienDTO nv)
        {
            string sql = @"
                INSERT INTO dbo.NhanVien
                    (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, NgayVaoLam,
                     TenDangNhap, MatKhauHash, MatKhauSalt, MaVaiTro, TrangThai, SoLanSaiMatKhau)
                VALUES
                    (@HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @Email, @DiaChi, @NgayVaoLam,
                     @TenDangNhap, @MatKhauHash, @MatKhauSalt, @MaVaiTro, @TrangThai, 0)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", (object)nv.NgaySinh ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object)nv.GioiTinh ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", nv.SoDienThoai),
                new SqlParameter("@Email", (object)nv.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)nv.DiaChi ?? DBNull.Value),
                new SqlParameter("@NgayVaoLam", nv.NgayVaoLam),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhauHash", SqlDbType.VarBinary, 32) { Value = nv.MatKhauHash },
                new SqlParameter("@MatKhauSalt", SqlDbType.VarBinary, 16) { Value = nv.MatKhauSalt },
                new SqlParameter("@MaVaiTro", nv.MaVaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };
            return DataProvider.Instance.ExecuteNonQuery(sql, parameters);
        }

        public int SuaNhanVien(NhanVienDTO nv)
        {
            // Không sửa TenDangNhap theo đúng quy định nghiệp vụ
            string sql = @"
                UPDATE dbo.NhanVien
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DiaChi = @DiaChi,
                    NgayVaoLam = @NgayVaoLam,
                    MaVaiTro = @MaVaiTro,
                    TrangThai = @TrangThai
                WHERE MaNhanVien = @MaNhanVien";

            SqlParameter[] parameters =
            {
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", (object)nv.NgaySinh ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object)nv.GioiTinh ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", nv.SoDienThoai),
                new SqlParameter("@Email", (object)nv.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)nv.DiaChi ?? DBNull.Value),
                new SqlParameter("@NgayVaoLam", nv.NgayVaoLam),
                new SqlParameter("@MaVaiTro", nv.MaVaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai),
                new SqlParameter("@MaNhanVien", nv.MaNhanVien)
            };
            return DataProvider.Instance.ExecuteNonQuery(sql, parameters);
        }

        public int CapNhatTrangThai(int maNhanVien, string trangThai)
        {
            string sql = @"
                UPDATE dbo.NhanVien
                SET TrangThai = @TrangThai,
                    SoLanSaiMatKhau = CASE WHEN @TrangThai = N'Hoạt động' THEN 0 ELSE SoLanSaiMatKhau END
                WHERE MaNhanVien = @MaNhanVien";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@MaNhanVien", maNhanVien)
            };
            return DataProvider.Instance.ExecuteNonQuery(sql, parameters);
        }
    }
}