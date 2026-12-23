# VPharma

Phần mềm quản lý nhà thuốc VPharma, viết bằng C# WinForms (.NET Framework 4.8) theo mô hình 3 lớp, dùng SQL Server.

## Cấu trúc solution

| Project | Vai trò |
|---|---|
| `VPharma.GUI` | Giao diện WinForms (các Form theo từng module) |
| `VPharma.BLL` | Xử lý nghiệp vụ, kiểm tra dữ liệu |
| `VPharma.DAL` | Truy cập dữ liệu qua `DataProvider`, chứa script SQL trong `SQL\` |
| `VPharma.DTO` | Các lớp dữ liệu truyền giữa các tầng |

Luồng gọi: GUI → BLL → DAL → SQL Server. DTO được dùng chung cho cả ba tầng.

Mỗi tầng chia thư mục theo module: `BanHang`, `BaoCao`, `HeThong`, `KhachHang`, `Kho`, `KhuyenMai`, `NhanVien`, `SanPham`.

## Yêu cầu

- Visual Studio 2022 hoặc Visual Studio Insiders (workload .NET desktop development)
- .NET Framework 4.8
- SQL Server (Express trở lên) và SQL Server Management Studio

## Cài đặt và chạy

1. Giải nén file zip (hoặc clone repo) về máy.
2. Tạo cơ sở dữ liệu `VPharmaDB`: mở SSMS và chạy lần lượt các script trong `VPharma.DAL\SQL\`:
   1. `01_Schema.sql`: tạo CSDL và các bảng
   2. `02_SeedData.sql`: nạp dữ liệu mẫu
   3. `03_TruyVanBaoCao.sql`: các truy vấn báo cáo

   Tài khoản nhận tiền chuyển khoản trong dữ liệu mẫu là tài khoản giả. Muốn đổi thì sửa 4 giá trị trong `04_CapNhat_ChuyenKhoan.sql` rồi chạy file đó.

   Muốn làm lại từ đầu thì chạy `00_ResetDatabase.sql` trước (**sẽ xóa toàn bộ dữ liệu**).
3. Mở `VPharma.GUI\App.config`, sửa `Data Source` trong chuỗi kết nối `VPharmaConn` theo SQL Server trên máy mình (ví dụ `(localdb)\MSSQLLocalDB`, `.\SQLEXPRESS` hoặc `localhost`).
4. Mở `VPharma.sln` trong Visual Studio, đặt `VPharma.GUI` làm Startup Project, rồi bấm F5. Các thư viện NuGet (ReportViewer, QRCoder) tự khôi phục khi build nếu chưa có thư mục `packages`.
