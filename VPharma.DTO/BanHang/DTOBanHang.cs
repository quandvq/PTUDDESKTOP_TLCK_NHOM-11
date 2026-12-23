using System;
using System.Collections.Generic;

namespace VPharma.DTO.BanHang
{
    // Tài khoản nhận tiền chuyển khoản (ThamSoHeThong: NGAN_HANG_TEN, NGAN_HANG_BIN, NGAN_HANG_SO_TK, NGAN_HANG_CHU_TK).
    public class TaiKhoanNhanTienDTO
    {
        public string TenNganHang { get; set; }
        public string MaBin { get; set; }
        public string SoTaiKhoan { get; set; }
        public string TenChuTaiKhoan { get; set; }
    }

    // Dữ liệu một hóa đơn để in (đầu hóa đơn + các dòng + thông tin nhà thuốc).
    public class HoaDonInDTO
    {
        public string TenNhaThuoc { get; set; }
        public string DiaChiNhaThuoc { get; set; }
        public int MaHoaDon { get; set; }
        public string SoHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public string TenNhanVien { get; set; }
        public string TenKhachHang { get; set; }     // null = khách lẻ
        public string SoDienThoaiKhach { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal TienGiamKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }
        public decimal TienGiamVoucher { get; set; }
        public string MaVoucher { get; set; }
        public decimal TongThanhToan { get; set; }
        public string PhuongThucTT { get; set; }
        public decimal TienKhachDua { get; set; }
        public decimal TienThoi { get; set; }
        public int DiemCong { get; set; }
        public string TrangThai { get; set; }
        public List<HoaDonInDongDTO> Dong { get; set; } = new List<HoaDonInDongDTO>();
    }

    public class HoaDonInDongDTO
    {
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal TienGiam { get; set; }
        public decimal ThanhTien { get; set; }
    }

    // Một dòng gợi ý khi gõ tìm sản phẩm ở màn hình Bán hàng (gộp mọi lô còn hạn, còn tồn).
    public class GoiYSanPhamDTO
    {
        public int MaSanPham { get; set; }
        public string MaVach { get; set; }
        public string TenSanPham { get; set; }
        public decimal GiaBan { get; set; }
        public bool LaThuocKeDon { get; set; }
        public int TonBanDuoc { get; set; }
        public DateTime HanGanNhat { get; set; }
    }

    public class GioHangItemDTO
    {
        public int MaSanPham { get; set; }
        public string MaVach { get; set; }
        public string TenSanPham { get; set; }
        public bool LaThuocKeDon { get; set; }
        public int MaLo { get; set; }
        public string SoLo { get; set; }
        public DateTime HanSuDung { get; set; }
        public int TonKhoLo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal GiamGiaDong { get; set; } // KM sản phẩm cao nhất
        public int? MaKhuyenMaiSP { get; set; }
        public decimal ThanhTien => (SoLuong * DonGia) - GiamGiaDong;
    }

    public class HoaDonDTO
    {
        public int MaHoaDon { get; set; }
        public string SoHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoaiKH { get; set; }
        public int? MaKhuyenMai { get; set; }
        public int? MaVoucher { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal TienGiamKhuyenMai { get; set; }
        public decimal TienGiamVoucher { get; set; }
        public decimal TongThanhToan { get; set; }
        public string PhuongThucTT { get; set; } // Tiền mặt / Chuyển khoản
        public decimal TienKhachDua { get; set; }
        public decimal TienThoi { get; set; }
        public int DiemCong { get; set; }
        public bool DaXacNhanKeDon { get; set; }
        public DateTime? ThoiDiemXacNhan { get; set; }
        public string TrangThai { get; set; } // Đã thanh toán / Chờ duyệt hủy / Đã hủy
    }

    public class ChiTietHoaDonDTO
    {
        public int MaHoaDon { get; set; }
        public int MaLo { get; set; }
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal TienGiam { get; set; }
        public decimal ThanhTien { get; set; }
        public int SoLuongDaTra { get; set; }
    }
}