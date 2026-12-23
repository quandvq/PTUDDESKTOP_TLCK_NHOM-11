using System;

namespace VPharma.DTO
{
    // Một dòng của báo cáo doanh thu (một ngày hoặc một tháng)
    public class DoanhThuDTO
    {
        public DateTime Ngay { get; set; }
        public string ThoiGian { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal TraHang { get; set; }
        public decimal DoanhThuThuan { get { return DoanhThu - TraHang; } }
    }
}
