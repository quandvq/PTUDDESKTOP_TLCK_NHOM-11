using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class KhachHangBLL
    {
        private KhachHangDAL dal = new KhachHangDAL();

        public int DemKhachHang(string tuKhoa)
        {
            return dal.DemKhachHang(tuKhoa);
        }

        public List<KhachHangDTO> LayTrang(string tuKhoa, int trang, int soDong)
        {
            return dal.LayTrang(tuKhoa, trang, soDong);
        }

        public List<LichSuMuaDTO> LayLichSuMua(int maKhachHang)
        {
            return dal.LayLichSuMua(maKhachHang);
        }

        public int TinhTongTrang(int tongSo, int soDong)
        {
            int tongTrang = (tongSo + soDong - 1) / soDong;
            if (tongTrang < 1) tongTrang = 1;
            return tongTrang;
        }

        public decimal TinhTongChi(List<LichSuMuaDTO> lichSu)
        {
            decimal tong = 0;
            foreach (LichSuMuaDTO ls in lichSu)
            {
                tong = tong + ls.TongThanhToan;
            }
            return tong;
        }

        public string Luu(KhachHangDTO k)
        {
            if (string.IsNullOrWhiteSpace(k.HoTen)) return "Vui lòng nhập họ tên.";
            if (string.IsNullOrWhiteSpace(k.SoDienThoai)) return "Vui lòng nhập số điện thoại.";

            k.HoTen = k.HoTen.Trim();
            k.SoDienThoai = k.SoDienThoai.Trim();

            if (k.HoTen.Length > 100) return "Họ tên tối đa 100 ký tự.";

            if (!Regex.IsMatch(k.SoDienThoai, @"^0\d{9}$"))
            {
                return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";
            }

            if (k.NgaySinh != null)
            {
                if (k.NgaySinh.Value > DateTime.Today) return "Ngày sinh không được lớn hơn ngày hiện tại.";
                if (k.NgaySinh.Value.Year < 1900) return "Ngày sinh không hợp lệ.";
            }

            if (k.GioiTinh != null && k.GioiTinh != "Nam" && k.GioiTinh != "Nữ")
            {
                return "Giới tính chỉ được chọn Nam hoặc Nữ.";
            }

            if (string.IsNullOrWhiteSpace(k.DiaChi))
            {
                k.DiaChi = null;
            }
            else
            {
                k.DiaChi = k.DiaChi.Trim();
                if (k.DiaChi.Length > 200) return "Địa chỉ tối đa 200 ký tự.";
            }

            int maTrung = dal.TimMaTheoSDT(k.SoDienThoai);
            if (maTrung != 0 && maTrung != k.MaKhachHang)
            {
                return "Số điện thoại đã được dùng cho khách hàng khác.";
            }

            if (k.MaKhachHang == 0)
            {
                k.MaKhachHang = dal.Them(k);
            }
            else
            {
                dal.Sua(k);
            }
            return null;
        }

        public string Xoa(int maKhachHang)
        {
            if (dal.DemHoaDon(maKhachHang) > 0) return "Khách hàng đã có hóa đơn, không thể xóa.";

            dal.Xoa(maKhachHang);
            return null;
        }
    }
}