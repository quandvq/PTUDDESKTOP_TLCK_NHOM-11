using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    
    public class TraHangBLL
    {
        private readonly TraHangDAL _dal = new TraHangDAL();

       

        public HoaDonTraDTO TraCuu(string soHoaDon)
        {
            if (string.IsNullOrWhiteSpace(soHoaDon))
                throw new Exception("Vui lòng nhập số hóa đơn gốc.");

            HoaDonTraDTO hd = _dal.LayHoaDon(soHoaDon.Trim());

            if (hd == null)
                throw new Exception("Không tìm thấy hóa đơn " + soHoaDon.Trim() + ".");
            if (hd.TrangThai != AppConstants.TrangThaiDaThanhToan)
                throw new Exception("Chỉ nhận trả hàng với hóa đơn đã thanh toán.");

            KiemTraHanTra(hd);

            hd.ChiTiet = _dal.LayChiTiet(hd.MaHoaDon);
            foreach (ChiTietTraDTO ct in hd.ChiTiet)
                ct.TinhTrang = AppConstants.TinhTrangNguyenVen;

            if (!hd.ChiTiet.Any(ct => ct.ChoPhepTra))
                throw new Exception("Hóa đơn này không còn sản phẩm nào được trả.");

            return hd;
        }

       

        public decimal TinhTienHoan(ChiTietTraDTO ct)
        {
            if (!ct.ChoPhepTra || ct.SoLuongTra <= 0) return 0;

            return Math.Round(ct.SoLuongTra * ct.DonGiaHoan, 0);
        }

        public decimal TinhTongHoan(IEnumerable<ChiTietTraDTO> ds)
        {
            return ds.Sum(ct => ct.TienHoan);
        }

        public int TinhDiemThuHoi(HoaDonTraDTO hd, decimal tongTien)
        {
            
            if (hd == null || hd.MaKhachHang == null) return 0;

            decimal tienMoiDiem = LayThamSo("TIEN_MOI_DIEM", 10000);
            return (int)Math.Floor(tongTien / tienMoiDiem);
        }

        

        public string LuuPhieu(HoaDonTraDTO hd, string lyDo, int maNhanVien)
        {
            if (hd == null)
                throw new Exception("Chưa tra cứu hóa đơn gốc.");
            KiemTraHanTra(hd);

            List<ChiTietTraDTO> dsTra = hd.ChiTiet.Where(ct => ct.SoLuongTra > 0).ToList();
            KiemTraDanhSachTra(dsTra);

            if (string.IsNullOrWhiteSpace(lyDo))
                throw new Exception("Vui lòng nhập lý do trả.");

            decimal tongTien = TinhTongHoan(dsTra);
            int diem = TinhDiemThuHoi(hd, tongTien);

            return _dal.LuuPhieuTra(hd, dsTra, lyDo.Trim(), tongTien, diem, maNhanVien,
                                    AppConstants.TinhTrangNguyenVen);
        }

      
        private int LayThamSo(string maThamSo, int macDinh)
        {
            int giaTri;
            if (int.TryParse(_dal.LayThamSo(maThamSo, ""), out giaTri) && giaTri > 0)
                return giaTri;

            return macDinh;
        }

        private void KiemTraHanTra(HoaDonTraDTO hd)
        {
            int hanTra = LayThamSo("SO_NGAY_TRA_HANG", 7);
            int soNgayDaMua = (DateTime.Today - hd.NgayLap.Date).Days;

            hd.SoNgayConLai = hanTra - soNgayDaMua;
            if (hd.SoNgayConLai < 0)
                throw new Exception("Hóa đơn đã quá hạn trả hàng (" + hanTra + " ngày).");
        }

        private void KiemTraDanhSachTra(List<ChiTietTraDTO> dsTra)
        {
            if (dsTra.Count == 0)
                throw new Exception("Vui lòng nhập số lượng trả (lớn hơn 0) cho ít nhất một sản phẩm.");

            foreach (ChiTietTraDTO ct in dsTra)
            {
                if (!ct.ChoPhepTra)
                    throw new Exception("Sản phẩm \"" + ct.TenSanPham + "\" không được nhận trả.");
                if (ct.SoLuongTra > ct.ConLai)
                    throw new Exception("Sản phẩm \"" + ct.TenSanPham + "\" chỉ còn trả được tối đa " + ct.ConLai + ".");

                ct.TienHoan = TinhTienHoan(ct);
            }
        }
    }
}
