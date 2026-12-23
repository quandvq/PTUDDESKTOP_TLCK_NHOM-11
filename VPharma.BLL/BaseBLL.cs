// Lớp nền BaseBLL
// Chức năng:
// - Cung cấp helper Try bắt lỗi cho các hàm nghiệp vụ trả ServiceResult.
// - Cung cấp helper Try bắt lỗi cho các hàm nghiệp vụ trả ServiceResult<T>.

using System;
using VPharma.DTO;

namespace VPharma.BLL
{
    // Lớp nền của mọi lớp nghiệp vụ, chuyển exception thành kết quả thất bại cho tầng giao diện.
    public abstract class BaseBLL
    {
        // Chạy một thao tác nghiệp vụ trả ServiceResult, lỗi phát sinh được chuyển thành kết quả thất bại.
        protected ServiceResult Try(Func<ServiceResult> action)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail("Lỗi xử lý dữ liệu: " + ex.Message);
            }
        }

        // Chạy một thao tác nghiệp vụ trả ServiceResult<T>, lỗi phát sinh được chuyển thành kết quả thất bại.
        protected ServiceResult<T> Try<T>(Func<ServiceResult<T>> action)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                return ServiceResult<T>.Fail("Lỗi xử lý dữ liệu: " + ex.Message);
            }
        }
    }
}
