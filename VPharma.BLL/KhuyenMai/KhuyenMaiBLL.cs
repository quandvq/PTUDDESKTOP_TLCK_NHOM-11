// Lớp nghiệp vụ KhuyenMaiBLL
// Chức năng:
// - Lấy danh sách chương trình khuyến mãi, voucher và sản phẩm áp dụng cho FrmKhuyenMai.
// - Kiểm tra dữ liệu trước khi lưu: tên, loại, hình thức, giá trị giảm (theo % thì tối đa 100), khoảng ngày.
// - Bật/tắt chương trình khuyến mãi.
// - Kết quả trả về dạng ServiceResult để giao diện hiển thị qua UiHelpers.ShowResult.

using System.Data;
using VPharma.DAL.KhuyenMai;
using VPharma.DTO;
using VPharma.DTO.KhuyenMai;

namespace VPharma.BLL.KhuyenMai
{
    public class KhuyenMaiBLL : BaseBLL
    {
        public const string LoaiSanPham = "Sản phẩm";
        public const string LoaiDonHang = "Đơn hàng";
        public const string HinhThucPhanTram = "Phần trăm";
        public const string HinhThucSoTien = "Số tiền";
        private const int DoDaiTenToiDa = 150;

        private readonly KhuyenMaiDAL _dal = new KhuyenMaiDAL();

        // Toàn bộ chương trình khuyến mãi kèm cột hiển thị cho lưới.
        public DataTable LayTatCaKhuyenMai()
        {
            return _dal.LayTatCaKhuyenMai();
        }

        // Toàn bộ voucher.
        public DataTable LayTatCaVoucher()
        {
            return _dal.LayTatCaVoucher();
        }

        // Tên các sản phẩm thuộc một chương trình khuyến mãi.
        public DataTable LaySanPhamTheoKhuyenMai(int maKhuyenMai)
        {
            return _dal.LaySanPhamTheoKhuyenMai(maKhuyenMai);
        }

        // Thêm mới (MaKhuyenMai = 0) hoặc cập nhật một chương trình khuyến mãi.
        public ServiceResult LuuKhuyenMai(KhuyenMaiDTO km)
        {
            return Try(() =>
            {
                if (km == null)
                    return ServiceResult.Fail("Thiếu dữ liệu chương trình khuyến mãi.");

                string ten = km.TenKhuyenMai == null ? "" : km.TenKhuyenMai.Trim();
                if (ten.Length == 0)
                    return ServiceResult.Fail("Vui lòng nhập tên chương trình khuyến mãi.");
                if (ten.Length > DoDaiTenToiDa)
                    return ServiceResult.Fail("Tên chương trình tối đa " + DoDaiTenToiDa + " ký tự.");
                if (km.LoaiApDung != LoaiSanPham && km.LoaiApDung != LoaiDonHang)
                    return ServiceResult.Fail("Vui lòng chọn loại áp dụng (Sản phẩm hoặc Đơn hàng).");
                if (km.HinhThucGiam != HinhThucPhanTram && km.HinhThucGiam != HinhThucSoTien)
                    return ServiceResult.Fail("Vui lòng chọn hình thức giảm (Phần trăm hoặc Số tiền).");
                if (km.GiaTriGiam <= 0)
                    return ServiceResult.Fail("Giá trị giảm phải lớn hơn 0.");
                if (km.HinhThucGiam == HinhThucPhanTram && km.GiaTriGiam > 100)
                    return ServiceResult.Fail("Giảm theo phần trăm thì giá trị tối đa là 100.");
                if (km.GiamToiDa.HasValue && km.GiamToiDa.Value <= 0)
                    return ServiceResult.Fail("Mức giảm tối đa phải lớn hơn 0 hoặc để trống.");
                if (km.TuNgay.Date > km.DenNgay.Date)
                    return ServiceResult.Fail("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");

                km.TenKhuyenMai = ten;
                _dal.LuuKhuyenMai(km);
                return ServiceResult.Ok(km.MaKhuyenMai == 0
                    ? "Đã thêm chương trình khuyến mãi."
                    : "Đã lưu chương trình khuyến mãi.");
            });
        }

        // Bật hoặc tắt một chương trình khuyến mãi.
        public ServiceResult BatTatKhuyenMai(int maKhuyenMai, bool dangBat)
        {
            return Try(() =>
            {
                if (maKhuyenMai <= 0)
                    return ServiceResult.Fail("Vui lòng chọn một chương trình khuyến mãi.");

                _dal.BatTatKhuyenMai(maKhuyenMai, dangBat);
                return ServiceResult.Ok(dangBat ? "Đã bật chương trình khuyến mãi." : "Đã tắt chương trình khuyến mãi.");
            });
        }
    }
}
