// Control VCard
// Chức năng:
// - Khung chứa một khu vực của form: nền trắng, viền 1px màu Border, bo góc Radius (mặc định 12).
// - Tiêu đề (TieuDe) vẽ chữ Semibold 11 ở góc trên trái, cách mép 16px; icon (nếu có) ở góc trên phải.
// - Control đặt bên trong được neo (Dock) trong vùng dưới tiêu đề nhờ DisplayRectangle.
// - Màu, font không ghi vào Designer; Designer lưu TieuDe, Icon, MauIcon, Radius, vị trí và control con.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Màu icon trên thẻ (chọn trong Properties, không ghi mã màu vào Designer).
    public enum VMauIcon
    {
        Primary,
        Tot,
        ChuY,
        Loi,
        ThongTin,
        TrungTinh
    }

    // Khung chứa V-Pharma.
    [ToolboxItem(true)]
    public class VCard : Panel
    {
        // Lề trong cố định của thẻ.
        protected const int LeTrong = 16;
        // Chiều cao dải tiêu đề (chữ Semibold 11) và khoảng cách tới nội dung.
        protected const int CaoTieuDe = 24;
        protected const int CachNoiDung = 12;

        private string _tieuDe = "";
        private int _radius = 12;
        private VIcon _icon = VIcon.KhongCo;
        private VMauIcon _mauIcon = VMauIcon.Primary;

        // Tạo thẻ trắng, tự vẽ nền và viền.
        public VCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BackColor = ThemeManager.Surface;
            base.ForeColor = ThemeManager.TextMain;
            base.BorderStyle = BorderStyle.None;
            base.Padding = new Padding(LeTrong);
        }

        // ===== Thuộc tính V-Pharma =====

        // Tiêu đề khu vực, ví dụ "Thông tin khách hàng". Để trống thì nội dung bắt đầu ngay dưới lề trên.
        [Category("V-Pharma")]
        [Description("Tiêu đề khu vực, vẽ ở góc trên trái.")]
        [DefaultValue("")]
        public string TieuDe
        {
            get { return _tieuDe; }
            set
            {
                _tieuDe = value ?? "";
                PerformLayout();
                Invalidate();
            }
        }

        // Bán kính bo góc (px).
        [Category("V-Pharma")]
        [Description("Bán kính bo góc, tính bằng pixel.")]
        [DefaultValue(12)]
        public int Radius
        {
            get { return _radius; }
            set
            {
                _radius = Math.Max(0, value);
                Invalidate();
            }
        }

        // Icon ở góc trên phải.
        [Category("V-Pharma")]
        [Description("Icon ở góc trên phải thẻ.")]
        [DefaultValue(VIcon.KhongCo)]
        public VIcon Icon
        {
            get { return _icon; }
            set
            {
                _icon = value;
                Invalidate();
            }
        }

        // Màu icon theo nhóm trạng thái.
        [Category("V-Pharma")]
        [Description("Màu icon: Primary hoặc màu nhóm trạng thái.")]
        [DefaultValue(VMauIcon.Primary)]
        public VMauIcon MauIcon
        {
            get { return _mauIcon; }
            set
            {
                _mauIcon = value;
                Invalidate();
            }
        }

        // ===== Bố cục =====

        // Có dải tiêu đề không (thẻ con có thể tự vẽ tiêu đề kiểu khác).
        protected virtual bool CoDaiTieuDe
        {
            get { return _tieuDe.Length > 0 || _icon != VIcon.KhongCo; }
        }

        // Vùng đặt control con: trừ lề và dải tiêu đề.
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                if (!CoDaiTieuDe) return r;
                int tru = CaoTieuDe + CachNoiDung;
                return new Rectangle(r.X, r.Y + tru, r.Width, Math.Max(0, r.Height - tru));
            }
        }

        // ===== Vẽ =====

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color nenCha = Parent != null ? Parent.BackColor : ThemeManager.PageBackground;
            if (nenCha.A < 255) nenCha = ThemeManager.PageBackground;
            g.Clear(nenCha);

            var khung = new Rectangle(0, 0, Width - 1, Height - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(khung, _radius))
            {
                using (var brush = new SolidBrush(ThemeManager.Surface)) g.FillPath(brush, path);
                using (var pen = new Pen(ThemeManager.Border, 1f)) g.DrawPath(pen, path);
            }
            g.SmoothingMode = SmoothingMode.Default;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!CoDaiTieuDe) return;

            var dai = new Rectangle(LeTrong, LeTrong, Math.Max(0, Width - 2 * LeTrong), CaoTieuDe);
            if (_tieuDe.Length > 0)
            {
                TextRenderer.DrawText(e.Graphics, _tieuDe, ThemeManager.SectionTitleFont, dai, ThemeManager.TextMain,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
            VeIcon(e.Graphics, new Rectangle(dai.Right - CaoTieuDe, dai.Y, CaoTieuDe, CaoTieuDe));
        }

        // Vẽ icon của thẻ trong khung cho trước.
        protected void VeIcon(Graphics g, Rectangle khung)
        {
            if (_icon == VIcon.KhongCo) return;
            VIconGlyph.Ve(g, _icon, khung, LayMauIcon(_mauIcon), 13f);
        }

        // Màu icon theo lựa chọn MauIcon (dùng màu chữ On* để đủ tương phản trên nền trắng).
        protected static Color LayMauIcon(VMauIcon mau)
        {
            switch (mau)
            {
                case VMauIcon.Tot: return ThemeManager.Success;
                case VMauIcon.ChuY: return ThemeManager.Warning;
                case VMauIcon.Loi: return ThemeManager.Danger;
                case VMauIcon.ThongTin: return ThemeManager.Info;
                case VMauIcon.TrungTinh: return ThemeManager.TextMuted;
                default: return ThemeManager.Primary;
            }
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            base.OnParentBackColorChanged(e);
            Invalidate();
        }

        // ===== Thuộc tính do V-Pharma quyết định, không lưu vào Designer =====

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = value; }
        }

        // Lề trong 16px là mặc định; chỉ lưu vào Designer khi khác.
        [DefaultValue(typeof(Padding), "16, 16, 16, 16")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; }
        }
    }
}
