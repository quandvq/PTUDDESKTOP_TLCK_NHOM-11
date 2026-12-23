using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class NhaSanXuatDAL
    {
        public List<NhaSanXuatDTO> LayTatCa()
        {
            string sql = "SELECT MaNSX, TenNSX, QuocGia FROM NhaSanXuat ORDER BY TenNSX";
            DataTable bang = DataProvider.Instance.ExecuteQuery(sql);

            List<NhaSanXuatDTO> danhSach = new List<NhaSanXuatDTO>();
            foreach (DataRow dong in bang.Rows)
            {
                NhaSanXuatDTO nsx = new NhaSanXuatDTO();
                nsx.MaNSX = Convert.ToInt32(dong["MaNSX"]);
                nsx.TenNSX = dong["TenNSX"].ToString();
                nsx.QuocGia = dong["QuocGia"].ToString();
                danhSach.Add(nsx);
            }
            return danhSach;
        }

        public void Them(NhaSanXuatDTO nsx)
        {
            string sql = "INSERT INTO NhaSanXuat (TenNSX, QuocGia) VALUES (@Ten, @QuocGia)";
            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", nsx.TenNSX),
                new SqlParameter("@QuocGia", nsx.QuocGia));
        }

        public void Sua(NhaSanXuatDTO nsx)
        {
            string sql = "UPDATE NhaSanXuat SET TenNSX = @Ten, QuocGia = @QuocGia WHERE MaNSX = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", nsx.TenNSX),
                new SqlParameter("@QuocGia", nsx.QuocGia),
                new SqlParameter("@Ma", nsx.MaNSX));
        }

        public void Xoa(int maNSX)
        {
            string sql = "DELETE FROM NhaSanXuat WHERE MaNSX = @Ma";
            DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@Ma", maNSX));
        }

        public int DemSanPham(int maNSX)
        {
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaNSX = @Ma";
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@Ma", maNSX)));
        }
    }
}