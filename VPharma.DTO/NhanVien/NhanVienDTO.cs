using System;

namespace VPharma.DTO
{
    public class NhanVienDTO
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public string TenDangNhap { get; set; }
        public byte[] MatKhauHash { get; set; }
        public byte[] MatKhauSalt { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string TrangThai { get; set; }
        public int SoLanSaiMatKhau { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }
    }
}
