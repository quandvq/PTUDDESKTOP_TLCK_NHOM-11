// Lớp HoaDonIn
// Chức năng:
// - Dựng bản in hóa đơn bán lẻ khổ giấy 80mm (máy in nhiệt) từ HoaDonInDTO.
// - XemVaIn: mở cửa sổ xem trước, người dùng bấm In trên đó để chọn máy in.
// - Chiều dài giấy tính theo nội dung (đo một lượt trước khi in) nên hóa đơn dài ngắn đều vừa.
// - Đơn vị vẽ: milimét.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using VPharma.DTO;
using VPharma.DTO.BanHang;

namespace VPharma.GUI.BanHang
{
    public static class HoaDonIn
    {
        private const float KhoGiayMm = 80f;
        private const float LeMm = 4f;
        private const float RongNoiDungMm = KhoGiayMm - 2 * LeMm;

        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        // Mở xem trước rồi in. banInLai = true thì có dòng "Bản in lại".
        public static void XemVaIn(IWin32Window chuSoHuu, HoaDonInDTO hd, bool banInLai)
        {
            using (PrintDocument tl = TaoTaiLieu(hd, banInLai))
            using (var xem = new PrintPreviewDialog())
            {
                xem.Document = tl;
                xem.UseAntiAlias = true;
                xem.Text = "In hóa đơn " + hd.SoHoaDon;
                xem.StartPosition = FormStartPosition.CenterScreen;
                xem.ClientSize = new Size(460, 720);
                xem.PrintPreviewControl.Zoom = 1.0;
                xem.ShowIcon = false;
                xem.ShowDialog(chuSoHuu);
            }
        }

        // Tài liệu in (dùng cho xem trước, in thẳng hoặc kiểm thử).
        public static PrintDocument TaoTaiLieu(HoaDonInDTO hd, bool banInLai)
        {
            float caoMm;
            using (var bmp = new Bitmap(10, 10))
            using (var g = Graphics.FromImage(bmp))
            {
                g.PageUnit = GraphicsUnit.Millimeter;
                caoMm = Ve(g, hd, banInLai);
            }

            var tl = new PrintDocument { DocumentName = "Hóa đơn " + hd.SoHoaDon };
            int rong = MmSangPhanTramInch(KhoGiayMm);
            int cao = MmSangPhanTramInch(caoMm + LeMm);
            tl.DefaultPageSettings.PaperSize = new PaperSize("Hóa đơn 80mm", rong, cao);
            tl.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            tl.OriginAtMargins = false;
            tl.PrintPage += (s, e) =>
            {
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                // Máy in có vùng không in được ở mép: dịch gốc về mép giấy thật.
                e.Graphics.TranslateTransform(-e.PageSettings.HardMarginX * 0.254f, -e.PageSettings.HardMarginY * 0.254f);
                Ve(e.Graphics, hd, banInLai);
                e.HasMorePages = false;
            };
            return tl;
        }

        private static int MmSangPhanTramInch(float mm)
        {
            return (int)Math.Ceiling(mm / 25.4f * 100f);
        }

        private static string Tien(decimal so)
        {
            return so.ToString("N0", ViVN);
        }

