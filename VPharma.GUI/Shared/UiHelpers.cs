// Lớp tiện ích UiHelpers
// Chức năng:
// - Cho dùng lại font của ThemeManager (DefaultFont, TitleFont).
// - Hiện thông báo kết quả, cảnh báo, lỗi và hộp xác nhận xóa.
// - Lấy đối tượng đang chọn trên bảng và mã đang chọn trên ô chọn.

using System;
using System.Drawing;
using System.Windows.Forms;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Lớp tiện ích tĩnh của tầng giao diện, mọi thông báo cho người dùng đi qua lớp này.
    public static class UiHelpers
    {
        private const string AppTitle = "V-Pharma";

        // Gợi ý mờ trong ô nhập khi ô còn trống (EM_SETCUEBANNER; .NET Framework chưa có PlaceholderText).
        // Tham số wParam = 1: vẫn hiện gợi ý khi ô đang được chọn.
        private const int EM_SETCUEBANNER = 0x1501;

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void DatGoiY(TextBox textBox, string goiY)
        {
            if (textBox == null) return;
            if (textBox.IsHandleCreated)
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, goiY);
                return;
            }
            // Handle chưa tạo (gọi trong constructor): đặt khi tạo xong.
            EventHandler khiTao = null;
            khiTao = (s, e) =>
            {
                textBox.HandleCreated -= khiTao;
                SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, goiY);
            };
            textBox.HandleCreated += khiTao;
        }

        // Font lấy từ ThemeManager để cả ứng dụng chỉ có một nơi quy định font.
        public static readonly Font DefaultFont = ThemeManager.BodyFont;
        public static readonly Font TitleFont = ThemeManager.PageTitleFont;

        // Hiện thông báo theo kết quả trả về từ tầng nghiệp vụ.
        public static void ShowResult(ServiceResult result)
        {
            if (result == null) return;

            if (result.Success)
            {
                ShowInfo(result.Message);
            }
            else
            {
                ShowWarning(result.Message);
            }
        }

        // Hiện thông báo thông tin.
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Hiện thông báo cảnh báo.
        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Hiện thông báo lỗi.
        public static void ShowError(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Nhắc người dùng chọn đối tượng trước khi thao tác.
        public static void WarnSelect(string tenDoiTuong)
        {
            ShowWarning("Vui lòng chọn " + tenDoiTuong + ".");
        }

        // Hỏi người dùng xác nhận trước khi xóa đối tượng đang chọn.
        public static bool ConfirmDelete(string tenDoiTuong)
        {
            var answer = MessageBox.Show(
                "Bạn có chắc muốn xóa " + tenDoiTuong + " đang chọn?",
                AppTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            return answer == DialogResult.Yes;
        }

        // Lấy đối tượng truyền dữ liệu gắn với dòng đang chọn trên bảng.
        public static T SelectedItem<T>(DataGridView grid) where T : class
        {
            if (grid == null || grid.CurrentRow == null) return null;
            return grid.CurrentRow.DataBoundItem as T;
        }

        // Có dòng dữ liệu hợp lệ tại rowIndex và dòng hiện tại còn gắn với dữ liệu không.
        // Dùng ở đầu CellClick/CellEndEdit/CellContentClick: bỏ qua tiêu đề cột, dòng ngoài phạm vi,
        // lưới rỗng hoặc vừa nạp lại (CurrentRow/DataBoundItem null).
        public static bool CoDongHopLe(DataGridView grid, int rowIndex)
        {
            if (grid == null || rowIndex < 0 || rowIndex >= grid.Rows.Count) return false;
            return CoDongHopLe(grid);
        }

        // Như trên, cho SelectionChanged (không có rowIndex).
        public static bool CoDongHopLe(DataGridView grid)
        {
            return grid != null && grid.CurrentRow != null && grid.CurrentRow.DataBoundItem != null;
        }

        // Lấy mã đang chọn trên ô chọn; trả về 0 khi chưa chọn hoặc giá trị không phải số.
        public static int SelectedId(ComboBox combo)
        {
            if (combo == null || combo.SelectedValue == null) return 0;

            int id;
            return int.TryParse(Convert.ToString(combo.SelectedValue), out id) ? id : 0;
        }
    }
}
