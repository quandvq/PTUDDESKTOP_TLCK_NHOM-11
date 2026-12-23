// Lớp tiện ích giao diện ThemeManager
// Chức năng:
// - Lưu bảng màu và phông chữ chung của V-Pharma (bảng màu teal theo wireframe V-Pharma 2, trang 18).
// - Áp style cho form, nút, ô nhập, bảng, menu bên và thẻ KPI.
// - Phân loại trạng thái nghiệp vụ thành MucTrangThai và trả cặp màu badge tương ứng.
//
// Quy tắc màu chữ:
// - Chữ trên nền nhạt (SuccessBackground, WarningBackground, DangerBackground, InfoBackground) dùng token On* tương ứng.
// - Không dùng Success hay Warning làm màu chữ trên nền trắng (thiếu tương phản); dùng OnSuccess / OnWarning.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Mức trạng thái dùng để chọn màu badge.
    public enum MucTrangThai
    {
        Tot,
        ChuY,
        Loi,
        ThongTin,
        TrungTinh
    }

    // Lớp tầng giao diện quản lý màu sắc, phông chữ và style dùng chung cho mọi biểu mẫu.
    public static class ThemeManager
    {
        // ===== Màu chính =====
        public static readonly Color Primary = Hex("#006B68");
        public static readonly Color PrimaryHover = Hex("#005A56");
        public static readonly Color PageBackground = Hex("#F8FAFC");
        public static readonly Color Surface = Hex("#FFFFFF");
        public static readonly Color TextMain = Hex("#0F172A");
        public static readonly Color TextMuted = Hex("#475569");
        // Viền đậm hơn Border, cũng dùng cho chữ của nút vô hiệu hóa.
        public static readonly Color Outline = Hex("#64748B");
        public static readonly Color Border = Hex("#E2E8F0");
        public static readonly Color HeaderBackground = Hex("#F1F5F9");
        // Nền dòng xen kẽ trong bảng.
        public static readonly Color RowAlternate = Hex("#FCFDFE");
        public static readonly Color MenuActiveBackground = Hex("#E6FAF5");
        public static readonly Color MenuActiveText = Hex("#005A56");
        public static readonly Color MenuHover = Hex("#F0FDFA");

        // ===== Màu trạng thái: X là màu nhấn, XBackground là nền container, OnX là chữ đặt trên nền container =====
        // Tốt / thành công.
        public static readonly Color Success = Hex("#059669");
        public static readonly Color SuccessBackground = Hex("#D1FAE5");
        public static readonly Color OnSuccess = Hex("#065F46");
        // Cần chú ý (sắp hết hạn, dưới mức tối thiểu, chờ duyệt hủy).
        public static readonly Color Warning = Hex("#D97706");
        public static readonly Color WarningBackground = Hex("#FEF3C7");
        public static readonly Color OnWarning = Hex("#78350F");
        // Lỗi, đã hủy, ngừng. Danger đủ tương phản để làm chữ trên nền trắng (~4.8:1).
        public static readonly Color Danger = Hex("#DC2626");
        public static readonly Color DangerBackground = Hex("#FEE2E2");
        public static readonly Color OnDanger = Hex("#991B1B");
        // Thông tin trung lập có nhấn (sắp diễn ra, chờ duyệt, khách mới).
        public static readonly Color Info = Hex("#6D28D9");
        public static readonly Color InfoBackground = Hex("#EDE9FE");
        public static readonly Color OnInfo = Hex("#4C1D95");

        // ===== Thanh bên (sidebar) chuyển sắc dọc 3 điểm =====
        public static readonly Color SidebarFrom = Hex("#00423F");
        public static readonly Color SidebarVia = Hex("#005B57");
        public static readonly Color SidebarTo = Hex("#00736B");
        public static readonly Color SidebarText = Hex("#F0FDFA");
        // Nền ô menu khi rê chuột trên thanh bên. Màu đặc: màu có alpha vẽ chồng lên nhau mỗi lần vẽ lại và để lại bóng.
        public static readonly Color SidebarHover = Hex("#0E6A65");
        // Viền ô logo chữ "V".
        public static readonly Color LogoRing = Hex("#6EE7B7");

        // ===== Biểu đồ =====
        public static readonly Color ChartToday = Hex("#05CD99");
        public static readonly Color ChartNormal = Hex("#5B4FE9");

        // ===== Phông chữ =====
        public static readonly Font BodyFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font NoteFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
        public static readonly Font PageTitleFont = new Font("Segoe UI Semibold", 14F, FontStyle.Regular);
        public static readonly Font LargeTitleFont = new Font("Segoe UI Semibold", 18F, FontStyle.Regular);
        public static readonly Font KpiFont = new Font("Segoe UI Semibold", 22F, FontStyle.Regular);
        public static readonly Font StatusFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        // Nhãn phía trên ô nhập (ví dụ "Số hóa đơn gốc").
        public static readonly Font CaptionFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        // Tiêu đề nhóm menu chữ hoa (TỔNG QUAN, BÁN HÀNG...).
        public static readonly Font MenuGroupFont = new Font("Segoe UI Semibold", 8F, FontStyle.Regular);
        public static readonly Font NoteBoldFont = new Font("Segoe UI Semibold", 9F, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
        public static readonly Font SectionTitleFont = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        // Số tiền lớn (Khách phải trả, Tổng tiền hoàn).
        public static readonly Font AmountFont = new Font("Segoe UI Semibold", 16F, FontStyle.Regular);
        // Chữ máy (mã lô, chuỗi kết nối ở thanh trạng thái).
        public static readonly Font MonoFont = new Font("Consolas", 8.5F, FontStyle.Regular);

        // Đổi chuỗi #RRGGBB thành Color.
        private static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        // ===== Biểu mẫu =====

        // Áp nền, phông chữ cho biểu mẫu rồi duyệt toàn bộ điều khiển con để áp style theo loại.
        public static void ApplyForm(Form form)
        {
            if (form == null) return;

            form.BackColor = PageBackground;
            form.ForeColor = TextMain;
            form.Font = BodyFont;
            ApplyChildren(form.Controls);
        }

        // Duyệt đệ quy các điều khiển con và áp style mặc định theo loại điều khiển.
        // Control V-Pharma (VButton, VMenuButton, VGrid, VPillTabs, VCard...) tự giữ style nên bỏ qua.
        private static void ApplyChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is VMenuButton || c is VButton)
                {
                    // Tự vẽ theo Kind / Active.
                }
                else if (c is Button)
                {
                    StyleButton((Button)c, ButtonKind.Secondary);
                }
                else if (c is TextBox && !(c.Parent is VInputPanel))
                {
                    StyleTextBox((TextBox)c);
                }
                else if (c is ComboBox)
                {
                    StyleComboBox((ComboBox)c);
                }
                else if (c is DateTimePicker)
                {
                    StyleDateTimePicker((DateTimePicker)c);
                }
                else if (c is NumericUpDown)
                {
                    StyleNumericUpDown((NumericUpDown)c);
                }
                else if (c is CheckBox || c is RadioButton)
                {
                    ((ButtonBase)c).FlatStyle = FlatStyle.Flat;
                    c.ForeColor = TextMain;
                }
                else if (c is ListBox)
                {
                    var list = (ListBox)c;
                    list.BorderStyle = BorderStyle.FixedSingle;
                    list.BackColor = Surface;
                    list.ForeColor = TextMain;
                }
                else if (c is TreeView)
                {
                    var tree = (TreeView)c;
                    tree.BorderStyle = BorderStyle.FixedSingle;
                    tree.BackColor = Surface;
                    tree.ForeColor = TextMain;
                }
                else if (c is TabControl && !(c is VPillTabs))
                {
                    StyleTabControl((TabControl)c);
                }
                else if (c is DataGridView && !(c is VGrid))
                {
                    StyleGrid((DataGridView)c);
                }
                else if (c is GroupBox)
                {
                    // Chỉ tiêu đề GroupBox màu nhạt: điều khiển con kế thừa ForeColor của cha nên đặt lại màu chữ chính cho chúng.
                    c.ForeColor = TextMuted;
                    foreach (Control child in c.Controls)
                    {
                        if (child is VTitle || child is VButton || child is VBadge) continue;
                        child.ForeColor = TextMain;
                    }
                }

                // Không duyệt vào bên trong bảng (thanh cuộn, ô đang sửa) vì StyleGrid đã lo phần này,
                // và bên trong NumericUpDown (ô sửa bên trong là TextBox, áp StyleTextBox sẽ thành hai lớp viền).
                if (c.HasChildren && !(c is DataGridView) && !(c is NumericUpDown)) ApplyChildren(c.Controls);
            }
        }

        // ===== Nút =====

        // Kiểu nút theo wireframe 2.
        public enum ButtonKind
        {
            // Nền Primary, chữ trắng.
            Primary,
            // Nền trắng, viền Border, chữ TextMain.
            Secondary,
            // Nền DangerBackground, chữ OnDanger.
            Danger,
            // Nền WarningBackground, chữ OnWarning.
            Warning,
            // Nền MenuActiveBackground, chữ MenuActiveText.
            Tonal
        }

        // Kiểu đã áp cho từng nút, để bật lại (Enabled = true) thì tô lại đúng kiểu cũ.
        // ConditionalWeakTable không giữ nút đã hủy trong bộ nhớ.
        private sealed class KieuNut
        {
            public ButtonKind Kind;
        }

        private static readonly ConditionalWeakTable<Button, KieuNut> _kieuNut = new ConditionalWeakTable<Button, KieuNut>();

        // Áp style cho nút theo kiểu. Không đổi chiều cao hay lề: nút giữ kích thước đặt trong Designer, chỉ không thấp hơn 34px.
        public static void StyleButton(Button button, ButtonKind kind)
        {
            if (button == null) return;

            _kieuNut.GetValue(button, b => new KieuNut()).Kind = kind;

            // Gỡ rồi gắn lại để mỗi nút chỉ có đúng một handler dù StyleButton được gọi nhiều lần.
            button.EnabledChanged -= Nut_EnabledChanged;
            button.EnabledChanged += Nut_EnabledChanged;

            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = ButtonFont;
            button.MinimumSize = new Size(0, 34);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 1;

            ApMauNut(button, kind);
        }

        // Nút đổi trạng thái bật/tắt: tô lại theo kiểu đã lưu.
        private static void Nut_EnabledChanged(object sender, EventArgs e)
        {
            var button = sender as Button;
            KieuNut kieu;
            if (button != null && _kieuNut.TryGetValue(button, out kieu)) ApMauNut(button, kieu.Kind);
        }

        // Tô màu nền, chữ, viền của nút (Button thường) theo kiểu và trạng thái Enabled.
        private static void ApMauNut(Button button, ButtonKind kind)
        {
            MauNut mau = LayMauNut(kind, button.Enabled);
            button.BackColor = mau.Nen;
            button.ForeColor = mau.Chu;
            button.FlatAppearance.BorderColor = mau.Vien;
            button.FlatAppearance.MouseOverBackColor = mau.NenHover;
            button.FlatAppearance.MouseDownBackColor = mau.NenHover;
        }

        // Bộ màu của một nút: nền, chữ, viền, nền khi rê chuột.
        public struct MauNut
        {
            public Color Nen;
            public Color Chu;
            public Color Vien;
            public Color NenHover;
        }

        // Bộ màu theo kiểu nút; dùng chung cho Button thường và VButton tự vẽ.
        public static MauNut LayMauNut(ButtonKind kind, bool enabled)
        {
            if (!enabled)
                return new MauNut { Nen = HeaderBackground, Chu = Outline, Vien = Border, NenHover = HeaderBackground };

            switch (kind)
            {
                case ButtonKind.Primary:
                    return new MauNut { Nen = Primary, Chu = Surface, Vien = Primary, NenHover = PrimaryHover };
                case ButtonKind.Danger:
                    return new MauNut { Nen = DangerBackground, Chu = OnDanger, Vien = DangerBackground, NenHover = Hex("#FECACA") };
                case ButtonKind.Warning:
                    return new MauNut { Nen = WarningBackground, Chu = OnWarning, Vien = WarningBackground, NenHover = Hex("#FDE68A") };
                case ButtonKind.Tonal:
                    return new MauNut { Nen = MenuActiveBackground, Chu = MenuActiveText, Vien = MenuActiveBackground, NenHover = Hex("#CCF5EA") };
                default:
                    return new MauNut { Nen = Surface, Chu = TextMain, Vien = Border, NenHover = HeaderBackground };
            }
        }

        // ===== Ô nhập =====

        // Áp style cho ô nhập: viền mảnh, nền trắng (chỉ đọc thì nền HeaderBackground), phông nội dung.
        public static void StyleTextBox(TextBox textBox)
        {
            if (textBox == null) return;

            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = textBox.ReadOnly ? HeaderBackground : Surface;
            textBox.ForeColor = TextMain;
            textBox.Font = BodyFont;
        }

        // Áp style cho ô chọn: phẳng, nền trắng, chữ màu chính.
        public static void StyleComboBox(ComboBox comboBox)
        {
            if (comboBox == null) return;

            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Surface;
            comboBox.ForeColor = TextMain;
        }

        // Áp style cho ô chọn ngày: phông nội dung, lịch thả xuống cùng màu với ô nhập.
        // Phần ô hiển thị ngày do Windows tự vẽ nên không đổi được màu nền.
        public static void StyleDateTimePicker(DateTimePicker picker)
        {
            if (picker == null) return;

            picker.Font = BodyFont;
            picker.CalendarMonthBackground = Surface;
            picker.CalendarForeColor = TextMain;
            picker.CalendarTitleBackColor = Primary;
            picker.CalendarTitleForeColor = Surface;
        }

        // Áp style cho ô nhập số: giống ô nhập chữ.
        public static void StyleNumericUpDown(NumericUpDown numeric)
        {
            if (numeric == null) return;

            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = numeric.ReadOnly ? HeaderBackground : Surface;
            numeric.ForeColor = TextMain;
            numeric.Font = BodyFont;
        }

        // Áp style cho thẻ tab thường: tiêu đề tab dùng phông nút, trang con nền như nền trang.
        // Trang con đặt lại phông nội dung để điều khiển bên trong không kế thừa phông đậm của tiêu đề tab.
        public static void StyleTabControl(TabControl tabControl)
        {
            if (tabControl == null) return;

            tabControl.Font = ButtonFont;
            foreach (TabPage page in tabControl.TabPages)
            {
                page.BackColor = PageBackground;
                page.Font = BodyFont;
            }
        }

        // ===== Bảng =====

        // Áp style cho bảng: tiêu đề nền HeaderBackground chữ TextMuted, dòng chọn MenuActiveBackground chữ MenuActiveText,
        // chỉ kẻ ngang màu Border, dòng xen kẽ RowAlternate.
        // Lưu ý: hàm này đổi cả hành vi (không thêm dòng, chọn một dòng, cột giãn hết bề ngang);
        // form nào cần khác thì đặt lại trong ApplyTheme().
        public static void StyleGrid(DataGridView grid)
        {
            if (grid == null) return;

            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = NoteBoldFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBackground;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 38;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextMain;
            grid.DefaultCellStyle.SelectionBackColor = MenuActiveBackground;
            grid.DefaultCellStyle.SelectionForeColor = MenuActiveText;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = RowAlternate;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ===== Menu bên =====

        // Áp màu cho nút menu trên thanh bên tối: thường chữ SidebarText nền trong suốt; đang chọn nền MenuActiveBackground chữ MenuActiveText.
        // VMenuButton tự vẽ ô bo góc; hàm này dùng cho Button thường đặt trên thanh bên.
        public static void StyleMenuButton(Button button, bool active)
        {
            if (button == null) return;

            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = active ? MenuActiveBackground : SidebarHover;
            button.FlatAppearance.MouseDownBackColor = active ? MenuActiveBackground : SidebarHover;
            button.Font = ButtonFont;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Cursor = Cursors.Hand;
            button.BackColor = active ? MenuActiveBackground : Color.Transparent;
            button.ForeColor = active ? MenuActiveText : SidebarText;
        }

        // ===== Nhãn theo vai trò =====

        // Tiêu đề trang trong form con (ví dụ "Khách trả hàng").
        public static void StylePageTitle(Label label)
        {
            if (label == null) return;
            label.Font = PageTitleFont;
            label.ForeColor = TextMain;
        }

        // Tiêu đề một mục trong form (ví dụ "Hóa đơn gốc", "Thanh toán").
        public static void StyleSectionTitle(Control control)
        {
            if (control == null) return;
            control.Font = SectionTitleFont;
            control.ForeColor = TextMain;
        }

        // Nhãn phía trên ô nhập: cỡ 8.5, màu TextMuted.
        public static void StyleCaption(Label label)
        {
            if (label == null) return;
            label.Font = CaptionFont;
            label.ForeColor = TextMuted;
        }

        // Áp style cho thẻ KPI dạng Panel thường: nền trắng, viền 1px màu Border vẽ trong Paint, số liệu chữ lớn.
        public static void StyleKpiCard(Panel card, Label lblTitle, Label lblValue)
        {
            if (card != null)
            {
                card.BackColor = Surface;
                card.BorderStyle = BorderStyle.None;
                card.Padding = new Padding(16);
                card.Paint -= VeVienTheKpi;
                card.Paint += VeVienTheKpi;
                card.Resize -= VeLaiTheKpi;
                card.Resize += VeLaiTheKpi;
                card.Invalidate();
            }

            if (lblTitle != null)
            {
                lblTitle.Font = NoteFont;
                lblTitle.ForeColor = TextMuted;
            }

            if (lblValue != null)
            {
                lblValue.Font = KpiFont;
                lblValue.ForeColor = TextMain;
            }
        }

        private static void VeVienTheKpi(object sender, PaintEventArgs e)
        {
            var card = sender as Control;
            if (card == null) return;
            ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Border, ButtonBorderStyle.Solid);
        }

        private static void VeLaiTheKpi(object sender, EventArgs e)
        {
            var card = sender as Control;
            if (card != null) card.Invalidate();
        }

        // ===== Trạng thái =====

        // Phân loại chuỗi trạng thái theo các nhóm trong AppConstants; chưa khai báo thì TrungTinh (xám).
        public static MucTrangThai LayMucTrangThai(string status)
        {
            if (string.IsNullOrEmpty(status)) return MucTrangThai.TrungTinh;
            if (Array.IndexOf(AppConstants.TrangThaiTot, status) >= 0) return MucTrangThai.Tot;
            if (Array.IndexOf(AppConstants.TrangThaiCanChuY, status) >= 0) return MucTrangThai.ChuY;
            if (Array.IndexOf(AppConstants.TrangThaiXau, status) >= 0) return MucTrangThai.Loi;
            if (Array.IndexOf(AppConstants.TrangThaiThongTin, status) >= 0) return MucTrangThai.ThongTin;
            return MucTrangThai.TrungTinh;
        }

        // Cặp màu (nền, chữ) của badge theo chuỗi trạng thái.
        public static (Color Nen, Color Chu) LayMauBadge(string status)
        {
            return LayMauBadge(LayMucTrangThai(status));
        }

        // Cặp màu (nền, chữ) của badge theo mức trạng thái.
        public static (Color Nen, Color Chu) LayMauBadge(MucTrangThai muc)
        {
            switch (muc)
            {
                case MucTrangThai.Tot: return (SuccessBackground, OnSuccess);
                case MucTrangThai.ChuY: return (WarningBackground, OnWarning);
                case MucTrangThai.Loi: return (DangerBackground, OnDanger);
                case MucTrangThai.ThongTin: return (InfoBackground, OnInfo);
                default: return (HeaderBackground, TextMuted);
            }
        }

        // Tô nhãn trạng thái dạng badge (Label thường). VBadge là phiên bản tự vẽ bo tròn.
        public static void StyleStatus(Label label, string status)
        {
            if (label == null) return;
            StyleBadgeLabel(label, LayMucTrangThai(status));
            label.Text = status;
        }

        // Tô nhãn theo mức trạng thái (dùng cho chú thích thẻ KPI, nhãn đếm).
        public static void StyleBadgeLabel(Label label, MucTrangThai muc)
        {
            if (label == null) return;

            var mau = LayMauBadge(muc);
            label.AutoSize = true;
            label.Padding = new Padding(8, 3, 8, 3);
            label.Font = StatusFont;
            label.BackColor = mau.Nen;
            label.ForeColor = mau.Chu;
        }

        // Tô ô trạng thái trong bảng (gọi trong CellFormatting): đặt chữ màu badge, phông StatusFont và giữ nền ô.
        // CellFormatting không vẽ được hình, nên phần nền viên thuốc do VeBadgeTrongO vẽ trong CellPainting
        // (VGrid tự gắn cả hai khi đặt CotTrangThai).
        public static void StyleStatusCell(DataGridViewCellFormattingEventArgs e)
        {
            if (e == null || e.CellStyle == null) return;

            string status = e.Value == null || e.Value == DBNull.Value ? null : Convert.ToString(e.Value);
            if (string.IsNullOrEmpty(status)) return;

            var mau = LayMauBadge(status);
            e.CellStyle.ForeColor = mau.Chu;
            e.CellStyle.SelectionForeColor = mau.Chu;
            e.CellStyle.Font = StatusFont;
        }

        // Vẽ badge viên thuốc trong ô (gọi trong CellPainting của cột trạng thái); màu theo chữ trong ô.
        public static void VeBadgeTrongO(DataGridViewCellPaintingEventArgs e)
        {
            if (e == null) return;
            string status = e.FormattedValue == null ? null : Convert.ToString(e.FormattedValue);
            VeBadgeTrongO(e, LayMucTrangThai(status));
        }

        // Vẽ badge viên thuốc trong ô với mức màu cho trước (khi chữ trong ô không phải tên trạng thái,
        // ví dụ "Còn 20 ngày").
        public static void VeBadgeTrongO(DataGridViewCellPaintingEventArgs e, MucTrangThai muc)
        {
            if (e == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string status = e.FormattedValue == null ? null : Convert.ToString(e.FormattedValue);
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            if (!string.IsNullOrEmpty(status))
            {
                var mau = LayMauBadge(muc);
                VeVienThuoc(e.Graphics, e.CellBounds, status, StatusFont, mau.Nen, mau.Chu, ContentAlignment.MiddleLeft, 8);
            }
            e.Handled = true;
        }

        // Vẽ một viên thuốc (bo tròn hai đầu) chứa chữ, đặt trong khung theo canh lề.
        public static void VeVienThuoc(Graphics g, Rectangle khung, string text, Font font, Color nen, Color chu,
            ContentAlignment canhLe, int leNgang)
        {
            Size chuSize = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
            int w = Math.Min(chuSize.Width + 18, Math.Max(0, khung.Width - 2 * leNgang));
            int h = Math.Min(chuSize.Height + 6, khung.Height - 4);
            int x = canhLe == ContentAlignment.MiddleRight ? khung.Right - leNgang - w
                  : canhLe == ContentAlignment.MiddleCenter ? khung.X + (khung.Width - w) / 2
                  : khung.X + leNgang;
            int y = khung.Y + (khung.Height - h) / 2;
            var vien = new Rectangle(x, y, w, h);

            var cu = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = TaoDuongBoGoc(vien, h / 2))
            using (var brush = new SolidBrush(nen))
            {
                g.FillPath(brush, path);
            }
            g.SmoothingMode = cu;
            TextRenderer.DrawText(g, text, font, vien, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        // Đường bao hình chữ nhật bo góc bán kính r (r = 0 thì vuông góc).
        public static GraphicsPath TaoDuongBoGoc(Rectangle r, int banKinh)
        {
            var path = new GraphicsPath();
            int d = Math.Min(banKinh * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Đường bao chỉ bo hai góc trên (cột biểu đồ).
        public static GraphicsPath TaoDuongBoGocTren(Rectangle r, int banKinh)
        {
            var path = new GraphicsPath();
            int d = Math.Min(banKinh * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }

        // ===== Icon =====

        // Font icon: Segoe Fluent Icons (Windows 11), dự phòng Segoe MDL2 Assets (Windows 10).
        public static readonly string IconFontName = ChonFontIcon();

        // Trả null khi máy không có cả hai font: khi đó VIconGlyph trả chuỗi rỗng và control bỏ icon.
        private static string ChonFontIcon()
        {
            bool coFluent = false, coMdl2 = false;
            using (var bo = new System.Drawing.Text.InstalledFontCollection())
            {
                foreach (FontFamily f in bo.Families)
                {
                    if (f.Name == "Segoe Fluent Icons") coFluent = true;
                    else if (f.Name == "Segoe MDL2 Assets") coMdl2 = true;
                }
            }
            if (coFluent) return "Segoe Fluent Icons";
            if (coMdl2) return "Segoe MDL2 Assets";
            return null;
        }

        // Font icon cỡ điểm cho trước (cache theo cỡ).
        private static readonly System.Collections.Generic.Dictionary<float, Font> _iconFonts =
            new System.Collections.Generic.Dictionary<float, Font>();

        public static Font IconFont(float size)
        {
            Font f;
            if (!_iconFonts.TryGetValue(size, out f))
            {
                f = new Font(IconFontName, size, FontStyle.Regular);
                _iconFonts[size] = f;
            }
            return f;
        }
    }
}
