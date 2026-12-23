// Lớp dùng chung ServiceResult
// Chức năng:
// - Chuẩn hóa trạng thái thành công/thất bại và thông báo trả từ tầng nghiệp vụ về tầng giao diện.
// - Cho phép trả kèm dữ liệu qua ServiceResult<T>.

namespace VPharma.DTO
{
    // Lớp kết quả chuẩn hóa trạng thái và thông báo trả từ tầng nghiệp vụ về giao diện.
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        // Tạo kết quả thành công.
        public static ServiceResult Ok(string message)
        {
            return new ServiceResult { Success = true, Message = message };
        }

        // Tạo kết quả thất bại.
        public static ServiceResult Fail(string message)
        {
            return new ServiceResult { Success = false, Message = message };
        }
    }

    // Lớp kết quả có kèm dữ liệu trả về giao diện.
    public class ServiceResult<T> : ServiceResult
    {
        public T Data { get; set; }

        // Tạo kết quả thành công kèm dữ liệu.
        public static ServiceResult<T> Ok(T data, string message)
        {
            return new ServiceResult<T> { Success = true, Data = data, Message = message };
        }

        // Tạo kết quả thất bại.
        public new static ServiceResult<T> Fail(string message)
        {
            return new ServiceResult<T> { Success = false, Message = message };
        }
    }
}
