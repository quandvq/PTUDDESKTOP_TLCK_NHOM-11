
        using System;
using System.Collections.Generic;

namespace VPharma.DTO.Kho
    {
        public class PhieuNhapDTO
        {
            public int MaPhieuNhap { get; set; }
            public string SoPhieu { get; set; }
            public DateTime NgayNhap { get; set; }
            public int MaNCC { get; set; }
            public string SoHoaDonNCC { get; set; }
            public int MaNhanVien { get; set; }
            public decimal TongTien { get; set; }
            public string GhiChu { get; set; }

            public List<ChiTietNhapDTO> ChiTiet { get; set; } = new List<ChiTietNhapDTO>();
        }

        public class ChiTietNhapDTO
        {
            public int MaSanPham { get; set; }
            public string TenSanPham { get; set; }
            public string SoLo { get; set; }
            public DateTime? NgaySanXuat { get; set; }
            public DateTime HanSuDung { get; set; }
            public int SoLuong { get; set; }
            public decimal GiaNhap { get; set; }
            public decimal ThanhTien => SoLuong * GiaNhap;
        }
    }


