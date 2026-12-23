using System.Collections.Generic;
using VPharma.DAL.HeThong;
using VPharma.DTO;

namespace VPharma.BLL.HeThong
{
    public class PhanQuyenBLL : BaseBLL
    {
        private const string TenVaiTroChuNhaThuoc = "Chủ nhà thuốc";
        private readonly PhanQuyenDAL truyCapPhanQuyen = new PhanQuyenDAL();

        public bool KiemTraLaChuNhaThuoc(NhanVienDTO nguoiDung)
        {
            if (nguoiDung == null) return false;
            return nguoiDung.TenVaiTro == TenVaiTroChuNhaThuoc;
        }

        public bool LaVaiTroChiXem(VaiTroDTO vaiTro)
        {
            if (vaiTro == null) return true;
            return vaiTro.TenVaiTro == TenVaiTroChuNhaThuoc;
        }

        public ServiceResult<List<VaiTroDTO>> LayDanhSachVaiTro()
        {
            return Try(() =>
            {
                List<VaiTroDTO> danhSach = truyCapPhanQuyen.LayDanhSachVaiTro();
                return ServiceResult<List<VaiTroDTO>>.Ok(danhSach, "Tải danh sách vai trò thành công.");
            });
        }

        public ServiceResult<List<PhanQuyenDTO>> LayQuyenTheoVaiTro(int maVaiTro)
        {
            return Try(() =>
            {
                if (maVaiTro <= 0)
                    return ServiceResult<List<PhanQuyenDTO>>.Fail("Vai trò không hợp lệ.");

                List<PhanQuyenDTO> danhSach = truyCapPhanQuyen.LayQuyenTheoVaiTro(maVaiTro);
                return ServiceResult<List<PhanQuyenDTO>>.Ok(danhSach, "Tải phân quyền thành công.");
            });
        }

        public ServiceResult LuuPhanQuyen(NhanVienDTO nguoiThucHien, VaiTroDTO vaiTro, List<PhanQuyenDTO> danhSachQuyen)
        {
            return Try(() =>
            {
                if (nguoiThucHien == null)
                    return ServiceResult.Fail("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");

                if (!KiemTraLaChuNhaThuoc(nguoiThucHien))
                    return ServiceResult.Fail("Chỉ Chủ nhà thuốc mới được phép phân quyền.");

                if (vaiTro == null || vaiTro.MaVaiTro <= 0)
                    return ServiceResult.Fail("Vui lòng chọn vai trò cần phân quyền.");

                if (LaVaiTroChiXem(vaiTro))
                    return ServiceResult.Fail("Không thể thay đổi phân quyền của vai trò Chủ nhà thuốc.");

                if (danhSachQuyen == null || danhSachQuyen.Count == 0)
                    return ServiceResult.Fail("Không có danh sách chức năng để lưu.");

                truyCapPhanQuyen.LuuPhanQuyen(vaiTro.MaVaiTro, danhSachQuyen);
                return ServiceResult.Ok("Lưu phân quyền thành công.");
            });
        }
    }
}
