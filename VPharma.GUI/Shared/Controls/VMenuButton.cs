// Control VMenuButton
// Chức năng:
// - Nút menu trên thanh bên (VSidebar), tự vẽ:
//   + Thường: nền trong suốt, chữ và icon SidebarText.
//   + Rê chuột: ô bo góc 8 nền SidebarHover (màu đặc, không dùng alpha để không để lại bóng khi vẽ lại).
//   + Active: ô bo góc 8 nền MenuActiveBackground, chữ MenuActiveText.
// - MaChucNang: mã chức năng (ví dụ "BAN_HANG") để màn hình chính biết mở form nào.
// - Màu, font không ghi vào Designer; Designer lưu Icon, Active, MaChucNang, vị trí, kích thước.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Nút menu V-Pharma: Active = true là mục đang chọn.
    [ToolboxItem(true)]
    public class VMenuButton : Button
    {
        private bool _active;
        private bool _hover;
        private VIcon _icon = VIcon.KhongCo;
        private string _maChucNang = "";

        // Tạo nút menu ở trạng thái chưa chọn, tự vẽ toàn bộ.
        public VMenuButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            // ButtonBase bật Opaque (nền do ButtonBase.OnPaint vẽ). OnPaint ở đây không gọi base nên phải tắt Opaque
            // để WinForms gọi OnPaintBackground; nếu không, ô nút hiện lại ảnh cũ trong bộ đệm (bóng chữ mục khác).
            SetStyle(ControlStyles.Opaque, false);
            DoubleBuffered = true;
            base.FlatStyle = FlatStyle.Flat;
            base.FlatAppearance.BorderSize = 0;
            base.UseVisualStyleBackColor = false;
            base.BackColor = Color.Transparent;
            base.ForeColor = ThemeManager.SidebarText;
            base.Font = ThemeManager.ButtonFont;
            base.TextAlign = ContentAlignment.MiddleLeft;
            base.Padding = new Padding(14, 0, 8, 0);
            base.Cursor = Cursors.Hand;
        }

        // ===== Thuộc tính V-Pharma =====

        // Trạng thái đang chọn.
        [Category("V-Pharma")]
        [Description("Mục menu đang được chọn.")]
        [DefaultValue(false)]
        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value;
                base.ForeColor = value ? ThemeManager.MenuActiveText : ThemeManager.SidebarText;
                Invalidate();
            }
        }

        // Icon vẽ trước chữ.
        [Category("V-Pharma")]
        [Description("Icon vẽ trước chữ.")]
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

        // Mã chức năng mà nút mở (khớp mã quyền trong CSDL, ví dụ "BAN_HANG").
        [Category("V-Pharma")]
        [Description("Mã chức năng mà nút mở, ví dụ BAN_HANG.")]
        [DefaultValue("")]
        public string MaChucNang
        {
            get { return _maChucNang; }
            set { _maChucNang = value ?? ""; }
        }

        // ===== Vẽ =====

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

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled) _hover = false;
            Invalidate();
        }

        // Nền: tự vẽ đoạn chuyển sắc của VSidebar nằm sau nút. Không để control cha vẽ hộ qua BackColor trong suốt,
        // vì cơ chế đó (lồng nhiều tầng có double-buffer) làm hiện bóng chữ của mục khác lên nút.
        // Nút đặt ngoài VSidebar thì dùng cách vẽ nền mặc định.
        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (!VSidebar.VeNenSau(this, pevent.Graphics)) base.OnPaintBackground(pevent);
        }

        // Tự vẽ toàn bộ, không gọi base.OnPaint: ô bo góc (chỉ vẽ, không đặt Region), icon, chữ.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            var o = new Rectangle(0, 0, Width - 1, Height - 1);
            Color? nenO = _active ? ThemeManager.MenuActiveBackground
                : (_hover && Enabled) ? ThemeManager.SidebarHover
                : (Color?)null;
            if (nenO.HasValue)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(o, 8))
                using (var brush = new SolidBrush(nenO.Value))
                {
                    g.FillPath(brush, path);
                }
                g.SmoothingMode = SmoothingMode.Default;
            }

            if (Focused && ShowFocusCues)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(new Rectangle(1, 1, Width - 3, Height - 3), 7))
                using (var pen = new Pen(ThemeManager.LogoRing, 1.5f))
                {
                    g.DrawPath(pen, path);
                }
                g.SmoothingMode = SmoothingMode.Default;
            }

            Color chu = _active ? ThemeManager.MenuActiveText : ThemeManager.SidebarText;
            int x = Padding.Left;
            // Không có font icon trên máy thì LayKyTu trả chuỗi rỗng: bỏ icon, chữ dịch sang trái.
            if (VIconGlyph.LayKyTu(_icon).Length > 0)
            {
                VIconGlyph.Ve(g, _icon, new Rectangle(x, 0, 20, Height), chu, 12f);
                x += 20 + 12;
            }
            var vungChu = new Rectangle(x, 0, Math.Max(0, Width - x - Padding.Right), Height);
            TextRenderer.DrawText(g, Text, Font, vungChu, chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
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

        // ===== Giá trị mặc định của nút menu; chỉ lưu vào Designer khi khác =====

        [DefaultValue(ContentAlignment.MiddleLeft)]
        public override ContentAlignment TextAlign
        {
            get { return base.TextAlign; }
            set { base.TextAlign = value; }
        }

        [DefaultValue(typeof(Padding), "14, 0, 8, 0")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; Invalidate(); }
        }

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
