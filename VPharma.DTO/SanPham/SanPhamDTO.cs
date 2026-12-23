namespace VPharma.DTO.SanPham
{
    public class SanPhamDTO
    {
        public int MaSanPham { get; set; }
        public string MaVach { get; set; }
        public string TenSanPham { get; set; }
        public string HoatChat { get; set; }
        public string HamLuong { get; set; }
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
        public int MaNSX { get; set; }
        public string TenNSX { get; set; }
        public int MaDVT { get; set; }
        public string TenDVT { get; set; }
        public decimal GiaBan { get; set; }
        public int MucTonToiThieu { get; set; }
        public bool LaThuocKeDon { get; set; }
        public string TrangThai { get; set; }
    }
}