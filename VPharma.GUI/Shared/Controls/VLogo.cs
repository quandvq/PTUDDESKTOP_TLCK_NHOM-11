// Control VLogo
// Chức năng:
// - Logo V-Pharma: ô vuông bo góc nền trắng, viền LogoRing 2px, chữ (mặc định "V") màu Primary in đậm.
// - Dùng ở thanh bên màn hình chính và dải đầu form đăng nhập.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Logo chữ V của V-Pharma.
    [ToolboxItem(true)]
    public class VLogo : Control
    {
        private static readonly Font FontLogo = new Font("Segoe UI", 14F, FontStyle.Bold);

        // Tạo logo 40x40 chữ "V".
        public VLogo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            base.BackColor = Color.Transparent;
            base.Font = FontLogo;
            base.Text = "V";
            Size = new Size(40, 40);
        }

        protected override Size DefaultSize
        {
            get { return new Size(40, 40); }
        }

        // Trong VSidebar: tự vẽ đoạn chuyển sắc phía sau (không nhờ cha vẽ qua nền trong suốt); nơi khác giữ cách cũ.
        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (!VSidebar.VeNenSau(this, pevent.Graphics)) base.OnPaintBackground(pevent);
        }

        // Vẽ ô bo góc, viền 2px và chữ ở giữa.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var o = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(o, 10))
            {
                using (var brush = new SolidBrush(ThemeManager.Surface)) g.FillPath(brush, path);
                using (var pen = new Pen(ThemeManager.LogoRing, 2f)) g.DrawPath(pen, path);
            }
            g.SmoothingMode = SmoothingMode.Default;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ThemeManager.Primary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        // Chữ trong logo.
        [Category("V-Pharma")]
        [Description("Chữ trong logo.")]
        [DefaultValue("V")]
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = value; Invalidate(); }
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
    }
}
