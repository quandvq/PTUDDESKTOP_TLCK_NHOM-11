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

- Visual Studio 2022 hoặc Visual Studio Insiders (workload .NET desktop development, có thành phần Git for Windows)
- .NET Framework 4.8
- SQL Server (Express trở lên) và SQL Server Management Studio

## Cài đặt và chạy

1. Clone repo về máy (xem [Dùng Git trong Visual Studio Insiders](#dùng-git-trong-visual-studio-insiders)).
2. Tạo cơ sở dữ liệu `VPharmaDB`: mở SSMS và chạy lần lượt các script trong `VPharma.DAL\SQL\`:
   1. `01_Schema.sql`: tạo CSDL và các bảng
   2. `02_SeedData.sql`: nạp dữ liệu mẫu
   3. `03_TruyVanBaoCao.sql`: các truy vấn báo cáo

   Muốn làm lại từ đầu thì chạy `00_ResetDatabase.sql` trước (**sẽ xóa toàn bộ dữ liệu**).
3. Chép `VPharma.GUI\App.config.example` thành `VPharma.GUI\App.config`, rồi sửa `Data Source` trong chuỗi kết nối `VPharmaConn` theo SQL Server trên máy mình (ví dụ `.\SQLEXPRESS` hoặc `localhost`).
4. Mở `VPharma.sln` trong Visual Studio, đặt `VPharma.GUI` làm Startup Project, rồi bấm F5.
