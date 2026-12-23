// Lớp dùng chung AppConstants
// Chức năng:
// - Tập trung các hằng số dùng chung cho tầng giao diện, tầng nghiệp vụ và tầng dữ liệu.
// - Giá trị đơn khai báo bằng const string, danh mục cho ô chọn khai báo bằng static readonly string[].

namespace VPharma.DTO
{
    // Lớp chứa hằng số dùng chung cho cả ba tầng; hằng số được bổ sung khi module cần đến.
    public static class AppConstants
    {
        // Trạng thái nghiệp vụ; dùng chung để lưu CSDL, hiện lên giao diện và tô màu qua ThemeManager.StyleStatus.
        public const string TinhTrangNguyenVen = "Nguyên vẹn";
        public const string TinhTrangHuHong = "Hư hỏng";
        public const string TrangThaiDaThanhToan = "Đã thanh toán";
        public const string TrangThaiDaHuy = "Đã hủy";
        public const string TrangThaiHoatDong = "Hoạt động";
        public const string TrangThaiNgungHoatDong = "Ngừng hoạt động";
        public const string TrangThaiKhoa = "Khóa";
        public const string TrangThaiNghiViec = "Nghỉ việc";
        public const string TrangThaiDangKinhDoanh = "Đang kinh doanh";
        public const string TrangThaiNgungKinhDoanh = "Ngừng kinh doanh";
        public const string TrangThaiChoDuyet = "Chờ duyệt";
        public const string TrangThaiDaDuyet = "Đã duyệt";
        public const string TrangThaiTuChoi = "Từ chối";
        public const string TrangThaiSapHetHan = "Sắp hết hạn";
        public const string TrangThaiHetHan = "Hết hạn";
        public const string TrangThaiDuoiMucToiThieu = "Dưới mức tối thiểu";

        // Trạng thái chương trình khuyến mãi (KhuyenMaiDAL tính từ DangBat, TuNgay, DenNgay).
        public const string TrangThaiKMDangChay = "Đang chạy";
        public const string TrangThaiKMSapDienRa = "Sắp diễn ra";
        public const string TrangThaiKMDaKetThuc = "Đã kết thúc";
        public const string TrangThaiKMDaTat = "Đã tắt";

        // Trạng thái nhà cung cấp (khớp NhaCungCapBLL)
        public const string TrangThaiDangHopTac = "Đang hợp tác";
        public const string TrangThaiNgungHopTac = "Ngừng hợp tác";

        // Trạng thái hóa đơn đang chờ chủ nhà thuốc duyệt yêu cầu hủy.
        public const string TrangThaiChoDuyetHuy = "Chờ duyệt hủy";

        // Các nhóm dưới đây không được trùng phần tử: ThemeManager.LayMucTrangThai trả về nhóm đầu tiên chứa trạng thái.
        // Trạng thái không thuộc nhóm nào hiện màu trung tính (xám).

        // Nhóm Tốt: badge xanh.
        public static readonly string[] TrangThaiTot =
        {
            TrangThaiDaThanhToan, TrangThaiHoatDong, TrangThaiDangKinhDoanh, TrangThaiDaDuyet, TrangThaiKMDangChay, TrangThaiDangHopTac
        };

        // Nhóm Chú ý: badge vàng (sắp hết, cần xử lý).
        public static readonly string[] TrangThaiCanChuY =
        {
            TrangThaiSapHetHan, TrangThaiDuoiMucToiThieu, TrangThaiChoDuyetHuy
        };

        // Nhóm Lỗi: badge đỏ (đã hủy, ngừng, hết hạn, bị khóa).
        public static readonly string[] TrangThaiXau =
        {
            TrangThaiDaHuy, TrangThaiNgungHoatDong, TrangThaiNgungKinhDoanh, TrangThaiTuChoi, TrangThaiHetHan,
            TrangThaiKhoa, TrangThaiKMDaTat, TrangThaiNgungHopTac
        };

        // Nhóm Thông tin: badge tím (sắp diễn ra, đang chờ).
        public static readonly string[] TrangThaiThongTin =
        {
            TrangThaiKMSapDienRa, TrangThaiChoDuyet
        };

        // Nhóm Trung tính: badge xám (đã xong, không còn hiệu lực nhưng không phải lỗi).
        public static readonly string[] TrangThaiTrungTinh =
        {
            TrangThaiNghiViec, TrangThaiKMDaKetThuc
        };
    }
}
