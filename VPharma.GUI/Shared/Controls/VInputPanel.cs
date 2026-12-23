// Control VInputPanel
// Chức năng:
// - Khung ô nhập bo góc 8: nền trắng, viền Border (viền Primary khi ô bên trong đang được chọn), icon tùy chọn ở trái.
// - Kéo một TextBox vào trong và đặt Dock = Fill: TextBox tự bỏ viền, canh giữa theo chiều dọc, chừa chỗ cho icon.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Khung ô nhập có icon của V-Pharma.
    [ToolboxItem(true)]
    public class VInputPanel : Panel
    {
        private const int LeNgang = 12;
        private const int RongIcon = 28;
        private VIcon _icon = VIcon.KhongCo;
        private bool _dangChon;

        // Tạo khung cao 40px.
        public VInputPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BackColor = ThemeManager.Surface;
            base.BorderStyle = BorderStyle.None;
            base.Font = ThemeManager.BodyFont;
        }

        protected override Size DefaultSize
        {
            get { return new Size(240, 40); }
        }

        // Icon ở mép trái.
        [Category("V-Pharma")]
        [Description("Icon ở mép trái ô nhập.")]
        [DefaultValue(VIcon.KhongCo)]
        public VIcon Icon
        {
            get { return _icon; }
            set
            {
                _icon = value;
                PerformLayout();
                Invalidate();
            }
        }

        // Vùng đặt TextBox: trừ icon và lề, canh giữa theo chiều cao một dòng chữ.
        public override Rectangle DisplayRectangle
        {
            get
            {
                int trai = LeNgang + (_icon == VIcon.KhongCo ? 0 : RongIcon);
                int caoChu = ThemeManager.BodyFont.Height + 2;
                int tren = Math.Max(0, (Height - caoChu) / 2);
                return new Rectangle(trai, tren, Math.Max(0, Width - trai - LeNgang), Math.Max(0, Height - 2 * tren));
            }
        }

        // TextBox đặt vào khung: bỏ viền, cùng nền, theo dõi chọn/bỏ chọn để đổi màu viền khung.
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            var txt = e.Control as TextBox;
            if (txt == null) return;
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = txt.ReadOnly ? ThemeManager.HeaderBackground : ThemeManager.Surface;
            txt.ForeColor = ThemeManager.TextMain;
            txt.Font = ThemeManager.BodyFont;
            txt.Enter += ONhap_Enter;
            txt.Leave += ONhap_Leave;
            txt.ReadOnlyChanged += ONhap_ReadOnlyChanged;
        }

        // Ô chỉ đọc: cả khung lẫn TextBox nền HeaderBackground.
        private bool ChiDoc
        {
            get
            {
                foreach (Control c in Controls)
                {
                    var txt = c as TextBox;
                    if (txt != null && txt.ReadOnly) return true;
                }
                return false;
            }
        }

        private void ONhap_ReadOnlyChanged(object sender, EventArgs e)
        {
            var txt = (TextBox)sender;
            txt.BackColor = txt.ReadOnly ? ThemeManager.HeaderBackground : ThemeManager.Surface;
            Invalidate();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            e.Control.Enter -= ONhap_Enter;
            e.Control.Leave -= ONhap_Leave;
            var txt = e.Control as TextBox;
            if (txt != null) txt.ReadOnlyChanged -= ONhap_ReadOnlyChanged;
        }

        private void ONhap_Enter(object sender, EventArgs e)
        {
            _dangChon = true;
            Invalidate();
        }

        private void ONhap_Leave(object sender, EventArgs e)
        {
            _dangChon = false;
            Invalidate();
        }

        // Bấm vào khung (ngoài TextBox) thì chọn TextBox bên trong.
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            foreach (Control c in Controls)
            {
                if (c is TextBox && c.CanFocus)
                {
                    c.Focus();
                    break;
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color nenCha = Parent != null ? Parent.BackColor : ThemeManager.Surface;
            if (nenCha.A < 255) nenCha = ThemeManager.Surface;
            e.Graphics.Clear(nenCha);
        }

        // Vẽ khung bo góc, viền và icon.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            {
                using (var brush = new SolidBrush(ChiDoc ? ThemeManager.HeaderBackground : ThemeManager.Surface)) g.FillPath(brush, path);
                using (var pen = new Pen(_dangChon ? ThemeManager.Primary : ThemeManager.Border, _dangChon ? 1.5f : 1f)) g.DrawPath(pen, path);
            }
            g.SmoothingMode = SmoothingMode.Default;

            if (_icon != VIcon.KhongCo)
                VIconGlyph.Ve(g, _icon, new Rectangle(LeNgang, 0, RongIcon - 8, Height), ThemeManager.TextMuted, 11f);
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
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = value; }
        }
    }
}
