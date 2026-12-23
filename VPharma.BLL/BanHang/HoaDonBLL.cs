// Lớp nghiệp vụ HoaDonBLL
// Chức năng:
// - Tra cứu hóa đơn, chi tiết hóa đơn và danh sách yêu cầu hủy chờ duyệt cho FrmHoaDon.
// - Gửi yêu cầu hủy: lý do không rỗng, hóa đơn đang "Đã thanh toán", chưa có yêu cầu chờ duyệt.
// - Duyệt hủy: chỉ Chủ nhà thuốc, hóa đơn đang có yêu cầu chờ duyệt.
// - Kết quả trả về dạng ServiceResult để giao diện hiển thị qua UiHelpers.ShowResult.

using System;
using System.Data;
using VPharma.DAL.BanHang;
using VPharma.DTO;

namespace VPharma.BLL.BanHang
{
    public class HoaDonBLL : BaseBLL
    {
        private const string TenVaiTroChuNhaThuoc = "Chủ nhà thuốc";
        private const int DoDaiLyDoToiDa = 200;

        private readonly DALHoaDon _dal = new DALHoaDon();

        // Tra cứu hóa đơn theo bộ lọc, mới nhất xếp trước.
        public DataTable TraCuuHoaDon(DateTime tuNgay, DateTime denNgay, int? maNhanVien, string sdtKhach, string trangThai)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("\"Từ ngày\" phải nhỏ hơn hoặc bằng \"Đến ngày\".");
            return _dal.TraCuuHoaDon(tuNgay, denNgay, maNhanVien, sdtKhach == null ? "" : sdtKhach.Trim(), trangThai);
        }

        // Các dòng chi tiết của một hóa đơn.
        public DataTable LayChiTietHoaDon(int maHoaDon)
        {
            return _dal.LayChiTietHoaDon(maHoaDon);
        }

        // Các hóa đơn đang có yêu cầu hủy chờ duyệt.
        public DataTable LayYeuCauHuyChoDuyet()
        {
            return _dal.LayYeuCauHuyChoDuyet();
        }

        // Gửi yêu cầu hủy hóa đơn, chờ Chủ nhà thuốc duyệt.
        public ServiceResult GuiYeuCauHuy(int maHoaDon, int maNhanVien, string lyDo)
        {
            return Try(() =>
            {
                if (maHoaDon <= 0)
                    return ServiceResult.Fail("Vui lòng chọn một hóa đơn.");
                if (string.IsNullOrWhiteSpace(lyDo))
                    return ServiceResult.Fail("Vui lòng nhập lý do hủy hóa đơn.");
                if (lyDo.Trim().Length > DoDaiLyDoToiDa)
                    return ServiceResult.Fail("Lý do hủy tối đa " + DoDaiLyDoToiDa + " ký tự.");

                string trangThai = _dal.LayTrangThaiHoaDon(maHoaDon);
                if (trangThai == null)
                    return ServiceResult.Fail("Không tìm thấy hóa đơn.");
                if (trangThai != AppConstants.TrangThaiDaThanhToan)
                    return ServiceResult.Fail("Chỉ gửi yêu cầu hủy được với hóa đơn \"" + AppConstants.TrangThaiDaThanhToan
                        + "\". Hóa đơn này đang \"" + trangThai + "\".");
                if (_dal.CoYeuCauHuyChoDuyet(maHoaDon))
                    return ServiceResult.Fail("Hóa đơn đã có yêu cầu hủy đang chờ duyệt.");

                _dal.GuiYeuCauHuy(maHoaDon, maNhanVien, lyDo.Trim());
                return ServiceResult.Ok("Đã gửi yêu cầu hủy hóa đơn, chờ Chủ nhà thuốc duyệt.");
            });
        }

        // Duyệt hủy hóa đơn: hoàn tồn, trừ điểm, hoàn lượt voucher.
        public ServiceResult DuyetHuyHoaDon(int maHoaDon, int maQuanLy)
        {
            return Try(() =>
            {
                if (maHoaDon <= 0)
                    return ServiceResult.Fail("Vui lòng chọn một yêu cầu hủy.");
                if (_dal.LayTenVaiTro(maQuanLy) != TenVaiTroChuNhaThuoc)
                    return ServiceResult.Fail("Chỉ " + TenVaiTroChuNhaThuoc + " mới được duyệt hủy hóa đơn.");
                if (!_dal.CoYeuCauHuyChoDuyet(maHoaDon))
                    return ServiceResult.Fail("Hóa đơn không có yêu cầu hủy đang chờ duyệt.");

                _dal.DuyetHuyHoaDon(maHoaDon, maQuanLy);
                return ServiceResult.Ok("Đã duyệt hủy hóa đơn.");
            });
        }
    }
}
