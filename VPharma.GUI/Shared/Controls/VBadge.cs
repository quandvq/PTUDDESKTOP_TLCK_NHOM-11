// Control VBadge
// Chức năng:
// - Nhãn trạng thái dạng viên thuốc (bo tròn hai đầu), tự co theo chữ.
// - Màu lấy qua ThemeManager.LayMauBadge: tự động theo chuỗi TrangThai (nhóm trong AppConstants),
//   hoặc chọn cố định ở thuộc tính Muc (ví dụ "Kê đơn" = ChuY, "Điểm tích lũy" = Tot).
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Cách chọn màu badge: TuDong theo TrangThai, hoặc một mức cố định.
    public enum VMucBadge
    {
        TuDong,
        Tot,
        ChuY,
        Loi,
        ThongTin,
        TrungTinh
    }

    // Badge trạng thái V-Pharma.
    [ToolboxItem(true)]
    public class VBadge : Label
    {
        private const int LeNgang = 10;
        private const int LeDoc = 3;
        private VMucBadge _muc = VMucBadge.TuDong;

        // Tạo badge tự co theo chữ, nền trong suốt quanh viên thuốc.
        public VBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            base.AutoSize = true;
            base.BackColor = Color.Transparent;
            base.Font = ThemeManager.StatusFont;
            base.ForeColor = ThemeManager.TextMuted;
        }

        // Chữ hiển thị và cũng là khóa tra nhóm màu (khi Muc = TuDong).
        [Category("V-Pharma")]
        [Description("Trạng thái hiển thị; khi Muc = TuDong thì màu theo nhóm trạng thái trong AppConstants.")]
        [DefaultValue("")]
        public string TrangThai
        {
            get { return base.Text; }
            set { base.Text = value ?? ""; }
        }

        // Mức màu cố định; TuDong thì tra theo TrangThai.
        [Category("V-Pharma")]
        [Description("Màu badge: TuDong (theo TrangThai) hoặc Tot, ChuY, Loi, ThongTin, TrungTinh.")]
        [DefaultValue(VMucBadge.TuDong)]
        public VMucBadge Muc
        {
            get { return _muc; }
            set
            {
                _muc = value;
                Invalidate();
            }
        }

        // Cặp màu (nền, chữ) đang dùng.
        private (Color Nen, Color Chu) LayMau()
        {
            switch (_muc)
            {
                case VMucBadge.Tot: return ThemeManager.LayMauBadge(MucTrangThai.Tot);
                case VMucBadge.ChuY: return ThemeManager.LayMauBadge(MucTrangThai.ChuY);
                case VMucBadge.Loi: return ThemeManager.LayMauBadge(MucTrangThai.Loi);
                case VMucBadge.ThongTin: return ThemeManager.LayMauBadge(MucTrangThai.ThongTin);
                case VMucBadge.TrungTinh: return ThemeManager.LayMauBadge(MucTrangThai.TrungTinh);
                default: return ThemeManager.LayMauBadge(TrangThai);
            }
        }

        // Kích thước vừa chữ cộng lề viên thuốc.
        public override Size GetPreferredSize(Size proposedSize)
        {
            Size chu = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font, Size.Empty,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            return new Size(chu.Width + 2 * LeNgang, chu.Height + 2 * LeDoc);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        // Vẽ viên thuốc chiếm cả control.
        protected override void OnPaint(PaintEventArgs e)
        {
            if (string.IsNullOrEmpty(Text)) return;
            var mau = LayMau();
            var khung = new Rectangle(0, 0, Width, Height);
            ThemeManager.VeVienThuoc(e.Graphics, khung, Text, Font, mau.Nen, mau.Chu, ContentAlignment.MiddleLeft, 0);
        }

        // ===== Thuộc tính do V-Pharma quyết định, không lưu vào Designer =====

        // Chữ đặt qua TrangThai.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = value; }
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

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        [DefaultValue(true)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }
    }
}
