// Control VInfoBox
// Chức năng:
// - Hộp ghi chú/thông báo: nền màu container theo Loai, icon và nội dung chữ màu On* tương ứng, bo góc 8.
// - Loai: Tot (xác nhận), ChuY (lưu ý), Loi (báo lỗi), ThongTin (thông tin).
// - Nội dung tự xuống dòng trong khung; không chứa control con.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Loại hộp thông báo.
    public enum VLoaiInfo
    {
        Tot,
        ChuY,
        Loi,
        ThongTin
    }

    // Hộp thông báo V-Pharma. ControlDesigner: Designer không cho kéo control khác vào trong.
    [ToolboxItem(true)]
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
    public class VInfoBox : Panel
    {
        private VLoaiInfo _loai = VLoaiInfo.ThongTin;
        private string _noiDung = "";

        // Tạo hộp thông báo loại ThongTin.
        public VInfoBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            base.BorderStyle = BorderStyle.None;
            base.Padding = new Padding(12, 8, 12, 8);
            base.Font = ThemeManager.NoteFont;
        }

        // Loại thông báo, quyết định màu và icon.
        [Category("V-Pharma")]
        [Description("Loại thông báo: Tot, ChuY, Loi, ThongTin.")]
        [DefaultValue(VLoaiInfo.ThongTin)]
        public VLoaiInfo Loai
        {
            get { return _loai; }
            set
            {
                _loai = value;
                Invalidate();
            }
        }

        // Nội dung thông báo.
        [Category("V-Pharma")]
        [Description("Nội dung thông báo; tự xuống dòng.")]
        [DefaultValue("")]
        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        public string NoiDung
        {
            get { return _noiDung; }
            set
            {
                _noiDung = value ?? "";
                Invalidate();
            }
        }

        // Nền, chữ và icon theo loại.
        private void LayMau(out Color nen, out Color chu, out VIcon icon)
        {
            switch (_loai)
            {
                case VLoaiInfo.Tot: nen = ThemeManager.SuccessBackground; chu = ThemeManager.OnSuccess; icon = VIcon.ThanhCong; break;
                case VLoaiInfo.ChuY: nen = ThemeManager.WarningBackground; chu = ThemeManager.OnWarning; icon = VIcon.CanhBao; break;
                case VLoaiInfo.Loi: nen = ThemeManager.DangerBackground; chu = ThemeManager.OnDanger; icon = VIcon.Loi; break;
                default: nen = ThemeManager.InfoBackground; chu = ThemeManager.OnInfo; icon = VIcon.ThongTin; break;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color nenCha = Parent != null ? Parent.BackColor : ThemeManager.Surface;
            if (nenCha.A < 255) nenCha = ThemeManager.Surface;
            e.Graphics.Clear(nenCha);
        }

        // Vẽ khung bo góc 8, icon ở trái, nội dung bên phải icon.
        protected override void OnPaint(PaintEventArgs e)
        {
            Color nen, chu;
            VIcon icon;
            LayMau(out nen, out chu, out icon);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (var brush = new SolidBrush(nen))
            {
                g.FillPath(brush, path);
            }
            g.SmoothingMode = SmoothingMode.Default;

            const int coIcon = 18;
            int y = Padding.Top;
            int caoNoiDung = Math.Max(0, Height - Padding.Vertical);
            // Một dòng thì canh giữa theo chiều dọc; nhiều dòng thì icon nằm theo dòng đầu.
            Size coChu = TextRenderer.MeasureText(g, _noiDung, Font, new Size(Math.Max(1, Width - Padding.Horizontal - coIcon - 8), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            bool motDong = coChu.Height <= Font.Height + 2;

            var khungIcon = new Rectangle(Padding.Left, motDong ? y + (caoNoiDung - coIcon) / 2 : y, coIcon, coIcon);
            VIconGlyph.Ve(g, icon, khungIcon, chu, 11f);

            var khungChu = new Rectangle(khungIcon.Right + 8, y, Math.Max(0, Width - Padding.Right - khungIcon.Right - 8), caoNoiDung);
            TextRenderer.DrawText(g, _noiDung, Font, khungChu, chu,
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix
                | (motDong ? TextFormatFlags.VerticalCenter : TextFormatFlags.Top) | TextFormatFlags.EndEllipsis);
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
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = value; }
        }

        [DefaultValue(typeof(Padding), "12, 8, 12, 8")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; Invalidate(); }
        }
    }
}
