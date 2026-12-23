using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.SanPham;

namespace VPharma.DAL
{
    public class SanPhamDAL
    {
        private readonly DataProvider _db = DataProvider.Instance;

        public DataTable GetAll(string keyword = "", int maNhom = 0, string trangThai = "")
        {
            string sql = @"
                SELECT sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.HoatChat, sp.HamLuong,
                       sp.MaNhom, n.TenNhom,
                       sp.MaNSX, nsx.TenNSX,
                       sp.MaDVT, dvt.TenDVT,
                       sp.GiaBan, sp.MucTonToiThieu, sp.LaThuocKeDon, sp.TrangThai
                FROM dbo.SanPham sp
                INNER JOIN dbo.NhomSanPham n ON sp.MaNhom = n.MaNhom
                INNER JOIN dbo.NhaSanXuat nsx ON sp.MaNSX = nsx.MaNSX
                INNER JOIN dbo.DonViTinh dvt ON sp.MaDVT = dvt.MaDVT
                WHERE 1 = 1";

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (sp.MaVach LIKE @kw OR sp.TenSanPham LIKE @kw OR sp.HoatChat LIKE @kw)";
                parameters.Add(new SqlParameter("@kw", "%" + keyword.Trim() + "%"));
            }

            if (maNhom > 0)
            {
                sql += " AND sp.MaNhom = @MaNhom";
                parameters.Add(new SqlParameter("@MaNhom", maNhom));
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            {
                sql += " AND sp.TrangThai = @TrangThai";
                parameters.Add(new SqlParameter("@TrangThai", trangThai));
            }

            sql += " ORDER BY sp.MaSanPham DESC";
            return _db.ExecuteQuery(sql, parameters.ToArray());
        }

        public DataTable GetNhomSanPham()
        {
            return _db.ExecuteQuery("SELECT MaNhom, TenNhom FROM dbo.NhomSanPham ORDER BY TenNhom");
        }

        public DataTable GetNhaSanXuat()
        {
            return _db.ExecuteQuery("SELECT MaNSX, TenNSX FROM dbo.NhaSanXuat ORDER BY TenNSX");
        }

        public DataTable GetDonViTinh()
        {
            return _db.ExecuteQuery("SELECT MaDVT, TenDVT FROM dbo.DonViTinh ORDER BY TenDVT");
        }

        public bool ExistsMaVach(string maVach, int excludeMaSanPham = 0)
        {
            string sql = "SELECT COUNT(1) FROM dbo.SanPham WHERE MaVach = @MaVach AND MaSanPham <> @Id";
            object result = _db.ExecuteScalar(sql, new SqlParameter[]
            {
                new SqlParameter("@MaVach", maVach.Trim()),
                new SqlParameter("@Id", excludeMaSanPham)
            });
            return Convert.ToInt32(result) > 0;
        }

        public bool Insert(SanPhamDTO sp)
        {
            string sql = @"
                INSERT INTO dbo.SanPham
                    (MaVach, TenSanPham, HoatChat, HamLuong, MaNhom, MaNSX, MaDVT, GiaBan, MucTonToiThieu, LaThuocKeDon, TrangThai)
                VALUES
                    (@MaVach, @TenSanPham, @HoatChat, @HamLuong, @MaNhom, @MaNSX, @MaDVT, @GiaBan, @MucTonToiThieu, @LaThuocKeDon, @TrangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaVach", sp.MaVach.Trim()),
                new SqlParameter("@TenSanPham", sp.TenSanPham.Trim()),
                new SqlParameter("@HoatChat", (object)sp.HoatChat ?? DBNull.Value),
                new SqlParameter("@HamLuong", (object)sp.HamLuong ?? DBNull.Value),
                new SqlParameter("@MaNhom", sp.MaNhom),
                new SqlParameter("@MaNSX", sp.MaNSX),
                new SqlParameter("@MaDVT", sp.MaDVT),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@MucTonToiThieu", sp.MucTonToiThieu),
                new SqlParameter("@LaThuocKeDon", sp.LaThuocKeDon),
                new SqlParameter("@TrangThai", sp.TrangThai)
            };

            return _db.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool Update(SanPhamDTO sp)
        {
            string sql = @"
                UPDATE dbo.SanPham
                SET MaVach = @MaVach,
                    TenSanPham = @TenSanPham,
                    HoatChat = @HoatChat,
                    HamLuong = @HamLuong,
                    MaNhom = @MaNhom,
                    MaNSX = @MaNSX,
                    MaDVT = @MaDVT,
                    GiaBan = @GiaBan,
                    MucTonToiThieu = @MucTonToiThieu,
                    LaThuocKeDon = @LaThuocKeDon,
                    TrangThai = @TrangThai
                WHERE MaSanPham = @MaSanPham";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSanPham", sp.MaSanPham),
                new SqlParameter("@MaVach", sp.MaVach.Trim()),
                new SqlParameter("@TenSanPham", sp.TenSanPham.Trim()),
                new SqlParameter("@HoatChat", (object)sp.HoatChat ?? DBNull.Value),
                new SqlParameter("@HamLuong", (object)sp.HamLuong ?? DBNull.Value),
                new SqlParameter("@MaNhom", sp.MaNhom),
                new SqlParameter("@MaNSX", sp.MaNSX),
                new SqlParameter("@MaDVT", sp.MaDVT),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@MucTonToiThieu", sp.MucTonToiThieu),
                new SqlParameter("@LaThuocKeDon", sp.LaThuocKeDon),
                new SqlParameter("@TrangThai", sp.TrangThai)
            };

            return _db.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool ChangeTrangThai(int maSanPham, string trangThaiMoi)
        {
            string sql = "UPDATE dbo.SanPham SET TrangThai = @TrangThai WHERE MaSanPham = @MaSanPham";
            return _db.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@MaSanPham", maSanPham),
                new SqlParameter("@TrangThai", trangThaiMoi)
            }) > 0;
        }
    }
}