// Control VButton
// Chức năng:
// - Nút dùng chung của V-Pharma, tự vẽ bo góc (GraphicsPath, AntiAlias) theo Kind bằng bảng màu ThemeManager.
// - Kind: Primary, Secondary, Danger, Warning, Tonal; nút vô hiệu hóa tự đổi sang nền HeaderBackground chữ Outline.
// - Icon (font Segoe Fluent Icons / Segoe MDL2 Assets) vẽ trước chữ.
// - Màu, font, kiểu viền không ghi vào Designer; Designer chỉ lưu Kind, Radius, Icon, vị trí, kích thước.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Nút V-Pharma: chọn kiểu ở thuộc tính Kind trong cửa sổ Properties.
    [ToolboxItem(true)]
    public class VButton : Button
    {
        private ThemeManager.ButtonKind _kind = ThemeManager.ButtonKind.Secondary;
        private int _radius = 8;
        private VIcon _icon = VIcon.KhongCo;
        private bool _hover;
        private bool _nhan;

        // Tạo nút kiểu Secondary, tự vẽ toàn bộ.
        public VButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            base.FlatStyle = FlatStyle.Flat;
            base.FlatAppearance.BorderSize = 0;
            base.UseVisualStyleBackColor = false;
            base.Font = ThemeManager.ButtonFont;
            base.Padding = new Padding(12, 0, 12, 0);
            base.MinimumSize = new Size(0, 34);
            base.Cursor = Cursors.Hand;
            ApMau();
        }

        // ===== Thuộc tính V-Pharma =====

        // Kiểu nút.
        [Category("V-Pharma")]
        [Description("Kiểu nút: Primary (nền teal), Secondary (nền trắng viền xám), Danger (nền đỏ nhạt), Warning (nền vàng nhạt), Tonal (nền teal nhạt).")]
        [DefaultValue(ThemeManager.ButtonKind.Secondary)]
        public ThemeManager.ButtonKind Kind
        {
            get { return _kind; }
            set
            {
                _kind = value;
                ApMau();
                Invalidate();
            }
        }

        // Bán kính bo góc (px).
        [Category("V-Pharma")]
        [Description("Bán kính bo góc, tính bằng pixel.")]
        [DefaultValue(8)]
        public int Radius
        {
            get { return _radius; }
            set
            {
                _radius = Math.Max(0, value);
                Invalidate();
            }
        }

        // Icon vẽ trước chữ.
        [Category("V-Pharma")]
        [Description("Icon vẽ trước chữ (font Segoe Fluent Icons, dự phòng Segoe MDL2 Assets).")]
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

        // ===== Vẽ =====

        // Đặt BackColor/ForeColor theo Kind để code đọc màu (nếu có) vẫn đúng.
        private void ApMau()
        {
            ThemeManager.MauNut mau = ThemeManager.LayMauNut(_kind, Enabled);
            base.BackColor = mau.Nen;
            base.ForeColor = mau.Chu;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            ApMau();
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _nhan = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _nhan = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _nhan = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        // Vẽ nền cha ở 4 góc, thân nút bo góc, viền, icon và chữ; có vòng focus khi chọn bằng bàn phím.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color nenCha = Parent != null ? Parent.BackColor : ThemeManager.PageBackground;
            if (nenCha.A < 255) nenCha = ThemeManager.Surface;
            g.Clear(nenCha);

            ThemeManager.MauNut mau = ThemeManager.LayMauNut(_kind, Enabled);
            Color nen = Enabled && (_hover || _nhan) ? mau.NenHover : mau.Nen;

            var khung = new Rectangle(0, 0, Width - 1, Height - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(khung, _radius))
            {
                using (var brush = new SolidBrush(nen)) g.FillPath(brush, path);
                using (var pen = new Pen(mau.Vien, 1f)) g.DrawPath(pen, path);
            }

            if (Focused && ShowFocusCues && Enabled)
            {
                var vongFocus = new Rectangle(2, 2, Width - 5, Height - 5);
                using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(vongFocus, Math.Max(0, _radius - 2)))
                using (var pen = new Pen(_kind == ThemeManager.ButtonKind.Primary ? ThemeManager.Surface : ThemeManager.Primary, 1.5f))
                {
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = SmoothingMode.Default;

            VeNoiDung(g, mau.Chu);
        }

        // Vẽ icon (nếu có) và chữ trong vùng trừ lề, canh theo TextAlign.
        private void VeNoiDung(Graphics g, Color mauChu)
        {
            Rectangle vung = new Rectangle(Padding.Left, Padding.Top,
                Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));

            float coIcon = Font.SizeInPoints + 1f;
            Size coIconPx = VIconGlyph.DoKichThuoc(g, _icon, coIcon);
            int khoangCach = coIconPx.IsEmpty || string.IsNullOrEmpty(Text) ? 0 : 8;
            Size coChu = string.IsNullOrEmpty(Text) ? Size.Empty
                : TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int rongNoiDung = Math.Min(vung.Width, coIconPx.Width + khoangCach + coChu.Width);

            int x;
            if (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.BottomLeft)
                x = vung.X;
            else if (TextAlign == ContentAlignment.MiddleRight || TextAlign == ContentAlignment.TopRight || TextAlign == ContentAlignment.BottomRight)
                x = vung.Right - rongNoiDung;
            else
                x = vung.X + (vung.Width - rongNoiDung) / 2;

            if (!coIconPx.IsEmpty)
            {
                VIconGlyph.Ve(g, _icon, new Rectangle(x, vung.Y, coIconPx.Width, vung.Height), mauChu, coIcon);
                x += coIconPx.Width + khoangCach;
            }

            if (!string.IsNullOrEmpty(Text))
            {
                var vungChu = new Rectangle(x, vung.Y, Math.Max(0, vung.Right - x), vung.Height);
                TextRenderer.DrawText(g, Text, Font, vungChu, mauChu,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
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
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatStyle FlatStyle
        {
            get { return base.FlatStyle; }
            set { base.FlatStyle = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatButtonAppearance FlatAppearance
        {
            get { return base.FlatAppearance; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool UseVisualStyleBackColor
        {
            get { return base.UseVisualStyleBackColor; }
            set { base.UseVisualStyleBackColor = value; }
        }

        // ===== Giá trị mặc định của nút V-Pharma; chỉ lưu vào Designer khi khác =====

        // Lề trong 12px hai bên.
        [DefaultValue(typeof(Padding), "12, 0, 12, 0")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; Invalidate(); }
        }

        // Không thấp hơn 34px.
        [DefaultValue(typeof(Size), "0, 34")]
        public override Size MinimumSize
        {
            get { return base.MinimumSize; }
            set { base.MinimumSize = value; }
        }

        // Con trỏ bàn tay.
        public override Cursor Cursor
        {
            get { return base.Cursor; }
            set { base.Cursor = value; }
        }

        private bool ShouldSerializeCursor()
        {
            return Cursor != Cursors.Hand;
        }

        public override void ResetCursor()
        {
            Cursor = Cursors.Hand;
        }
    }
}
