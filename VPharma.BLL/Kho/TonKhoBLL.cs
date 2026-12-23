using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    public class TonKhoBLL
    {
        private TonKhoDAL dal = new TonKhoDAL();

        // Màu cảnh báo (GUI dựa vào số này để tô màu)
        public const int MAU_XANH = 0;   // bình thường
        public const int MAU_DO = 1;     // đã hết hạn / hết hàng
        public const int MAU_CAM = 2;    // hạn gấp (còn <= 30 ngày) / dưới mức tồn tối thiểu
        public const int MAU_VANG = 3;   // sắp hết hạn (còn <= số ngày cảnh báo, mặc định 90)

        // Lô còn từ đây trở xuống là "hạn gấp" (màu cam). Muốn đổi mốc thì sửa số này.
        public const int NGAY_HAN_GAP = 30;

        // Các trạng thái chữ
        public const string HET_HAN = "Đã hết hạn";
        public const string SAP_HET_HAN_GAP = "Sắp hết hạn gấp";
        public const string SAP_HET_HAN = "Sắp hết hạn";
        public const string CON_HAN = "Còn hạn";
        public const string HET_HANG = "Hết hàng";
        public const string SAP_HET_HANG = "Sắp hết hàng";
        public const string DU_HANG = "Đủ hàng";

        public int LayNgayCanhBao()
        {
            return dal.LayNgayCanhBao();
        }

        public List<NhomDTO> LayDanhSachNhom()
        {
            return dal.LayDanhSachNhom();
        }

        // ===== Tab 1: Theo sản phẩm =====
        public List<TonKhoSanPhamDTO> LayTheoSanPham(string tuKhoa, int? maNhom)
        {
            var ds = dal.LayTheoSanPham(tuKhoa, maNhom);

            foreach (var sp in ds)
            {
                if (sp.TonBanDuoc == 0)
                {
                    sp.TrangThai = HET_HANG;
                    sp.MauCanhBao = MAU_DO;
                }
                else if (sp.TonBanDuoc <= sp.MucTonToiThieu)
                {
                    sp.TrangThai = SAP_HET_HANG;   // tồn bán được <= mức tối thiểu (cùng quy tắc với Dashboard)
                    sp.MauCanhBao = MAU_CAM;
                }
                else
                {
                    sp.TrangThai = DU_HANG;
                    sp.MauCanhBao = MAU_XANH;
                }
            }
            return ds;
        }

        // ===== Tab 2: Theo lô =====
        public List<TonKhoLoDTO> LayTheoLo(string tuKhoa, int? maNhom)
        {
            int ngayCanhBao = dal.LayNgayCanhBao();
            int hanGap = Math.Min(NGAY_HAN_GAP, ngayCanhBao);
            var ds = dal.LayTheoLo(tuKhoa, maNhom);

            foreach (var lo in ds)
            {
                lo.SoNgayCon = (lo.HanSuDung.Date - DateTime.Today).Days;

                if (lo.SoNgayCon < 0)
                {
                    lo.TrangThai = HET_HAN;
                    lo.MauCanhBao = MAU_DO;
                }
                else if (lo.SoNgayCon <= hanGap)
                {
                    lo.TrangThai = SAP_HET_HAN_GAP;
                    lo.MauCanhBao = MAU_CAM;
                }
                else if (lo.SoNgayCon <= ngayCanhBao)
                {
                    lo.TrangThai = SAP_HET_HAN;
                    lo.MauCanhBao = MAU_VANG;
                }
                else
                {
                    lo.TrangThai = CON_HAN;
                    lo.MauCanhBao = MAU_XANH;
                }
            }
            return ds;
        }

        // ===== Tab 3: Cảnh báo =====
        // Gộp: lô hết hạn / sắp hết hạn  +  sản phẩm hết hàng / dưới mức tối thiểu
        public List<CanhBaoDTO> LayCanhBao(string tuKhoa, int? maNhom)
        {
            var ketQua = new List<CanhBaoDTO>();

            // 1. Cảnh báo theo lô (hạn dùng)
            foreach (var lo in LayTheoLo(tuKhoa, maNhom))
            {
                if (lo.MauCanhBao == MAU_XANH) continue;

                var cb = new CanhBaoDTO();
                cb.TenSanPham = lo.TenSanPham;
                cb.SoLo = lo.SoLo;
                cb.HanSuDung = lo.HanSuDung;
                cb.Ton = lo.SoLuongTon;
                cb.MauCanhBao = lo.MauCanhBao;
                cb.CanhBao = (lo.SoNgayCon < 0) ? HET_HAN : "Còn " + lo.SoNgayCon + " ngày";
                ketQua.Add(cb);
            }

            // 2. Cảnh báo theo sản phẩm (tồn)
            foreach (var sp in LayTheoSanPham(tuKhoa, maNhom))
            {
                if (sp.MauCanhBao == MAU_XANH) continue;

                var cb = new CanhBaoDTO();
                cb.TenSanPham = sp.TenSanPham;
                cb.SoLo = null;
                cb.HanSuDung = null;
                cb.Ton = sp.TonBanDuoc;
                cb.MauCanhBao = sp.MauCanhBao;
                cb.CanhBao = (sp.TonBanDuoc == 0) ? HET_HANG
                                                  : SAP_HET_HANG + " (tối thiểu " + sp.MucTonToiThieu + ")";
                ketQua.Add(cb);
            }

            // Đỏ trước, rồi cam, rồi vàng; cùng màu thì hạn dùng gần nhất lên trước.
            // Cảnh báo theo sản phẩm không có hạn dùng (null) xếp sau các lô: OrderBy mặc định đưa null lên đầu.
            return ketQua.OrderBy(x => x.MauCanhBao)
                         .ThenBy(x => x.HanSuDung ?? DateTime.MaxValue)
                         .ToList();
        }

        // ===== Tab 4: Lịch sử nhập – xuất =====
        public List<LichSuKhoDTO> LayLichSu(string tuKhoa, int? maNhom)
        {
            return dal.LayLichSu(tuKhoa, maNhom);
        }
    }
}