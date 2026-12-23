using System;

namespace VPharma.DTO
{
    // Dòng nào có màu cảnh báo thì implement interface này (BLL tính, GUI tô màu)
    // 0 = xanh (bình thường), 1 = đỏ, 2 = cam, 3 = vàng
    public interface ICoMauCanhBao
    {
        int MauCanhBao { get; }
    }

    // Dùng cho combobox Nhóm
    public class NhomDTO
    {
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
    }

    // Tab "Theo sản phẩm"
    public class TonKhoSanPhamDTO : ICoMauCanhBao
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string TenNhom { get; set; }
        public int MucTonToiThieu { get; set; }
        public int TonBanDuoc { get; set; }    // chỉ tính lô còn hạn
        public int TonHetHan { get; set; }     // tồn nằm trong lô đã hết hạn
        public string TrangThai { get; set; }  // BLL điền
        public int MauCanhBao { get; set; }    // BLL điền
    }

    // Tab "Theo lô"
    public class TonKhoLoDTO : ICoMauCanhBao
    {
        public int MaLo { get; set; }
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public DateTime? NgayNhap { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoNgayCon { get; set; }     // BLL điền
        public int SoLuongTon { get; set; }
        public decimal GiaNhap { get; set; }
        public string TrangThai { get; set; }  // BLL điền
        public int MauCanhBao { get; set; }    // BLL điền
    }

    // Tab "Cảnh báo" (giống bảng "Cảnh báo kho" ở Dashboard)
    public class CanhBaoDTO : ICoMauCanhBao
    {
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }          // null nếu là cảnh báo theo sản phẩm (hết hàng...)
        public DateTime? HanSuDung { get; set; }  // null nếu là cảnh báo theo sản phẩm
        public int Ton { get; set; }
        public string CanhBao { get; set; }       // nội dung cảnh báo
        public int MauCanhBao { get; set; }
    }

    // Tab "Lịch sử nhập – xuất"
    public class LichSuKhoDTO
    {
        public DateTime Ngay { get; set; }
        public string Loai { get; set; }       // Nhập kho / Bán hàng / Xuất hủy / Khách trả hàng
        public string SoChungTu { get; set; }
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public int SoLuong { get; set; }       // dương = nhập vào kho, âm = xuất khỏi kho
    }
}