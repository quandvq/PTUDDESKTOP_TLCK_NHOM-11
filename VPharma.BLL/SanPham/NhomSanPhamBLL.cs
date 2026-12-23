using System;
using System.Collections.Generic;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class NhomSanPhamBLL
    {
        private NhomSanPhamDAL dal = new NhomSanPhamDAL();

        public List<NhomSanPhamDTO> LayTatCa()
        {
            return dal.LayTatCa();
        }

        public int DemSanPham(int maNhom)
        {
            return dal.DemSanPham(maNhom);
        }

        public string Luu(NhomSanPhamDTO nhom)
        {
            if (string.IsNullOrWhiteSpace(nhom.TenNhom)) return "Vui lòng nhập tên nhóm.";

            nhom.TenNhom = nhom.TenNhom.Trim();
            if (nhom.TenNhom.Length > 100) return "Tên nhóm tối đa 100 ký tự.";

            List<NhomSanPhamDTO> danhSach = dal.LayTatCa();

            foreach (NhomSanPhamDTO khac in danhSach)
            {
                if (khac.MaNhom != nhom.MaNhom
                    && khac.MaNhomCha == nhom.MaNhomCha
                    && string.Equals(khac.TenNhom, nhom.TenNhom, StringComparison.CurrentCultureIgnoreCase))
                {
                    return "Tên nhóm đã tồn tại trong nhóm cha này.";
                }
            }

            if (nhom.MaNhom == 0)
            {
                dal.Them(nhom);
            }
            else
            {
                if (LaChinhNoHoacNhomCon(nhom.MaNhomCha, nhom.MaNhom, danhSach))
                {
                    return "Không thể chọn chính nó hoặc nhóm con làm nhóm cha.";
                }
                dal.Sua(nhom);
            }
            return null;
        }

        public string Xoa(int maNhom)
        {
            foreach (NhomSanPhamDTO nhom in dal.LayTatCa())
            {
                if (nhom.MaNhomCha == maNhom) return "Nhóm còn nhóm con, không thể xóa.";
            }

            if (dal.DemSanPham(maNhom) > 0) return "Nhóm đang có sản phẩm, không thể xóa.";

            dal.Xoa(maNhom);
            return null;
        }

        private bool LaChinhNoHoacNhomCon(int? maCha, int maNhom, List<NhomSanPhamDTO> danhSach)
        {
            while (maCha != null)
            {
                if (maCha == maNhom) return true;

                int? maTiepTheo = null;
                foreach (NhomSanPhamDTO nhom in danhSach)
                {
                    if (nhom.MaNhom == maCha) maTiepTheo = nhom.MaNhomCha;
                }
                maCha = maTiepTheo;
            }
            return false;
        }
    }
}