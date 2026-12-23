namespace VPharma.DTO
{
   
    public class ChiTietTraDTO
    {
        public int MaCTHD { get; set; }
        public int MaLo { get; set; }
        public string TenSanPham { get; set; }
        public bool KeDon { get; set; }
        public int DaMua { get; set; }
        public int DaTra { get; set; }        
        public decimal DonGiaHoan { get; set; } 

      
        public int SoLuongTra { get; set; }
        public string TinhTrang { get; set; }
        public decimal TienHoan { get; set; }

        public int ConLai { get { return DaMua - DaTra; } }
        public bool ChoPhepTra { get { return !KeDon && ConLai > 0; } }
    }
}