        // Vẽ toàn bộ hóa đơn, trả về chiều cao đã dùng (mm).
        private static float Ve(Graphics g, HoaDonInDTO hd, bool banInLai)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var chu = new Font("Segoe UI", 8f))
            using (var chuNho = new Font("Segoe UI", 7f))
            using (var dam = new Font("Segoe UI Semibold", 8f))
            using (var tieuDe = new Font("Segoe UI Semibold", 11f))
            using (var tong = new Font("Segoe UI Semibold", 10f))
            {
                var b = new ButVe(g, LeMm, RongNoiDungMm, LeMm);

                // Đầu: nhà thuốc.
                b.Giua(hd.TenNhaThuoc.ToUpper(ViVN), tieuDe);
                if (!string.IsNullOrEmpty(hd.DiaChiNhaThuoc)) b.Giua(hd.DiaChiNhaThuoc, chuNho);
                b.Cach(1.5f);
                b.Giua("HÓA ĐƠN BÁN LẺ", tong);
                if (banInLai) b.Giua("(Bản in lại " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + ")", chuNho);
                if (hd.TrangThai == AppConstants.TrangThaiDaHuy) b.Giua("*** HÓA ĐƠN ĐÃ HỦY ***", dam);
                else if (hd.TrangThai != AppConstants.TrangThaiDaThanhToan) b.Giua("Trạng thái: " + hd.TrangThai, dam);
                b.Cach(1.5f);

                b.TraiPhai("Số: " + hd.SoHoaDon, hd.NgayLap.ToString("dd/MM/yyyy HH:mm"), chu);
                b.Trai("Thu ngân: " + hd.TenNhanVien, chu);
                b.Trai("Khách hàng: " + (hd.TenKhachHang == null ? "Khách lẻ"
                       : hd.TenKhachHang + (string.IsNullOrEmpty(hd.SoDienThoaiKhach) ? "" : " - " + hd.SoDienThoaiKhach)), chu);
                b.Ke();

                // Các dòng hàng: tên (xuống dòng nếu dài), rồi "SL x đơn giá" ... thành tiền.
                b.TraiPhai("Sản phẩm", "Thành tiền", dam);
                b.Cach(0.5f);
                int stt = 1;
                foreach (var d in hd.Dong)
                {
                    b.Trai(stt++ + ". " + d.TenSanPham, chu);
                    b.TraiPhai("    " + d.SoLuong + " x " + Tien(d.DonGia) + "   Lô " + d.SoLo,
                               Tien(d.SoLuong * d.DonGia), chuNho);
                    if (d.TienGiam > 0) b.TraiPhai("    Giảm", "-" + Tien(d.TienGiam), chuNho);
                    b.Cach(0.8f);
                }
                b.Ke();

                // Tổng.
                b.TraiPhai("Tổng tiền hàng", Tien(hd.TongTienHang), chu);
                if (hd.TienGiamKhuyenMai > 0)
                {
                    b.TraiPhai("Khuyến mãi", "-" + Tien(hd.TienGiamKhuyenMai), chu);
                    // Tên chương trình thường dài: in dòng riêng, tự xuống dòng.
                    if (hd.TenKhuyenMai != null) b.Trai("    " + hd.TenKhuyenMai, chuNho);
                }
                if (hd.TienGiamVoucher > 0)
                    b.TraiPhai("Voucher" + (hd.MaVoucher == null ? "" : " " + hd.MaVoucher),
                               "-" + Tien(hd.TienGiamVoucher), chu);
                b.Cach(0.8f);
                b.TraiPhai("TỔNG THANH TOÁN", Tien(hd.TongThanhToan) + " ₫", tong);
                b.Cach(0.8f);
                b.TraiPhai("Hình thức", hd.PhuongThucTT, chu);
                if (hd.PhuongThucTT == "Tiền mặt")
                {
                    b.TraiPhai("Khách đưa", Tien(hd.TienKhachDua), chu);
                    b.TraiPhai("Tiền thối", Tien(hd.TienThoi), chu);
                }
                if (hd.TenKhachHang != null && hd.DiemCong > 0)
                    b.TraiPhai("Điểm tích lũy cộng thêm", "+" + hd.DiemCong, chu);
                b.Ke();

                b.Giua("Cảm ơn quý khách và hẹn gặp lại!", dam);
                b.Giua("Vui lòng kiểm tra thuốc và hạn dùng trước khi rời quầy.", chuNho);
                return b.Y;
            }
        }

        // Bút vẽ theo dòng từ trên xuống, giữ vị trí y hiện tại (mm).
        private sealed class ButVe
        {
            private readonly Graphics _g;
            private readonly float _x;
            private readonly float _rong;

            public ButVe(Graphics g, float x, float rong, float y)
            {
                _g = g;
                _x = x;
                _rong = rong;
                Y = y;
            }

            public float Y { get; private set; }

            public void Cach(float mm)
            {
                Y += mm;
            }

            public void Giua(string chu, Font font)
            {
                VeKhung(chu, font, StringAlignment.Center);
            }

            public void Trai(string chu, Font font)
            {
                VeKhung(chu, font, StringAlignment.Near);
            }

            private void VeKhung(string chu, Font font, StringAlignment canh)
            {
                using (var dd = new StringFormat { Alignment = canh })
                {
                    SizeF co = _g.MeasureString(chu, font, new SizeF(_rong, 1000f), dd);
                    _g.DrawString(chu, font, Brushes.Black, new RectangleF(_x, Y, _rong, co.Height), dd);
                    Y += co.Height;
                }
            }

            // Chữ trái và chữ phải trên cùng một dòng; chữ trái dài thì bị cắt "…" để không đè chữ phải.
            public void TraiPhai(string trai, string phai, Font font)
            {
                SizeF coPhai = _g.MeasureString(phai, font);
                float cao = Math.Max(coPhai.Height, _g.MeasureString("Ag", font).Height);
                float rongTrai = Math.Max(0, _rong - coPhai.Width - 1f);
                using (var ddTrai = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter })
                using (var ddPhai = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Far })
                {
                    _g.DrawString(trai, font, Brushes.Black, new RectangleF(_x, Y, rongTrai, cao), ddTrai);
                    _g.DrawString(phai, font, Brushes.Black, new RectangleF(_x, Y, _rong, cao), ddPhai);
                }
                Y += cao;
            }

            public void Ke()
            {
                Y += 1f;
                using (var but = new Pen(Color.Black, 0.2f) { DashStyle = DashStyle.Dash })
                    _g.DrawLine(but, _x, Y, _x + _rong, Y);
                Y += 1.5f;
            }
        }
    }
}
