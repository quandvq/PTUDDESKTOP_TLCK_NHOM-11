using System;
using System.Collections.Generic;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class DonViTinhBLL
    {
        private DonViTinhDAL dal = new DonViTinhDAL();

        public List<DonViTinhDTO> LayTatCa()
        {
            return dal.LayTatCa();
        }

        public int DemSanPham(int maDVT)
        {
            return dal.DemSanPham(maDVT);
        }

        public string Luu(DonViTinhDTO dvt)
        {
            if (string.IsNullOrWhiteSpace(dvt.TenDVT)) return "Vui lòng nhập tên đơn vị tính.";

            dvt.TenDVT = dvt.TenDVT.Trim();
            if (dvt.TenDVT.Length > 30) return "Tên đơn vị tính tối đa 30 ký tự.";

            foreach (DonViTinhDTO khac in dal.LayTatCa())
            {
                if (khac.MaDVT != dvt.MaDVT
                    && string.Equals(khac.TenDVT, dvt.TenDVT, StringComparison.CurrentCultureIgnoreCase))
                {
                    return "Tên đơn vị tính đã tồn tại.";
                }
            }

            if (dvt.MaDVT == 0)
            {
                dal.Them(dvt);
            }
            else
            {
                dal.Sua(dvt);
            }
            return null;
        }

        public string Xoa(int maDVT)
        {
            if (dal.DemSanPham(maDVT) > 0) return "Đơn vị tính đang có sản phẩm, không thể xóa.";

            dal.Xoa(maDVT);
            return null;
        }
    }
}