using System;
using System.Collections.Generic;

namespace VPharma.DTO
{
    
    public class HoaDonTraDTO
    {
        public int MaHoaDon { get; set; }
        public string SoHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string TrangThai { get; set; }
        public int SoNgayConLai { get; set; }
        public List<ChiTietTraDTO> ChiTiet { get; set; } = new List<ChiTietTraDTO>();
    }
}
