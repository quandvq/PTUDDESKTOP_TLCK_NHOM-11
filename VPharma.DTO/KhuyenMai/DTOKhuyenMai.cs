using System;

namespace VPharma.DTO.KhuyenMai
{
    public class KhuyenMaiDTO
    {
        public int MaKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }
        public string LoaiApDung { get; set; }   // "Sản phẩm" | "Đơn hàng"
        public string HinhThucGiam { get; set; } // "Phần trăm" | "Số tiền"
        public decimal GiaTriGiam { get; set; }
        public decimal? GiamToiDa { get; set; }
        public decimal? DonToiThieu { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool DangBat { get; set; }

        public string TrangThaiHienThi
        {
            get
            {
                if (!DangBat) return "Đã tắt";
                var today = DateTime.Today;
                if (today < TuNgay.Date) return "Sắp diễn ra";
                if (today > DenNgay.Date) return "Đã kết thúc";
                return "Đang chạy";
            }
        }
    }

    public class VoucherDTO
    {
        public int MaVoucher { get; set; }
        public string MaCode { get; set; }
        public string HinhThucGiam { get; set; } // "Phần trăm" | "Số tiền"
        public decimal GiaTriGiam { get; set; }
        public decimal? GiamToiDa { get; set; }
        public decimal DonToiThieu { get; set; }
        public int SoLuotToiDa { get; set; }
        public int SoLuotDaDung { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool DangBat { get; set; }
    }
}