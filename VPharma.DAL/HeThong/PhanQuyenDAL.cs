using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL.HeThong
{
    public class PhanQuyenDAL
    {
        public List<VaiTroDTO> LayDanhSachVaiTro()
        {
            const string cauLenhSql = @"
                SELECT MaVaiTro, TenVaiTro, MoTa
                FROM dbo.VaiTro
                ORDER BY MaVaiTro";

            DataTable bangDuLieu = DataProvider.Instance.ExecuteQuery(cauLenhSql);
            var danhSach = new List<VaiTroDTO>();

            foreach (DataRow dongDuLieu in bangDuLieu.Rows)
            {
                danhSach.Add(new VaiTroDTO
                {
                    MaVaiTro = Convert.ToInt32(dongDuLieu["MaVaiTro"]),
                    TenVaiTro = Convert.ToString(dongDuLieu["TenVaiTro"]),
                    MoTa = dongDuLieu["MoTa"] == DBNull.Value ? string.Empty : Convert.ToString(dongDuLieu["MoTa"])
                });
            }

            return danhSach;
        }

        public List<PhanQuyenDTO> LayQuyenTheoVaiTro(int maVaiTro)
        {
            const string cauLenhSql = @"
                SELECT cn.MaChucNang, cn.MaCode, cn.TenChucNang, cn.NhomChucNang,
                       CAST(ISNULL(pq.DuocPhep, 0) AS BIT) AS DuocPhep
                FROM dbo.ChucNang cn
                LEFT JOIN dbo.PhanQuyen pq
                       ON pq.MaChucNang = cn.MaChucNang
                      AND pq.MaVaiTro = @MaVaiTro
                ORDER BY cn.MaChucNang";

            DataTable bangDuLieu = DataProvider.Instance.ExecuteQuery(
                cauLenhSql,
                new SqlParameter("@MaVaiTro", maVaiTro));

            var danhSach = new List<PhanQuyenDTO>();

            foreach (DataRow dongDuLieu in bangDuLieu.Rows)
            {
                danhSach.Add(new PhanQuyenDTO
                {
                    MaVaiTro = maVaiTro,
                    MaChucNang = Convert.ToInt32(dongDuLieu["MaChucNang"]),
                    MaCode = Convert.ToString(dongDuLieu["MaCode"]),
                    NhomChucNang = Convert.ToString(dongDuLieu["NhomChucNang"]),
                    TenChucNang = Convert.ToString(dongDuLieu["TenChucNang"]),
                    DuocPhep = Convert.ToBoolean(dongDuLieu["DuocPhep"])
                });
            }

            return danhSach;
        }

        public void LuuPhanQuyen(int maVaiTro, List<PhanQuyenDTO> danhSachQuyen)
        {
            const string cauLenhCapNhat = @"
                UPDATE dbo.PhanQuyen
                SET DuocPhep = @DuocPhep
                WHERE MaVaiTro = @MaVaiTro AND MaChucNang = @MaChucNang";

            const string cauLenhThemMoi = @"
                INSERT INTO dbo.PhanQuyen (MaVaiTro, MaChucNang, DuocPhep)
                VALUES (@MaVaiTro, @MaChucNang, @DuocPhep)";

            DataProvider.Instance.ExecuteTransaction((ketNoi, giaoDich) =>
            {
                foreach (PhanQuyenDTO quyen in danhSachQuyen)
                {
                    int soDongAnhHuong = DataProvider.Instance.ExecuteNonQuery(
                        ketNoi,
                        giaoDich,
                        cauLenhCapNhat,
                        new SqlParameter("@DuocPhep", quyen.DuocPhep),
                        new SqlParameter("@MaVaiTro", maVaiTro),
                        new SqlParameter("@MaChucNang", quyen.MaChucNang));

                    if (soDongAnhHuong == 0)
                    {
                        DataProvider.Instance.ExecuteNonQuery(
                            ketNoi,
                            giaoDich,
                            cauLenhThemMoi,
                            new SqlParameter("@MaVaiTro", maVaiTro),
                            new SqlParameter("@MaChucNang", quyen.MaChucNang),
                            new SqlParameter("@DuocPhep", quyen.DuocPhep));
                    }
                }
            });
        }
    }
}
