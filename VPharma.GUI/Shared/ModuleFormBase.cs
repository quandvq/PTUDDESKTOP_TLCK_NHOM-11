// Lớp nền ModuleFormBase
// Chức năng:
// - Là lớp nền của mọi biểu mẫu nghiệp vụ, giữ người dùng đang đăng nhập.
// - Khi biểu mẫu mở (bỏ qua ở chế độ thiết kế): áp theme chung, gọi ApplyTheme rồi OnRuntimeLoad, mỗi hàm một lần.
// - Bắt lỗi và hiện thông báo qua SafeRun, SafeLoad và các hàm WireXxx.

using System;
using System.ComponentModel;
using System.Windows.Forms;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Lớp nền tầng giao diện cho các biểu mẫu nghiệp vụ, gom phần bắt lỗi và gắn sự kiện dùng chung.
    public class ModuleFormBase : Form
    {
        private bool _runtimeLoaded;

        // Người dùng đang đăng nhập.
        protected NhanVienDTO CurrentUser { get; private set; }

        // Khởi tạo biểu mẫu với font của theme để trình thiết kế và lúc chạy cùng cỡ chữ, tránh form bị co giãn khi áp theme.
        public ModuleFormBase()
        {
            Font = ThemeManager.BodyFont;
        }

        // Gán người dùng đang đăng nhập cho biểu mẫu trước khi hiển thị.
        public void SetRuntimeContext(NhanVienDTO user)
        {
            CurrentUser = user;
        }

        // Khi biểu mẫu được nạp lúc chạy chương trình: áp theme chung, rồi ApplyTheme, rồi OnRuntimeLoad (mỗi việc một lần).
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_runtimeLoaded || IsInDesignMode()) return;

            _runtimeLoaded = true;
            ThemeManager.ApplyForm(this);
            SafeRun(ApplyTheme);
            SafeRun(OnRuntimeLoad);
        }

        // Chỉnh style riêng của biểu mẫu sau khi theme chung đã áp (ApplyForm đưa mọi nút về kiểu Secondary).
        // Lớp con ghi đè để tô nút chính, nút nguy hiểm, ví dụ: ThemeManager.StyleButton(btnLuu, ThemeManager.ButtonKind.Primary).
        protected virtual void ApplyTheme()
        {
        }

        // Nạp dữ liệu ban đầu của biểu mẫu; lớp con ghi đè để nạp dữ liệu riêng.
        protected virtual void OnRuntimeLoad()
        {
        }

        // Kiểm tra biểu mẫu đang mở trong trình thiết kế của Visual Studio.
        protected bool IsInDesignMode()
        {
            return DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        // Chạy một thao tác trên biểu mẫu, lỗi phát sinh được hiện thành thông báo thay vì làm dừng chương trình.
        protected void SafeRun(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Đã xảy ra lỗi: " + ex.Message);
            }
        }

        // Nạp dữ liệu qua hàm truyền vào; khi lỗi thì hiện thông báo và trả về giá trị dự phòng.
        protected T SafeLoad<T>(Func<T> loader, T fallback)
        {
            try
            {
                return loader();
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Không tải được dữ liệu: " + ex.Message);
                return fallback;
            }
        }

        // Kiểm tra đã có người dùng đăng nhập; nếu chưa thì cảnh báo và trả về false.
        protected bool HasCurrentUser()
        {
            if (CurrentUser != null) return true;

            UiHelpers.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
            return false;
        }

        // Hiện thông báo thông tin cho người dùng.
        protected void Info(string message)
        {
            UiHelpers.ShowInfo(message);
        }

        // Gắn sự kiện Click cho điều khiển, hàm xử lý được bọc SafeRun.
        protected void WireClick(Control control, EventHandler handler)
        {
            if (control == null || handler == null) return;
            control.Click += (sender, e) => SafeRun(() => handler(sender, e));
        }

        // Gắn sự kiện SelectedIndexChanged cho ô chọn, hàm xử lý được bọc SafeRun.
        protected void WireSelectedIndexChanged(ComboBox combo, EventHandler handler)
        {
            if (combo == null || handler == null) return;
            combo.SelectedIndexChanged += (sender, e) => SafeRun(() => handler(sender, e));
        }

        // Gắn sự kiện SelectionChanged cho bảng, hàm xử lý được bọc SafeRun.
        protected void WireSelectionChanged(DataGridView grid, EventHandler handler)
        {
            if (grid == null || handler == null) return;
            grid.SelectionChanged += (sender, e) => SafeRun(() => handler(sender, e));
        }

        // Gắn sự kiện CellClick cho bảng, hàm xử lý được bọc SafeRun.
        protected void WireCellClick(DataGridView grid, DataGridViewCellEventHandler handler)
        {
            if (grid == null || handler == null) return;
            grid.CellClick += (sender, e) => SafeRun(() => handler(sender, e));
        }
    }
}
