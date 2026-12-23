using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.BLL.Kho
{
    public class XuatHuyBLL
    {
        private readonly XuatHuyDAL dal = new XuatHuyDAL();

        public List<LoHangDTO> LayLoConTon()
        {
            return dal.LayLoConTon();
        }

        public string LaySoPhieuMoi()
        {
            return dal.LaySoPhieuMoi();
        }

       
        public ChiTietHuyDTO TaoDongHuy(List<ChiTietHuyDTO> dsHuy, LoHangDTO lo,
                                        int soLuong, string lyDo)
        {
            if (soLuong <= 0)
                throw new InvalidOperationException("Số lượng hủy phải lớn hơn 0.");

            if (soLuong > lo.SoLuongTon)
                throw new InvalidOperationException("Lô này chỉ còn tồn " + lo.SoLuongTon + ".");

            if (dsHuy.Any(d => d.MaLo == lo.MaLo))
                throw new InvalidOperationException("Lô này đã có trong phiếu.");

            return new ChiTietHuyDTO(lo.MaLo, lo.SoLo, lo.TenSanPham, lo.HanSuDung,
                                     soLuong, lo.GiaNhap, lyDo);
        }

       
        public List<ChiTietHuyDTO> LayDongLoHetHan(List<LoHangDTO> dsLo, List<ChiTietHuyDTO> dsHuy)
        {
            var query = from l in dsLo
                        where l.HanSuDung.Date < DateTime.Today
                              && !dsHuy.Any(d => d.MaLo == l.MaLo)
                        select new ChiTietHuyDTO(l.MaLo, l.SoLo, l.TenSanPham, l.HanSuDung,
                                                 l.SoLuongTon, l.GiaNhap, "Hết hạn sử dụng");
            return query.ToList();
        }

        public decimal TinhTongGiaTri(List<ChiTietHuyDTO> dsHuy)
        {
            return dsHuy.Sum(d => d.GiaTri);
        }

        
        public void LuuPhieu(string soPhieu, DateTime ngayLap, int maNhanVien, string ghiChu,
                             List<ChiTietHuyDTO> dsHuy)
        {
            if (dsHuy.Count == 0)
                throw new InvalidOperationException("Phiếu chưa có dòng hủy nào.");

            if (dsHuy.Any(d => d.SoLuong <= 0))
                throw new InvalidOperationException("Số lượng hủy phải lớn hơn 0.");

            decimal tong = TinhTongGiaTri(dsHuy);

            dal.LuuPhieu(soPhieu, ngayLap, maNhanVien, ghiChu, tong, dsHuy);
        }
    }
}
