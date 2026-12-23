using System;
using System.Data;
using VPharma.DAL;
using VPharma.DTO.SanPham;

namespace VPharma.BLL.SanPham
{
    public class SanPhamBLL
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public DataTable GetAll(string keyword = "", int maNhom = 0, string trangThai = "")
        {
            return _dal.GetAll(keyword, maNhom, trangThai);
        }

        public DataTable GetNhomSanPham() => _dal.GetNhomSanPham();
        public DataTable GetNhaSanXuat() => _dal.GetNhaSanXuat();
        public DataTable GetDonViTinh() => _dal.GetDonViTinh();

        public void Validate(SanPhamDTO sp, bool isUpdate)
        {
            if (sp == null) throw new Exception("Dữ liệu sản phẩm không hợp lệ.");
            if (string.IsNullOrWhiteSpace(sp.MaVach)) throw new Exception("Vui lòng nhập mã vạch.");
            if (string.IsNullOrWhiteSpace(sp.TenSanPham)) throw new Exception("Vui lòng nhập tên sản phẩm.");
            if (sp.MaNhom <= 0) throw new Exception("Vui lòng chọn nhóm sản phẩm.");
            if (sp.MaNSX <= 0) throw new Exception("Vui lòng chọn nhà sản xuất.");
            if (sp.MaDVT <= 0) throw new Exception("Vui lòng chọn đơn vị tính.");
            if (sp.GiaBan <= 0) throw new Exception("Giá bán phải lớn hơn 0.");
            if (sp.MucTonToiThieu < 0) throw new Exception("Mức tồn tối thiểu không được âm.");

            int excludeId = isUpdate ? sp.MaSanPham : 0;
            if (_dal.ExistsMaVach(sp.MaVach, excludeId))
                throw new Exception("Mã vạch đã tồn tại trong hệ thống.");
        }

        public bool Insert(SanPhamDTO sp)
        {
            Validate(sp, false);
            sp.TrangThai = "Đang kinh doanh";
            return _dal.Insert(sp);
        }

        public bool Update(SanPhamDTO sp)
        {
            Validate(sp, true);
            return _dal.Update(sp);
        }

        public bool ToggleTrangThai(int maSanPham, string trangThaiHienTai)
        {
            string trangThaiMoi = trangThaiHienTai == "Đang kinh doanh"
                ? "Ngừng kinh doanh"
                : "Đang kinh doanh";
            return _dal.ChangeTrangThai(maSanPham, trangThaiMoi);
        }
    }
}