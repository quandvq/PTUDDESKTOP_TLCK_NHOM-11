using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class NhomSanPhamDAL
    {
        public List<NhomSanPhamDTO> LayTatCa()
        {
            string sql = "SELECT MaNhom, TenNhom, MaNhomCha FROM NhomSanPham ORDER BY TenNhom";
            DataTable bang = DataProvider.Instance.ExecuteQuery(sql);

            List<NhomSanPhamDTO> danhSach = new List<NhomSanPhamDTO>();
            foreach (DataRow dong in bang.Rows)
            {
                NhomSanPhamDTO nhom = new NhomSanPhamDTO();
                nhom.MaNhom = Convert.ToInt32(dong["MaNhom"]);
                nhom.TenNhom = dong["TenNhom"].ToString();
                if (dong["MaNhomCha"] != DBNull.Value)
                {
                    nhom.MaNhomCha = Convert.ToInt32(dong["MaNhomCha"]);
                }
                danhSach.Add(nhom);
            }
            return danhSach;
        }

        public void Them(NhomSanPhamDTO nhom)
        {
            string sql = "INSERT INTO NhomSanPham (TenNhom, MaNhomCha) VALUES (@Ten, @Cha)";
            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", nhom.TenNhom),
                new SqlParameter("@Cha", (object)nhom.MaNhomCha ?? DBNull.Value));
        }

        public void Sua(NhomSanPhamDTO nhom)
        {
            string sql = "UPDATE NhomSanPham SET TenNhom = @Ten, MaNhomCha = @Cha WHERE MaNhom = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", nhom.TenNhom),
                new SqlParameter("@Cha", (object)nhom.MaNhomCha ?? DBNull.Value),
                new SqlParameter("@Ma", nhom.MaNhom));
        }

        public void Xoa(int maNhom)
        {
            string sql = "DELETE FROM NhomSanPham WHERE MaNhom = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@Ma", maNhom));
        }

        public int DemSanPham(int maNhom)
        {
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaNhom = @Ma";
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@Ma", maNhom)));
        }
    }
}