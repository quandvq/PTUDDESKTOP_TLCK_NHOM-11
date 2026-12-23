using System;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
{
    public class NhaCungCapDAL
    {
        // 1. Lấy danh sách NCC (có hỗ trợ tìm kiếm)
        public DataTable GetAll(string tuKhoa = "")
        {
            string sql = @"
                SELECT MaNCC, TenNCC, MaSoThue, SoDienThoai, Email, DiaChi, TrangThai
                FROM dbo.NhaCungCap
                WHERE (@TuKhoa = '' 
                       OR TenNCC LIKE N'%' + @TuKhoa + '%' 
                       OR SoDienThoai LIKE '%' + @TuKhoa + '%'
                       OR ISNULL(MaSoThue, '') LIKE '%' + @TuKhoa + '%')
                ORDER BY MaNCC DESC";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@TuKhoa", (tuKhoa ?? "").Trim()));
        }

        // 2. Thêm mới 1 NCC
        public int Insert(NhaCungCapDTO ncc)
        {
            string sql = @"
                INSERT INTO dbo.NhaCungCap (TenNCC, MaSoThue, SoDienThoai, Email, DiaChi, TrangThai)
                VALUES (@TenNCC, @MaSoThue, @SoDienThoai, @Email, @DiaChi, @TrangThai)";

            return DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@MaSoThue", (object)ncc.MaSoThue ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", ncc.SoDienThoai),
                new SqlParameter("@Email", (object)ncc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@TrangThai", ncc.TrangThai));
        }

        // 3. Cập nhật thông tin 1 NCC
        public int Update(NhaCungCapDTO ncc)
        {
            string sql = @"
                UPDATE dbo.NhaCungCap
                SET TenNCC = @TenNCC,
                    MaSoThue = @MaSoThue,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DiaChi = @DiaChi,
                    TrangThai = @TrangThai
                WHERE MaNCC = @MaNCC";

            return DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@MaSoThue", (object)ncc.MaSoThue ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", ncc.SoDienThoai),
                new SqlParameter("@Email", (object)ncc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@TrangThai", ncc.TrangThai));
        }

        // 4. Kiểm tra NCC đã có phiếu nhập chưa (để BLL quyết định Xóa hay Ngừng hợp tác)
        public bool CoPhieuNhap(int maNCC)
        {
            string sql = "SELECT COUNT(1) FROM dbo.PhieuNhap WHERE MaNCC = @MaNCC";
            object result = DataProvider.Instance.ExecuteScalar(sql,
                new SqlParameter("@MaNCC", maNCC));
            return Convert.ToInt32(result) > 0;
        }

        // 5. Xóa mềm: chuyển trạng thái sang 'Ngừng hợp tác'
        public int NgungHopTac(int maNCC)
        {
            string sql = @"
                UPDATE dbo.NhaCungCap
                SET TrangThai = N'Ngừng hợp tác'
                WHERE MaNCC = @MaNCC";

            return DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@MaNCC", maNCC));
        }

        // 6. Xóa cứng (chỉ gọi khi chưa có phiếu nhập)
        public int Delete(int maNCC)
        {
            string sql = "DELETE FROM dbo.NhaCungCap WHERE MaNCC = @MaNCC";
            return DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@MaNCC", maNCC));
        }

        // 7. Kiểm tra trùng tên NCC (ràng buộc UNIQUE UQ_NhaCungCap_TenNCC)
        public bool IsTenNCCExists(string tenNCC, int excludeMaNCC = 0)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.NhaCungCap
                WHERE TenNCC = @TenNCC AND MaNCC <> @ExcludeMaNCC";

            object result = DataProvider.Instance.ExecuteScalar(sql,
                new SqlParameter("@TenNCC", tenNCC),
                new SqlParameter("@ExcludeMaNCC", excludeMaNCC));
            return Convert.ToInt32(result) > 0;
        }

        // 8. Lấy lịch sử nhập hàng từ dbo.PhieuNhap
        public DataTable GetLichSuNhap(int maNCC)
        {
            string sql = @"
                SELECT pn.MaPhieuNhap, pn.SoPhieu, pn.NgayNhap,
                       pn.SoHoaDonNCC, nv.HoTen AS NguoiNhap,
                       pn.TongTien, pn.GhiChu
                FROM dbo.PhieuNhap pn
                INNER JOIN dbo.NhanVien nv ON nv.MaNhanVien = pn.MaNhanVien
                WHERE pn.MaNCC = @MaNCC
                ORDER BY pn.NgayNhap DESC";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@MaNCC", maNCC));
        }
    }
}