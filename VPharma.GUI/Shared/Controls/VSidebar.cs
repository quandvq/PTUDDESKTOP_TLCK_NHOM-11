// Control VSidebar, VSidebarMenu
// Chức năng:
// - VSidebar: thanh bên của màn hình chính, nền chuyển sắc dọc SidebarFrom -> SidebarVia -> SidebarTo
//   (LinearGradientBrush + ColorBlend 3 điểm), vẽ trong OnPaintBackground; chữ mặc định SidebarText.
// - Mọi control đặt trong VSidebar (VSidebarMenu, VSidebarPanel, VSidebarLabel, VMenuButton, VLogo) tự vẽ đúng
//   đoạn chuyển sắc nằm phía sau mình bằng VSidebar.VeNenSau, KHÔNG nhờ control cha vẽ hộ qua BackColor trong suốt:
//   cơ chế trong suốt của WinForms lồng nhiều tầng có double-buffer làm hiện bóng chữ của control khác.
// - VSidebarMenu: vùng chứa các mục menu (FlowLayoutPanel, AutoScroll). Cuộn thì vẽ lại toàn bộ để không lệch dải màu.
// - VSidebarPanel: Panel thường trong thanh bên (ví dụ khối logo). VSidebarLabel: nhãn trên thanh bên.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Thanh bên V-Pharma.
    [ToolboxItem(true)]
    public class VSidebar : Panel
    {
        // Tạo thanh bên với nền chuyển sắc.
        public VSidebar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            ResizeRedraw = true;
            // Màu nền "đại diện" (giữa dải) cho control con không trong suốt.
            base.BackColor = ThemeManager.SidebarVia;
            base.ForeColor = ThemeManager.SidebarText;
        }

        // Vẽ đoạn chuyển sắc ứng với vùng 'vung' (toạ độ của g) khi cả dải cao 'caoDai' và vùng bắt đầu ở 'yTrongDai'.
        internal static void VeNen(Graphics g, Rectangle vung, int yTrongDai, int caoDai)
        {
            if (vung.Width <= 0 || vung.Height <= 0 || caoDai <= 0) return;

            // Khung của brush là cả dải, nới 1px hai đầu: tránh lỗi GDI+ lặp màu đầu dải thành vệt tối ở mép dưới.
            var dai = new Rectangle(vung.X, vung.Y - yTrongDai - 1, Math.Max(1, vung.Width), caoDai + 2);
            using (var brush = new LinearGradientBrush(dai, ThemeManager.SidebarFrom, ThemeManager.SidebarTo, LinearGradientMode.Vertical))
            {
                var blend = new ColorBlend(3);
                blend.Colors = new[] { ThemeManager.SidebarFrom, ThemeManager.SidebarVia, ThemeManager.SidebarTo };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                brush.InterpolationColors = blend;
                g.FillRectangle(brush, vung);
            }
        }

        // Vẽ đoạn chuyển sắc nằm sau control c (c ở bất kỳ tầng nào bên trong một VSidebar). Trả false nếu c không nằm trong VSidebar.
        public static bool VeNenSau(Control c, Graphics g)
        {
            Control p = c.Parent;
            while (p != null && !(p is VSidebar)) p = p.Parent;
            var sidebar = p as VSidebar;
            if (sidebar == null || !c.IsHandleCreated || !sidebar.IsHandleCreated) return false;
            int y = sidebar.PointToClient(c.PointToScreen(Point.Empty)).Y;
            VeNen(g, c.ClientRectangle, y, sidebar.ClientSize.Height);
            return true;
        }

        // Vẽ nền chuyển sắc dọc 3 điểm.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            VeNen(e.Graphics, ClientRectangle, 0, ClientSize.Height);
        }

        // Đổi kích thước thì vẽ lại cả dải (để control con trong suốt cũng vẽ lại theo).
        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Invalidate(true);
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
    }

    // Vùng menu cuộn được bên trong VSidebar.
    [ToolboxItem(true)]
    public class VSidebarMenu : FlowLayoutPanel
    {
        public VSidebarMenu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BackColor = ThemeManager.SidebarVia;
            base.ForeColor = ThemeManager.SidebarText;
        }

        // Vẽ đúng đoạn chuyển sắc của VSidebar nằm sau vùng này (cố định theo VSidebar, không cuộn theo nội dung).
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!VSidebar.VeNenSau(this, e.Graphics))
                using (var b = new SolidBrush(ThemeManager.SidebarVia)) e.Graphics.FillRectangle(b, ClientRectangle);
        }

        // Cuộn: Windows dịch ảnh cũ rồi chỉ vẽ phần mới lộ ra, làm lệch dải màu và để lại bóng chữ; vẽ lại toàn bộ.
        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate(true);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Invalidate(true);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            Invalidate(true);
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

    // Panel thường đặt trong VSidebar (ví dụ khối logo): nền là đoạn chuyển sắc phía sau.
    [ToolboxItem(true)]
    public class VSidebarPanel : Panel
    {
        public VSidebarPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BackColor = ThemeManager.SidebarVia;
            base.ForeColor = ThemeManager.SidebarText;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!VSidebar.VeNenSau(this, e.Graphics)) base.OnPaintBackground(e);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }
    }

    // Nhãn đặt trong VSidebar (tiêu đề nhóm menu, tên nhà thuốc): nền là đoạn chuyển sắc phía sau, chữ SidebarText.
    [ToolboxItem(true)]
    public class VSidebarLabel : Label
    {
        public VSidebarLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BackColor = ThemeManager.SidebarVia;
            base.ForeColor = ThemeManager.SidebarText;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!VSidebar.VeNenSau(this, e.Graphics)) base.OnPaintBackground(e);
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