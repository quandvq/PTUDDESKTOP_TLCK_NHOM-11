using System;

namespace VPharma.DTO
{
    public class BaoCaoNhanVienDTO
    {
        public string TenNhanVien { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class BaoCaoBanChayDTO
    {
        public string TenSanPham { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class BaoCaoTonKhoDTO
    {
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongTon { get; set; }
        public decimal GiaTri { get; set; }
        public string TinhTrang { get; set; }
    }

    public class BaoCaoNhapHangDTO
    {
        public string TenNCC { get; set; }
        public int SoPhieu { get; set; }
        public decimal TongTien { get; set; }
    }
}
