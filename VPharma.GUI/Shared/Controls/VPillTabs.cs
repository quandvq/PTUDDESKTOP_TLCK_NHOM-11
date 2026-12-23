// Control VPillTabs
// Chức năng:
// - Thẻ tab tự vẽ dạng viên thuốc: tab đang chọn nền MenuActiveBackground chữ MenuActiveText,
//   tab khác nền trắng viền Border chữ TextMuted. Không có khung viền quanh trang con.
// - Trang con lấp đầy vùng dưới dải tab (DisplayRectangle), nền trùng nền control cha.
// - Dùng như TabControl thường trong Designer (thêm TabPage, đặt Text); phím Ctrl+Tab vẫn chuyển tab.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Thẻ tab viên thuốc V-Pharma.
    [ToolboxItem(true)]
    public class VPillTabs : TabControl
    {
        // Khoảng cách từ dải tab tới nội dung trang.
        private const int CachNoiDung = 12;

        // Tạo thẻ tab tự vẽ, tab cao 34px.
        public VPillTabs()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.Font = ThemeManager.ButtonFont;
            base.SizeMode = TabSizeMode.Normal;
            base.ItemSize = new Size(0, 34);
            base.Padding = new Point(16, 4);
        }

        // Chiều cao dải tab (một hàng) tính từ mép trên.
        private int CaoDaiTab
        {
            get { return ItemSize.Height + 2; }
        }

        // Trang con lấp đầy vùng dưới dải tab, không chừa viền.
        public override Rectangle DisplayRectangle
        {
            get
            {
                int tren = CaoDaiTab + CachNoiDung;
                return new Rectangle(0, tren, Math.Max(0, Width), Math.Max(0, Height - tren));
            }
        }

        // Vẽ nền cha rồi từng tab dạng viên thuốc.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(MauNenCha());

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                var vien = new Rectangle(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                bool chon = i == SelectedIndex;

                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(vien, vien.Height / 2))
                {
                    using (var brush = new SolidBrush(chon ? ThemeManager.MenuActiveBackground : ThemeManager.Surface))
                        g.FillPath(brush, path);
                    if (!chon)
                    {
                        using (var pen = new Pen(ThemeManager.Border, 1f)) g.DrawPath(pen, path);
                    }
                }
                g.SmoothingMode = SmoothingMode.Default;

                TextRenderer.DrawText(g, TabPages[i].Text, Font, vien, chon ? ThemeManager.MenuActiveText : ThemeManager.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                if (chon && Focused && ShowFocusCues)
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(vien, vien.Height / 2))
                    using (var pen = new Pen(ThemeManager.Primary, 1.5f))
                    {
                        g.DrawPath(pen, path);
                    }
                    g.SmoothingMode = SmoothingMode.Default;
                }
            }
        }

        // Màu nền của control cha (vùng quanh các viên thuốc và nền trang con).
        private Color MauNenCha()
        {
            Color c = Parent != null ? Parent.BackColor : ThemeManager.PageBackground;
            return c.A < 255 ? ThemeManager.Surface : c;
        }

        // Nền trang con theo nền control cha. Chỉ đặt lúc chạy: ở Designer không đặt để khỏi ghi màu vào .Designer.cs.
        private void ApNenTrang()
        {
            if (DesignMode || (Site != null && Site.DesignMode)) return;
            Color nen = MauNenCha();
            foreach (TabPage page in TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = nen;
                page.Font = ThemeManager.BodyFont;
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            ApNenTrang();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            ApNenTrang();
            Invalidate();
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            base.OnParentBackColorChanged(e);
            ApNenTrang();
            Invalidate();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (Parent != null) ApNenTrang();
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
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

        // ===== Thuộc tính do V-Pharma quyết định, không lưu vào Designer =====

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        [DefaultValue(typeof(Size), "0, 34")]
        public new Size ItemSize
        {
            get { return base.ItemSize; }
            set { base.ItemSize = value; }
        }

        [DefaultValue(typeof(Point), "16, 4")]
        public new Point Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; }
        }
    }
}
