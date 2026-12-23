using System;

namespace VPharma.DTO
{
    public class KhachHangDTO
    {
        public int MaKhachHang { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; } 
        public string DiaChi { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime? LanMuaGanNhat { get; set; } 
    }
}