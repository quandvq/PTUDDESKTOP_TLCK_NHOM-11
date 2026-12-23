using System;

namespace VPharma.DTO.Kho
{
   
    public class LoHangDTO
    {
        public int MaLo { get; set; }
        public string SoLo { get; set; }
        public string TenSanPham { get; set; }
        public DateTime HanSuDung { get; set; }
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }

       
        public string HienThi
        {
            get
            {
                return string.Format("{0} – {1} (HSD {2:dd/MM/yyyy})", SoLo, TenSanPham, HanSuDung);
            }
        }

        public LoHangDTO() { }

        public LoHangDTO(int maLo, string soLo, string tenSanPham, DateTime hanSuDung,
                         decimal giaNhap, int soLuongTon)
        {
            MaLo = maLo;
            SoLo = soLo;
            TenSanPham = tenSanPham;
            HanSuDung = hanSuDung;
            GiaNhap = giaNhap;
            SoLuongTon = soLuongTon;
        }
    }

    
    public class ChiTietHuyDTO
    {
        public int MaLo { get; set; }
        public string SoLo { get; set; }
        public string TenSanPham { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
        public string LyDo { get; set; }

       
        public decimal GiaTri
        {
            get { return SoLuong * GiaNhap; }
        }

        public ChiTietHuyDTO() { }

        public ChiTietHuyDTO(int maLo, string soLo, string tenSanPham, DateTime hanSuDung,
                             int soLuong, decimal giaNhap, string lyDo)
        {
            MaLo = maLo;
            SoLo = soLo;
            TenSanPham = tenSanPham;
            HanSuDung = hanSuDung;
            SoLuong = soLuong;
            GiaNhap = giaNhap;
            LyDo = lyDo;
        }
    }
}
