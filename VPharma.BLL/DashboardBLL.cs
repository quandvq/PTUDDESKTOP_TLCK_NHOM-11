using System;
using System.Collections.Generic;
using System.Linq;
using VPharma.DAL;
using VPharma.DTO;

namespace VPharma.BLL
{
    // Nghiệp vụ Dashboard: DAL chỉ trả số liệu thô, ở đây tính %, dựng đủ 7 ngày, gán nhãn / màu cảnh báo.
    // Màu, mốc "hạn gấp" và nhãn dùng chung hằng số với TonKhoBLL để hai màn hình hiện giống nhau.
    public class DashboardBLL : BaseBLL
    {
        // Số dòng tối đa của bảng "Cảnh báo kho" trên Dashboard.
        public const int SO_DONG_CANH_BAO = 15;

        private readonly DashboardDAL _dal = new DashboardDAL();

        public ServiceResult<List<string>> LayQuyenTheoVaiTro(int maVaiTro)
        {
            return Try(() =>
            {
                var ds = _dal.LayQuyenTheoVaiTro(maVaiTro);
                return ServiceResult<List<string>>.Ok(ds, "Thành công");
            });
        }

        public ServiceResult<DashboardThongKeDTO> LayThongKeTongQuan()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                var tk = _dal.LayThongKeTongQuan(DateTime.Today, ngayCanhBao);

                if (tk.DoanhThuHomQua > 0)
                    tk.PhanTramSoVoiHomQua = (double)((tk.DoanhThuHomNay - tk.DoanhThuHomQua) / tk.DoanhThuHomQua * 100);
                else
                    tk.PhanTramSoVoiHomQua = tk.DoanhThuHomNay > 0 ? 100 : 0;

                return ServiceResult<DashboardThongKeDTO>.Ok(tk, "Thành công");
            });
        }

        public ServiceResult<List<DoanhThuNgayDTO>> LayDoanhThu7NgayGanNhat()
        {
            return Try(() =>
            {
                DateTime homNay = DateTime.Today;
                var map = _dal.LayDoanhThuTheoNgay(homNay);

                var ds = new List<DoanhThuNgayDTO>();
                for (int i = 6; i >= 0; i--)
                {
                    DateTime ngay = homNay.AddDays(-i);
                    decimal doanhThu;
                    ds.Add(new DoanhThuNgayDTO
                    {
                        Ngay = ngay,
                        ThuHienThi = DoiThuTiengViet(ngay.DayOfWeek),
                        DoanhThu = map.TryGetValue(ngay, out doanhThu) ? doanhThu : 0
                    });
                }
                return ServiceResult<List<DoanhThuNgayDTO>>.Ok(ds, "Thành công");
            });
        }

        public ServiceResult<List<CanhBaoKhoDTO>> LayDanhSachCanhBaoKho()
        {
            return Try(() =>
            {
                int ngayCanhBao = _dal.LayNgayCanhBaoHSD();
                int hanGap = Math.Min(TonKhoBLL.NGAY_HAN_GAP, ngayCanhBao);
                var ds = _dal.LayDanhSachCanhBaoKho(DateTime.Today, ngayCanhBao);

                foreach (var cb in ds)
                {
                    if (cb.LoaiCanhBao == "HET_HAN")
                    {
                        cb.TrangThaiCanhBao = TonKhoBLL.HET_HAN;
                        cb.MauCanhBao = TonKhoBLL.MAU_DO;
                    }
                    else if (cb.LoaiCanhBao == "SAP_HET_HAN")
                    {
                        cb.TrangThaiCanhBao = "Còn " + cb.SoNgayConLai + " ngày";
                        cb.MauCanhBao = cb.SoNgayConLai <= hanGap ? TonKhoBLL.MAU_CAM : TonKhoBLL.MAU_VANG;
                    }
                    else
                    {
                        // Cùng nhãn với tab Cảnh báo của Tồn kho.
                        cb.TrangThaiCanhBao = cb.SoLuongTon == 0
                            ? TonKhoBLL.HET_HANG
                            : TonKhoBLL.SAP_HET_HANG + " (tối thiểu " + cb.MucTonToiThieu + ")";
                        cb.MauCanhBao = cb.SoLuongTon == 0 ? TonKhoBLL.MAU_DO : TonKhoBLL.MAU_CAM;
                    }
                }

                // Cùng thứ tự với Tồn kho: đỏ -> cam -> vàng; cùng màu thì hạn dùng gần nhất trước,
                // cảnh báo theo sản phẩm (không có hạn dùng) xếp sau các lô.
                var ketQua = ds
                    .OrderBy(x => x.MauCanhBao)
                    .ThenBy(x => x.HanSuDung ?? DateTime.MaxValue)
                    .ThenBy(x => x.SoLuongTon)
                    .Take(SO_DONG_CANH_BAO)
                    .ToList();
                return ServiceResult<List<CanhBaoKhoDTO>>.Ok(ketQua, "Thành công");
            });
        }

        private static string DoiThuTiengViet(DayOfWeek thu)
        {
            switch (thu)
            {
                case DayOfWeek.Monday: return "T2";
                case DayOfWeek.Tuesday: return "T3";
                case DayOfWeek.Wednesday: return "T4";
                case DayOfWeek.Thursday: return "T5";
                case DayOfWeek.Friday: return "T6";
                case DayOfWeek.Saturday: return "T7";
                default: return "CN";
            }
        }
    }
}
