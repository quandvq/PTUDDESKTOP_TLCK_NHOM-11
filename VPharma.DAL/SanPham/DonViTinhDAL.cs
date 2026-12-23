using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class DonViTinhDAL
    {
        public List<DonViTinhDTO> LayTatCa()
        {
            string sql = "SELECT MaDVT, TenDVT FROM DonViTinh ORDER BY TenDVT";
            DataTable bang = DataProvider.Instance.ExecuteQuery(sql);

            List<DonViTinhDTO> danhSach = new List<DonViTinhDTO>();
            foreach (DataRow dong in bang.Rows)
            {
                DonViTinhDTO dvt = new DonViTinhDTO();
                dvt.MaDVT = Convert.ToInt32(dong["MaDVT"]);
                dvt.TenDVT = dong["TenDVT"].ToString();
                danhSach.Add(dvt);
            }
            return danhSach;
        }

        public void Them(DonViTinhDTO dvt)
        {
            string sql = "INSERT INTO DonViTinh (TenDVT) VALUES (@Ten)";
            DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@Ten", dvt.TenDVT));
        }

        public void Sua(DonViTinhDTO dvt)
        {
            string sql = "UPDATE DonViTinh SET TenDVT = @Ten WHERE MaDVT = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", dvt.TenDVT),
                new SqlParameter("@Ma", dvt.MaDVT));
        }

        public void Xoa(int maDVT)
        {
            string sql = "DELETE FROM DonViTinh WHERE MaDVT = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@Ma", maDVT));
        }

        public int DemSanPham(int maDVT)
        {
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaDVT = @Ma";
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@Ma", maDVT)));
        }
    }
}