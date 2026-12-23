using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class BaoCaoBLL
    {
        private readonly BaoCaoDAL _dal = new BaoCaoDAL();

        public List<DoanhThuDTO> LayDoanhThu(DateTime tuNgay, DateTime denNgay, bool theoThang)
        {
            KiemTraNgay(tuNgay, denNgay);

            DateTime tu = tuNgay.Date;
            DateTime truocNgay = denNgay.Date.AddDays(1); 

            List<DoanhThuDTO> tatCa = _dal.LayBanHang(tu, truocNgay, AppConstants.TrangThaiDaThanhToan);
            tatCa.AddRange(_dal.LayTraHang(tu, truocNgay));

            string dinhDang = theoThang ? "MM/yyyy" : "dd/MM/yyyy";

            var query = from d in tatCa
                        orderby d.Ngay
                        group d by d.Ngay.ToString(dinhDang) into g
                        select new DoanhThuDTO
                        {
                            Ngay = g.First().Ngay,
                            ThoiGian = g.Key,
                            SoHoaDon = g.Sum(x => x.SoHoaDon),
                            DoanhThu = g.Sum(x => x.DoanhThu),
                            TraHang = g.Sum(x => x.TraHang)
                        };
            return query.ToList();
        }

        public List<BaoCaoNhanVienDTO> LayTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return _dal.LayTheoNhanVien(tuNgay.Date, denNgay.Date.AddDays(1), AppConstants.TrangThaiDaThanhToan);
        }

        public List<BaoCaoBanChayDTO> LayBanChay(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return _dal.LayBanChay(tuNgay.Date, denNgay.Date.AddDays(1), AppConstants.TrangThaiDaThanhToan);
        }

        public List<BaoCaoNhapHangDTO> LayNhapHang(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return _dal.LayNhapHang(tuNgay.Date, denNgay.Date.AddDays(1));
        }

        
        public List<BaoCaoTonKhoDTO> LayTonKho()
        {
            int soNgayCanhBao;
            if (!int.TryParse(_dal.LayThamSo("NGAY_CANH_BAO_HSD"), out soNgayCanhBao))
                soNgayCanhBao = 90;

            List<BaoCaoTonKhoDTO> ds = _dal.LayTonKho();
            foreach (BaoCaoTonKhoDTO d in ds)
            {
                int conLai = (d.HanSuDung.Date - DateTime.Today).Days;

                if (conLai <= 0) d.TinhTrang = "Hết hạn";
                else if (conLai <= soNgayCanhBao) d.TinhTrang = "Sắp hết hạn";
                else d.TinhTrang = "Còn hạn";
            }
            return ds;
        }

        private void KiemTraNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new Exception("\"Từ ngày\" phải nhỏ hơn hoặc bằng \"Đến ngày\".");
        }
    }
}
