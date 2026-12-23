// Lớp tiện ích ValidationHelper
// Chức năng:
// - Gom các hàm kiểm tra dữ liệu dùng lại ở nhiều lớp nghiệp vụ.
// - Kiểm tra chuỗi rỗng và định dạng email.

using System.Text.RegularExpressions;

namespace VPharma.BLL
{
    // Lớp tiện ích tầng nghiệp vụ chứa các hàm kiểm tra dữ liệu dùng chung.
    public static class ValidationHelper
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // Kiểm tra chuỗi bị null, rỗng hoặc chỉ chứa khoảng trắng.
        public static bool IsBlank(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        // Kiểm tra chuỗi có đúng định dạng email hay không; chuỗi trống được xem là không hợp lệ.
        public static bool IsValidEmail(string email)
        {
            if (IsBlank(email)) return false;
            return EmailRegex.IsMatch(email.Trim());
        }
    }
}
