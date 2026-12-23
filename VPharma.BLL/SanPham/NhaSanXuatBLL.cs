using System;
using System.Collections.Generic;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class NhaSanXuatBLL
    {
        private NhaSanXuatDAL dal = new NhaSanXuatDAL();

        public List<NhaSanXuatDTO> LayTatCa()
        {
            return dal.LayTatCa();
        }

        public int DemSanPham(int maNSX)
        {
            return dal.DemSanPham(maNSX);
        }

        public string Luu(NhaSanXuatDTO nsx)
        {
            if (string.IsNullOrWhiteSpace(nsx.TenNSX)) return "Vui lòng nhập tên nhà sản xuất.";
            if (string.IsNullOrWhiteSpace(nsx.QuocGia)) return "Vui lòng nhập quốc gia.";

            nsx.TenNSX = nsx.TenNSX.Trim();
            nsx.QuocGia = nsx.QuocGia.Trim();

            if (nsx.TenNSX.Length > 150) return "Tên nhà sản xuất tối đa 150 ký tự.";
            if (nsx.QuocGia.Length > 50) return "Quốc gia tối đa 50 ký tự.";

            foreach (NhaSanXuatDTO khac in dal.LayTatCa())
            {
                if (khac.MaNSX != nsx.MaNSX
                    && string.Equals(khac.TenNSX, nsx.TenNSX, StringComparison.CurrentCultureIgnoreCase))
                {
                    return "Tên nhà sản xuất đã tồn tại.";
                }
            }

            if (nsx.MaNSX == 0)
            {
                dal.Them(nsx);
            }
            else
            {
                dal.Sua(nsx);
            }
            return null;
        }

        public string Xoa(int maNSX)
        {
            if (dal.DemSanPham(maNSX) > 0) return "Nhà sản xuất đang có sản phẩm, không thể xóa.";

            dal.Xoa(maNSX);
            return null;
        }
    }
}