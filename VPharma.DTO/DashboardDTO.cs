using System;
using System.Collections.Generic;

namespace VPharma.DTO
{
    public class DashboardThongKeDTO
    {
        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuHomQua { get; set; }
        public double PhanTramSoVoiHomQua { get; set; } // DashboardBLL tính từ hai số trên
        public int SoHoaDonHomNay { get; set; }
        public int SoKhachMoiHomNay { get; set; }
        public int SoSanPhamSapHetHang { get; set; } // Tồn bán được <= MucTonToiThieu
        public int SoLoSapHetHan { get; set; }       // Còn hạn <= NgayCanhBao ngày
        public int SoLoDaHetHan { get; set; }        // Đã quá hạn, vẫn còn tồn
        public int NgayCanhBao { get; set; }         // NGAY_CANH_BAO_HSD trong ThamSoHeThong (mặc định 90)
    }

    public class DoanhThuNgayDTO
    {
        public string ThuHienThi { get; set; }
        public DateTime Ngay { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class CanhBaoKhoDTO
    {
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public DateTime? HanSuDung { get; set; }
        public int SoLuongTon { get; set; }
        public int SoNgayConLai { get; set; }        // DAL: số ngày còn hạn của lô (âm = đã hết hạn)
        public int MucTonToiThieu { get; set; }      // DAL: mức tồn tối thiểu của sản phẩm
        public string LoaiCanhBao { get; set; }      // DAL: "HET_HAN" | "SAP_HET_HAN" | "SAP_HET_HANG"
        public string TrangThaiCanhBao { get; set; } // BLL điền
        public int MauCanhBao { get; set; }          // BLL điền: TonKhoBLL.MAU_DO / MAU_CAM / MAU_VANG
    }

    public class NguoiDungHienTaiDTO
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string TenDangNhap { get; set; }
        public List<string> DanhSachMaQuyen { get; set; } = new List<string>();

        public bool CoQuyen(string maCode)
        {
            if (DanhSachMaQuyen != null && DanhSachMaQuyen.Count > 0)
                return DanhSachMaQuyen.Contains(maCode);

            return TenVaiTro == "Chủ nhà thuốc";
        }
    }
}