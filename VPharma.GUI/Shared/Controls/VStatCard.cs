// Control VStatCard
// Chức năng:
// - Thẻ số liệu (KPI) của Dashboard: tiêu đề nhỏ, giá trị chữ lớn Semibold 22, chú thích dạng badge, icon góc phải.
// - Kế thừa VCard (nền trắng, viền Border, bo góc 12). Không chứa control con: mọi thứ vẽ trong OnPaint.
// - Màu chú thích theo MucChuThich (MucTrangThai); bấm vào thẻ kích hoạt Click như control thường.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Thẻ KPI V-Pharma. ControlDesigner: Designer không cho kéo control khác vào trong.
    [ToolboxItem(true)]
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
    public class VStatCard : VCard
    {
        private string _giaTri = "";
        private string _chuThich = "";
        private MucTrangThai _mucChuThich = MucTrangThai.TrungTinh;

        // Giá trị hiển thị lớn, ví dụ "4.250.000 đ".
        [Category("V-Pharma")]
        [Description("Giá trị hiển thị chữ lớn.")]
        [DefaultValue("")]
        public string GiaTri
        {
            get { return _giaTri; }
            set
            {
                _giaTri = value ?? "";
                Invalidate();
            }
        }

        // Chú thích hiện dạng badge, ví dụ "+12% so với hôm qua".
        [Category("V-Pharma")]
        [Description("Chú thích phía dưới, hiện dạng badge theo MucChuThich.")]
        [DefaultValue("")]
        public string ChuThich
        {
            get { return _chuThich; }
            set
            {
                _chuThich = value ?? "";
                Invalidate();
            }
        }

        // Mức màu của badge chú thích.
        [Category("V-Pharma")]
        [Description("Màu badge chú thích: Tot, ChuY, Loi, ThongTin, TrungTinh.")]
        [DefaultValue(MucTrangThai.TrungTinh)]
        public MucTrangThai MucChuThich
        {
            get { return _mucChuThich; }
            set
            {
                _mucChuThich = value;
                Invalidate();
            }
        }

        // Thẻ số liệu tự vẽ tiêu đề nhỏ, không chừa dải tiêu đề cho control con.
        protected override bool CoDaiTieuDe
        {
            get { return false; }
        }

        // Vẽ tiêu đề nhỏ, icon, giá trị và badge chú thích.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int rong = System.Math.Max(0, Width - 2 * LeTrong);

            var dongTieuDe = new Rectangle(LeTrong, LeTrong, rong - 28, 20);
            TextRenderer.DrawText(g, TieuDe, ThemeManager.NoteFont, dongTieuDe, ThemeManager.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            VeIcon(g, new Rectangle(Width - LeTrong - 22, LeTrong - 1, 22, 22));

            var dongGiaTri = new Rectangle(LeTrong, dongTieuDe.Bottom + 6, rong, 44);
            TextRenderer.DrawText(g, _giaTri, ThemeManager.KpiFont, dongGiaTri, ThemeManager.TextMain,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            if (_chuThich.Length > 0)
            {
                var mau = ThemeManager.LayMauBadge(_mucChuThich);
                var dongChuThich = new Rectangle(LeTrong - 8, dongGiaTri.Bottom + 6, rong + 16, 26);
                ThemeManager.VeVienThuoc(g, dongChuThich, _chuThich, ThemeManager.StatusFont, mau.Nen, mau.Chu,
                    ContentAlignment.MiddleLeft, 8);
            }
        }
    }
}
