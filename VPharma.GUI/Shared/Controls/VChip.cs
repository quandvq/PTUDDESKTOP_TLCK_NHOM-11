// Control VChip
// Chức năng:
// - Nhãn thông tin có icon, tự co theo chữ:
//   + Nen = KhongNen: chữ BodyFont màu TextMuted, không nền (ví dụ "Họ tên · Vai trò" ở đầu màn hình chính).
//   + Nen = một nhóm màu: viên thuốc nền/chữ theo LayMauBadge (ví dụ khách hàng "Tên · điểm",
//     "Ngày mua · Khách · Còn N ngày được trả").
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Nền của chip.
    public enum VNenChip
    {
        KhongNen,
        Tot,
        ChuY,
        Loi,
        ThongTin,
        TrungTinh,
        // Không nền, chữ trắng Semibold 11 (đặt trên dải màu Primary hoặc thanh bên).
        TrenNenToi,
        // Không nền, chữ NoteFont màu OnWarning (ghi chú quy định, ví dụ "Lô phải còn hạn ít nhất 180 ngày").
        GhiChuChuY
    }

    // Chip thông tin V-Pharma.
    [ToolboxItem(true)]
    public class VChip : Label
    {
        private const int CoIcon = 20;
        private const int CachIcon = 6;
        private VIcon _icon = VIcon.KhongCo;
        private VNenChip _nen = VNenChip.KhongNen;

        // Tạo chip không nền, tự co theo chữ.
        public VChip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            base.AutoSize = true;
            base.BackColor = Color.Transparent;
            ApFont();
        }

        // Icon trước chữ.
        [Category("V-Pharma")]
        [Description("Icon vẽ trước chữ.")]
        [DefaultValue(VIcon.KhongCo)]
        public VIcon Icon
        {
            get { return _icon; }
            set
            {
                _icon = value;
                CapNhatKichThuoc();
            }
        }

        // Nền chip.
        [Category("V-Pharma")]
        [Description("KhongNen: chữ xám không nền; các giá trị khác: viên thuốc theo màu nhóm trạng thái.")]
        [DefaultValue(VNenChip.KhongNen)]
        public VNenChip Nen
        {
            get { return _nen; }
            set
            {
                _nen = value;
                ApFont();
                CapNhatKichThuoc();
            }
        }

        private void ApFont()
        {
            base.Font = _nen == VNenChip.KhongNen ? ThemeManager.BodyFont
                : _nen == VNenChip.GhiChuChuY ? ThemeManager.NoteFont
                : _nen == VNenChip.TrenNenToi ? ThemeManager.SectionTitleFont
                : ThemeManager.NoteBoldFont;
        }

        private void CapNhatKichThuoc()
        {
            if (AutoSize) Size = GetPreferredSize(Size.Empty);
            Invalidate();
        }

        // Lề ngang khi có nền.
        private int LeNgang
        {
            get { return KhongVeNen ? 0 : 12; }
        }

        // Các kiểu chỉ có chữ (không vẽ nền viên thuốc).
        private bool KhongVeNen
        {
            get { return _nen == VNenChip.KhongNen || _nen == VNenChip.TrenNenToi || _nen == VNenChip.GhiChuChuY; }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size chu = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font, Size.Empty,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int rongIcon = _icon == VIcon.KhongCo ? 0 : CoIcon + CachIcon;
            return new Size(chu.Width + rongIcon + 2 * LeNgang + Padding.Horizontal,
                Math.Max(chu.Height, CoIcon) + (LeNgang == 0 ? 0 : 8) + Padding.Vertical);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        // Màu nền/chữ hiện tại.
        private void LayMau(out Color? nen, out Color chu)
        {
            if (KhongVeNen)
            {
                nen = null;
                chu = _nen == VNenChip.TrenNenToi ? ThemeManager.Surface
                    : _nen == VNenChip.GhiChuChuY ? ThemeManager.OnWarning : ThemeManager.TextMuted;
                return;
            }
            MucTrangThai muc = _nen == VNenChip.Tot ? MucTrangThai.Tot
                : _nen == VNenChip.ChuY ? MucTrangThai.ChuY
                : _nen == VNenChip.Loi ? MucTrangThai.Loi
                : _nen == VNenChip.ThongTin ? MucTrangThai.ThongTin
                : MucTrangThai.TrungTinh;
            var mau = ThemeManager.LayMauBadge(muc);
            nen = mau.Nen;
            chu = mau.Chu;
        }

        // Vẽ nền viên thuốc (nếu có), icon và chữ; canh giữa theo chiều dọc trong vùng trừ Padding.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color? nen;
            Color chu;
            LayMau(out nen, out chu);

            var vung = new Rectangle(Padding.Left, Padding.Top, Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));
            if (nen.HasValue)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(new Rectangle(vung.X, vung.Y, vung.Width - 1, vung.Height - 1), vung.Height / 2))
                using (var brush = new SolidBrush(nen.Value))
                {
                    g.FillPath(brush, path);
                }
                g.SmoothingMode = SmoothingMode.Default;
            }

            int x = vung.X + LeNgang;
            if (_icon != VIcon.KhongCo)
            {
                VIconGlyph.Ve(g, _icon, new Rectangle(x, vung.Y, CoIcon, vung.Height), chu, Font.SizeInPoints + 2f);
                x += CoIcon + CachIcon;
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, vung.Y, Math.Max(0, vung.Right - x), vung.Height), chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        // ===== Thuộc tính do V-Pharma quyết định, không lưu vào Designer =====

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

        [DefaultValue(true)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }
    }
}
