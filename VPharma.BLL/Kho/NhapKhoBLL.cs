
        using System;
using System.Data;
using System.Linq;
using VPharma.DAL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.BLL.Kho
    {
        public class NhapKhoBLL
        {
            private readonly NhapKhoDAL _dal = new NhapKhoDAL();
            public const int SO_NGAY_HSD_TOI_THIEU = 180;

            public DataTable LayDanhSachNCC() => _dal.LayDanhSachNCC();
            public DataTable LayDanhSachSanPham() => _dal.LayDanhSachSanPham();
            public DataTable LayDanhSachNhanVien() => _dal.LayDanhSachNhanVien();

            public string KiemTraDongNhap(ChiTietNhapDTO dong)
            {
                if (dong.MaSanPham <= 0)
                    return "Vui lòng chọn sản phẩm.";

                if (string.IsNullOrWhiteSpace(dong.SoLo))
                    return "Vui lòng nhập số lô.";

                if (dong.SoLuong <= 0)
                    return "Số lượng nhập phải lớn hơn 0.";

                if (dong.GiaNhap < 0)
                    return "Giá nhập không được âm.";

                if (dong.NgaySanXuat.HasValue && dong.NgaySanXuat.Value.Date > DateTime.Today)
                    return "Ngày sản xuất không được lớn hơn ngày hiện tại.";

                if (dong.NgaySanXuat.HasValue && dong.HanSuDung.Date <= dong.NgaySanXuat.Value.Date)
                    return "Hạn sử dụng phải lớn hơn ngày sản xuất.";

                // Điều kiện bắt buộc: từ chối lô hết hạn hoặc còn dưới 180 ngày
                DateTime mocToiThieu = DateTime.Today.AddDays(SO_NGAY_HSD_TOI_THIEU);
                if (dong.HanSuDung.Date < DateTime.Today)
                    return "Lô hàng đã hết hạn sử dụng. Không được phép nhập kho!";

                if (dong.HanSuDung.Date < mocToiThieu)
                    return $"Hạn sử dụng phải còn tối thiểu {SO_NGAY_HSD_TOI_THIEU} ngày kể từ hôm nay (từ {mocToiThieu:dd/MM/yyyy} trở đi).";

                return null; // Hợp lệ
            }

            public int LuuPhieuNhap(PhieuNhapDTO phieu, out string thongBaoLoi)
            {
                thongBaoLoi = null;

                if (string.IsNullOrWhiteSpace(phieu.SoPhieu))
                {
                    thongBaoLoi = "Số phiếu không được để trống.";
                    return -1;
                }

                if (phieu.MaNCC <= 0)
                {
                    thongBaoLoi = "Vui lòng chọn nhà cung cấp.";
                    return -1;
                }

                if (phieu.MaNhanVien <= 0)
                {
                    thongBaoLoi = "Vui lòng chọn nhân viên lập phiếu.";
                    return -1;
                }

                if (phieu.ChiTiet == null || phieu.ChiTiet.Count == 0)
                {
                    thongBaoLoi = "Phiếu nhập phải có ít nhất 1 dòng hàng.";
                    return -1;
                }

                foreach (var dong in phieu.ChiTiet)
                {
                    string err = KiemTraDongNhap(dong);
                    if (err != null)
                    {
                        thongBaoLoi = $"Sản phẩm '{dong.TenSanPham}' (Lô {dong.SoLo}): {err}";
                        return -1;
                    }
                }

                phieu.TongTien = phieu.ChiTiet.Sum(x => x.ThanhTien);

                try
                {
                    return _dal.LuuPhieuNhap(phieu);
                }
                catch (Exception ex)
                {
                    thongBaoLoi = "Lỗi lưu phiếu nhập: " + ex.Message;
                    return -1;
                }
            }
        }
    }


