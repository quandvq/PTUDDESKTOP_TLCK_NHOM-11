-- Schema.sql: tạo CSDL V-Pharma. Script KHÔNG xóa dữ liệu, chạy lại nhiều lần vẫn an toàn.
IF DB_ID(N'VPharmaDB') IS NULL CREATE DATABASE VPharmaDB;
GO
USE VPharmaDB;
GO

-- VaiTro: Vai trò người dùng: Chủ nhà thuốc, Nhân viên bán hàng.
IF OBJECT_ID(N'dbo.VaiTro', N'U') IS NULL
BEGIN
CREATE TABLE dbo.VaiTro (
    MaVaiTro INT IDENTITY(1,1) NOT NULL,
    TenVaiTro NVARCHAR(50) NOT NULL,
    MoTa NVARCHAR(200) NULL,
    CONSTRAINT PK_VaiTro PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE (TenVaiTro)
);
END
GO

-- ChucNang: Danh mục chức năng (form, thao tác) dùng để phân quyền.
IF OBJECT_ID(N'dbo.ChucNang', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ChucNang (
    MaChucNang INT IDENTITY(1,1) NOT NULL,
    MaCode VARCHAR(50) NOT NULL,
    TenChucNang NVARCHAR(100) NOT NULL,
    NhomChucNang NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_ChucNang PRIMARY KEY (MaChucNang),
    CONSTRAINT UQ_ChucNang_MaCode UNIQUE (MaCode)
);
END
GO

-- PhanQuyen: Bảng nối vai trò – chức năng, Chủ nhà thuốc bật/tắt quyền.
IF OBJECT_ID(N'dbo.PhanQuyen', N'U') IS NULL
BEGIN
CREATE TABLE dbo.PhanQuyen (
    MaVaiTro INT NOT NULL,
    MaChucNang INT NOT NULL,
    DuocPhep BIT NOT NULL CONSTRAINT DF_PhanQuyen_DuocPhep DEFAULT 1,
    CONSTRAINT PK_PhanQuyen PRIMARY KEY (MaVaiTro, MaChucNang),
    CONSTRAINT FK_PhanQuyen_VaiTro_MaVaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro(MaVaiTro),
    CONSTRAINT FK_PhanQuyen_ChucNang_MaChucNang FOREIGN KEY (MaChucNang) REFERENCES dbo.ChucNang(MaChucNang)
);
END
GO

-- NhanVien: Hồ sơ nhân viên kèm tài khoản đăng nhập.
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
CREATE TABLE dbo.NhanVien (
    MaNhanVien INT IDENTITY(1,1) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(5) NULL CONSTRAINT CK_NhanVien_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(200) NULL,
    NgayVaoLam DATE NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL,
    MatKhauHash VARBINARY(32) NOT NULL,
    MatKhauSalt VARBINARY(16) NOT NULL,
    MaVaiTro INT NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT CK_NhanVien_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Khóa', N'Nghỉ việc')),
    SoLanSaiMatKhau TINYINT NOT NULL CONSTRAINT DF_NhanVien_SoLanSaiMatKhau DEFAULT 0,
    LanDangNhapCuoi DATETIME NULL,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNhanVien),
    CONSTRAINT UQ_NhanVien_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT UQ_NhanVien_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_NhanVien_VaiTro_MaVaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro(MaVaiTro)
);
END
GO

-- NhomSanPham: Nhóm sản phẩm dạng cây cha – con.
IF OBJECT_ID(N'dbo.NhomSanPham', N'U') IS NULL
BEGIN
CREATE TABLE dbo.NhomSanPham (
    MaNhom INT IDENTITY(1,1) NOT NULL,
    TenNhom NVARCHAR(100) NOT NULL,
    MaNhomCha INT NULL,
    CONSTRAINT PK_NhomSanPham PRIMARY KEY (MaNhom),
    CONSTRAINT UQ_NhomSanPham_MaNhomCha_TenNhom UNIQUE (MaNhomCha, TenNhom),
    CONSTRAINT FK_NhomSanPham_NhomSanPham_MaNhomCha FOREIGN KEY (MaNhomCha) REFERENCES dbo.NhomSanPham(MaNhom)
);
END
GO

-- NhaSanXuat: Danh mục nhà sản xuất.
IF OBJECT_ID(N'dbo.NhaSanXuat', N'U') IS NULL
BEGIN
CREATE TABLE dbo.NhaSanXuat (
    MaNSX INT IDENTITY(1,1) NOT NULL,
    TenNSX NVARCHAR(150) NOT NULL,
    QuocGia NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_NhaSanXuat PRIMARY KEY (MaNSX),
    CONSTRAINT UQ_NhaSanXuat_TenNSX UNIQUE (TenNSX)
);
END
GO

-- DonViTinh: Danh mục đơn vị tính: Hộp, Vỉ, Viên, Chai, Tuýp...
IF OBJECT_ID(N'dbo.DonViTinh', N'U') IS NULL
BEGIN
CREATE TABLE dbo.DonViTinh (
    MaDVT INT IDENTITY(1,1) NOT NULL,
    TenDVT NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_DonViTinh PRIMARY KEY (MaDVT),
    CONSTRAINT UQ_DonViTinh_TenDVT UNIQUE (TenDVT)
);
END
GO

-- SanPham: Sản phẩm (thuốc, thực phẩm chức năng, vật tư) nhà thuốc kinh doanh.
IF OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
BEGIN
CREATE TABLE dbo.SanPham (
    MaSanPham INT IDENTITY(1,1) NOT NULL,
    MaVach VARCHAR(30) NOT NULL,
    TenSanPham NVARCHAR(200) NOT NULL,
    HoatChat NVARCHAR(200) NULL,
    HamLuong NVARCHAR(50) NULL,
    MaNhom INT NOT NULL,
    MaNSX INT NOT NULL,
    MaDVT INT NOT NULL,
    GiaBan DECIMAL(18,0) NOT NULL CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan > 0),
    MucTonToiThieu INT NOT NULL CONSTRAINT CK_SanPham_MucTonToiThieu CHECK (MucTonToiThieu >= 0),
    LaThuocKeDon BIT NOT NULL CONSTRAINT DF_SanPham_LaThuocKeDon DEFAULT 0,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT CK_SanPham_TrangThai CHECK (TrangThai IN (N'Đang kinh doanh', N'Ngừng kinh doanh')),
    CONSTRAINT PK_SanPham PRIMARY KEY (MaSanPham),
    CONSTRAINT UQ_SanPham_MaVach UNIQUE (MaVach),
    CONSTRAINT FK_SanPham_NhomSanPham_MaNhom FOREIGN KEY (MaNhom) REFERENCES dbo.NhomSanPham(MaNhom),
    CONSTRAINT FK_SanPham_NhaSanXuat_MaNSX FOREIGN KEY (MaNSX) REFERENCES dbo.NhaSanXuat(MaNSX),
    CONSTRAINT FK_SanPham_DonViTinh_MaDVT FOREIGN KEY (MaDVT) REFERENCES dbo.DonViTinh(MaDVT)
);
END
GO

-- NhaCungCap: Nhà cung cấp hàng cho nhà thuốc.
IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NULL
BEGIN
CREATE TABLE dbo.NhaCungCap (
    MaNCC INT IDENTITY(1,1) NOT NULL,
    TenNCC NVARCHAR(150) NOT NULL,
    MaSoThue VARCHAR(20) NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(200) NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT CK_NhaCungCap_TrangThai CHECK (TrangThai IN (N'Đang hợp tác', N'Ngừng hợp tác')),
    CONSTRAINT PK_NhaCungCap PRIMARY KEY (MaNCC),
    CONSTRAINT UQ_NhaCungCap_TenNCC UNIQUE (TenNCC)
);
END
GO

-- LoHang: Lô hàng của từng sản phẩm; tồn kho được quản lý theo lô (FEFO).
IF OBJECT_ID(N'dbo.LoHang', N'U') IS NULL
BEGIN
CREATE TABLE dbo.LoHang (
    MaLo INT IDENTITY(1,1) NOT NULL,
    MaSanPham INT NOT NULL,
    SoLo VARCHAR(30) NOT NULL,
    NgaySanXuat DATE NULL,
    HanSuDung DATE NOT NULL,
    GiaNhap DECIMAL(18,0) NOT NULL CONSTRAINT CK_LoHang_GiaNhap CHECK (GiaNhap >= 0),
    SoLuongTon INT NOT NULL CONSTRAINT CK_LoHang_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT PK_LoHang PRIMARY KEY (MaLo),
    CONSTRAINT UQ_LoHang_MaSanPham_SoLo UNIQUE (MaSanPham, SoLo),
    CONSTRAINT FK_LoHang_SanPham_MaSanPham FOREIGN KEY (MaSanPham) REFERENCES dbo.SanPham(MaSanPham)
);
END
GO

-- PhieuNhap: Phiếu nhập kho (master).
IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL
BEGIN
CREATE TABLE dbo.PhieuNhap (
    MaPhieuNhap INT IDENTITY(1,1) NOT NULL,
    SoPhieu VARCHAR(20) NOT NULL,
    NgayNhap DATETIME NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT GETDATE(),
    MaNCC INT NOT NULL,
    SoHoaDonNCC VARCHAR(30) NULL,
    MaNhanVien INT NOT NULL,
    TongTien DECIMAL(18,0) NOT NULL CONSTRAINT CK_PhieuNhap_TongTien CHECK (TongTien >= 0),
    GhiChu NVARCHAR(200) NULL,
    CONSTRAINT PK_PhieuNhap PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT UQ_PhieuNhap_SoPhieu UNIQUE (SoPhieu),
    CONSTRAINT FK_PhieuNhap_NhaCungCap_MaNCC FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien_MaNhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
);
END
GO

-- ChiTietPhieuNhap: Dòng hàng của phiếu nhập; mỗi dòng khai báo một lô.
IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ChiTietPhieuNhap (
    MaPhieuNhap INT NOT NULL,
    MaLo INT NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietPhieuNhap_SoLuong CHECK (SoLuong > 0),
    GiaNhap DECIMAL(18,0) NOT NULL CONSTRAINT CK_ChiTietPhieuNhap_GiaNhap CHECK (GiaNhap >= 0),
    ThanhTien AS (SoLuong * GiaNhap) PERSISTED,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPhieuNhap, MaLo),
    CONSTRAINT FK_ChiTietPhieuNhap_PhieuNhap_MaPhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES dbo.PhieuNhap(MaPhieuNhap),
    CONSTRAINT FK_ChiTietPhieuNhap_LoHang_MaLo FOREIGN KEY (MaLo) REFERENCES dbo.LoHang(MaLo)
);
END
GO

-- PhieuXuatHuy: Phiếu xuất hủy hàng hết hạn hoặc hư hỏng (master).
IF OBJECT_ID(N'dbo.PhieuXuatHuy', N'U') IS NULL
BEGIN
CREATE TABLE dbo.PhieuXuatHuy (
    MaPhieuHuy INT IDENTITY(1,1) NOT NULL,
    SoPhieu VARCHAR(20) NOT NULL,
    NgayLap DATETIME NOT NULL CONSTRAINT DF_PhieuXuatHuy_NgayLap DEFAULT GETDATE(),
    MaNhanVien INT NOT NULL,
    TongGiaTri DECIMAL(18,0) NOT NULL CONSTRAINT CK_PhieuXuatHuy_TongGiaTri CHECK (TongGiaTri >= 0),
    GhiChu NVARCHAR(200) NULL,
    CONSTRAINT PK_PhieuXuatHuy PRIMARY KEY (MaPhieuHuy),
    CONSTRAINT UQ_PhieuXuatHuy_SoPhieu UNIQUE (SoPhieu),
    CONSTRAINT FK_PhieuXuatHuy_NhanVien_MaNhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
);
END
GO

-- ChiTietXuatHuy: Dòng hủy theo lô.
IF OBJECT_ID(N'dbo.ChiTietXuatHuy', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ChiTietXuatHuy (
    MaPhieuHuy INT NOT NULL,
    MaLo INT NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietXuatHuy_SoLuong CHECK (SoLuong > 0),
    GiaNhap DECIMAL(18,0) NOT NULL CONSTRAINT CK_ChiTietXuatHuy_GiaNhap CHECK (GiaNhap >= 0),
    LyDo NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_ChiTietXuatHuy PRIMARY KEY (MaPhieuHuy, MaLo),
    CONSTRAINT FK_ChiTietXuatHuy_PhieuXuatHuy_MaPhieuHuy FOREIGN KEY (MaPhieuHuy) REFERENCES dbo.PhieuXuatHuy(MaPhieuHuy),
    CONSTRAINT FK_ChiTietXuatHuy_LoHang_MaLo FOREIGN KEY (MaLo) REFERENCES dbo.LoHang(MaLo)
);
END
GO

-- KhachHang: Khách hàng thành viên (chỉ là dữ liệu, không đăng nhập).
IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
BEGIN
CREATE TABLE dbo.KhachHang (
    MaKhachHang INT IDENTITY(1,1) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(5) NULL CONSTRAINT CK_KhachHang_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    DiaChi NVARCHAR(200) NULL,
    DiemTichLuy INT NOT NULL CONSTRAINT DF_KhachHang_DiemTichLuy DEFAULT 0 CONSTRAINT CK_KhachHang_DiemTichLuy CHECK (DiemTichLuy >= 0),
    NgayTao DATETIME NOT NULL CONSTRAINT DF_KhachHang_NgayTao DEFAULT GETDATE(),
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKhachHang),
    CONSTRAINT UQ_KhachHang_SoDienThoai UNIQUE (SoDienThoai)
);
END
GO

-- KhuyenMai: Chương trình khuyến mãi theo sản phẩm hoặc theo tổng đơn.
IF OBJECT_ID(N'dbo.KhuyenMai', N'U') IS NULL
BEGIN
CREATE TABLE dbo.KhuyenMai (
    MaKhuyenMai INT IDENTITY(1,1) NOT NULL,
    TenKhuyenMai NVARCHAR(150) NOT NULL,
    LoaiApDung NVARCHAR(20) NOT NULL CONSTRAINT CK_KhuyenMai_LoaiApDung CHECK (LoaiApDung IN (N'Sản phẩm', N'Đơn hàng')),
    HinhThucGiam NVARCHAR(20) NOT NULL CONSTRAINT CK_KhuyenMai_HinhThucGiam CHECK (HinhThucGiam IN (N'Phần trăm', N'Số tiền')),
    GiaTriGiam DECIMAL(18,0) NOT NULL CONSTRAINT CK_KhuyenMai_GiaTriGiam CHECK (GiaTriGiam > 0),
    GiamToiDa DECIMAL(18,0) NULL,
    DonToiThieu DECIMAL(18,0) NULL,
    TuNgay DATE NOT NULL,
    DenNgay DATE NOT NULL,
    DangBat BIT NOT NULL CONSTRAINT DF_KhuyenMai_DangBat DEFAULT 1,
    CONSTRAINT PK_KhuyenMai PRIMARY KEY (MaKhuyenMai),
    CONSTRAINT CK_KhuyenMai_Ngay CHECK (DenNgay >= TuNgay)
);
END
GO

-- KhuyenMaiSanPham: Sản phẩm được áp dụng của chương trình theo sản phẩm.
IF OBJECT_ID(N'dbo.KhuyenMaiSanPham', N'U') IS NULL
BEGIN
CREATE TABLE dbo.KhuyenMaiSanPham (
    MaKhuyenMai INT NOT NULL,
    MaSanPham INT NOT NULL,
    CONSTRAINT PK_KhuyenMaiSanPham PRIMARY KEY (MaKhuyenMai, MaSanPham),
    CONSTRAINT FK_KhuyenMaiSanPham_KhuyenMai_MaKhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES dbo.KhuyenMai(MaKhuyenMai),
    CONSTRAINT FK_KhuyenMaiSanPham_SanPham_MaSanPham FOREIGN KEY (MaSanPham) REFERENCES dbo.SanPham(MaSanPham)
);
END
GO

-- Voucher: Mã giảm giá khách nhập khi thanh toán.
IF OBJECT_ID(N'dbo.Voucher', N'U') IS NULL
BEGIN
CREATE TABLE dbo.Voucher (
    MaVoucher INT IDENTITY(1,1) NOT NULL,
    MaCode VARCHAR(20) NOT NULL,
    HinhThucGiam NVARCHAR(20) NOT NULL CONSTRAINT CK_Voucher_HinhThucGiam CHECK (HinhThucGiam IN (N'Phần trăm', N'Số tiền')),
    GiaTriGiam DECIMAL(18,0) NOT NULL CONSTRAINT CK_Voucher_GiaTriGiam CHECK (GiaTriGiam > 0),
    GiamToiDa DECIMAL(18,0) NULL,
    DonToiThieu DECIMAL(18,0) NOT NULL CONSTRAINT DF_Voucher_DonToiThieu DEFAULT 0,
    SoLuotToiDa INT NOT NULL CONSTRAINT CK_Voucher_SoLuotToiDa CHECK (SoLuotToiDa > 0),
    SoLuotDaDung INT NOT NULL CONSTRAINT DF_Voucher_SoLuotDaDung DEFAULT 0,
    TuNgay DATE NOT NULL,
    DenNgay DATE NOT NULL,
    DangBat BIT NOT NULL CONSTRAINT DF_Voucher_DangBat DEFAULT 1,
    CONSTRAINT PK_Voucher PRIMARY KEY (MaVoucher),
    CONSTRAINT UQ_Voucher_MaCode UNIQUE (MaCode),
    CONSTRAINT CK_Voucher_Ngay CHECK (DenNgay >= TuNgay),
    CONSTRAINT CK_Voucher_LuotDung CHECK (SoLuotDaDung >= 0 AND SoLuotDaDung <= SoLuotToiDa)
);
END
GO

-- HoaDon: Hóa đơn bán hàng (master). Đã lập thì không sửa, chỉ hủy hoặc trả hàng.
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
BEGIN
CREATE TABLE dbo.HoaDon (
    MaHoaDon INT IDENTITY(1,1) NOT NULL,
    SoHoaDon VARCHAR(20) NOT NULL,
    NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
    MaNhanVien INT NOT NULL,
    MaKhachHang INT NULL,
    MaKhuyenMai INT NULL,
    MaVoucher INT NULL,
    TongTienHang DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_TongTienHang CHECK (TongTienHang >= 0),
    TienGiamKhuyenMai DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienGiamKhuyenMai DEFAULT 0,
    TienGiamVoucher DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienGiamVoucher DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_TongThanhToan CHECK (TongThanhToan >= 0),
    PhuongThucTT NVARCHAR(20) NOT NULL CONSTRAINT CK_HoaDon_PhuongThucTT CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản')),
    TienKhachDua DECIMAL(18,0) NOT NULL,
    TienThoi DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienThoi DEFAULT 0,
    DiemCong INT NOT NULL CONSTRAINT DF_HoaDon_DiemCong DEFAULT 0,
    DaXacNhanKeDon BIT NOT NULL CONSTRAINT DF_HoaDon_DaXacNhanKeDon DEFAULT 0,
    ThoiDiemXacNhan DATETIME NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Đã thanh toán', N'Đã hủy')),
    CONSTRAINT PK_HoaDon PRIMARY KEY (MaHoaDon),
    CONSTRAINT UQ_HoaDon_SoHoaDon UNIQUE (SoHoaDon),
    CONSTRAINT CK_HoaDon_TienKhachDua CHECK (TienKhachDua >= TongThanhToan),
    CONSTRAINT FK_HoaDon_NhanVien_MaNhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien),
    CONSTRAINT FK_HoaDon_KhachHang_MaKhachHang FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_KhuyenMai_MaKhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES dbo.KhuyenMai(MaKhuyenMai),
    CONSTRAINT FK_HoaDon_Voucher_MaVoucher FOREIGN KEY (MaVoucher) REFERENCES dbo.Voucher(MaVoucher)
);
END
GO

-- ChiTietHoaDon: Dòng hàng của hóa đơn, tách theo lô đã xuất (FEFO).
IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) NOT NULL,
    MaHoaDon INT NOT NULL,
    MaLo INT NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietHoaDon_SoLuong CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT CK_ChiTietHoaDon_DonGia CHECK (DonGia >= 0),
    MaKhuyenMai INT NULL,
    TienGiam DECIMAL(18,0) NOT NULL CONSTRAINT DF_ChiTietHoaDon_TienGiam DEFAULT 0,
    ThanhTien AS (SoLuong * DonGia - TienGiam) PERSISTED,
    SoLuongDaTra INT NOT NULL CONSTRAINT DF_ChiTietHoaDon_SoLuongDaTra DEFAULT 0,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaCTHD),
    CONSTRAINT UQ_ChiTietHoaDon_MaHoaDon_MaLo UNIQUE (MaHoaDon, MaLo),
    CONSTRAINT CK_ChiTietHoaDon_DaTra CHECK (SoLuongDaTra >= 0 AND SoLuongDaTra <= SoLuong),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon_MaHoaDon FOREIGN KEY (MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTietHoaDon_LoHang_MaLo FOREIGN KEY (MaLo) REFERENCES dbo.LoHang(MaLo),
    CONSTRAINT FK_ChiTietHoaDon_KhuyenMai_MaKhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES dbo.KhuyenMai(MaKhuyenMai)
);
END
GO

-- YeuCauHuyHoaDon: Yêu cầu hủy hóa đơn do nhân viên gửi, Chủ nhà thuốc duyệt hoặc từ chối.
IF OBJECT_ID(N'dbo.YeuCauHuyHoaDon', N'U') IS NULL
BEGIN
CREATE TABLE dbo.YeuCauHuyHoaDon (
    MaYeuCau INT IDENTITY(1,1) NOT NULL,
    MaHoaDon INT NOT NULL,
    MaNVYeuCau INT NOT NULL,
    NgayYeuCau DATETIME NOT NULL CONSTRAINT DF_YeuCauHuyHoaDon_NgayYeuCau DEFAULT GETDATE(),
    LyDo NVARCHAR(200) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT CK_YeuCauHuyHoaDon_TrangThai CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối')),
    MaNVDuyet INT NULL,
    NgayDuyet DATETIME NULL,
    LyDoTuChoi NVARCHAR(200) NULL,
    CONSTRAINT PK_YeuCauHuyHoaDon PRIMARY KEY (MaYeuCau),
    CONSTRAINT FK_YeuCauHuyHoaDon_HoaDon_MaHoaDon FOREIGN KEY (MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon),
    CONSTRAINT FK_YeuCauHuyHoaDon_NhanVien_MaNVYeuCau FOREIGN KEY (MaNVYeuCau) REFERENCES dbo.NhanVien(MaNhanVien),
    CONSTRAINT FK_YeuCauHuyHoaDon_NhanVien_MaNVDuyet FOREIGN KEY (MaNVDuyet) REFERENCES dbo.NhanVien(MaNhanVien)
);
END
GO

-- PhieuTraHang: Phiếu khách trả hàng theo hóa đơn gốc (master).
IF OBJECT_ID(N'dbo.PhieuTraHang', N'U') IS NULL
BEGIN
CREATE TABLE dbo.PhieuTraHang (
    MaPhieuTra INT IDENTITY(1,1) NOT NULL,
    SoPhieu VARCHAR(20) NOT NULL,
    MaHoaDon INT NOT NULL,
    MaNhanVien INT NOT NULL,
    NgayTra DATETIME NOT NULL CONSTRAINT DF_PhieuTraHang_NgayTra DEFAULT GETDATE(),
    TongTienHoan DECIMAL(18,0) NOT NULL CONSTRAINT CK_PhieuTraHang_TongTienHoan CHECK (TongTienHoan >= 0),
    DiemThuHoi INT NOT NULL CONSTRAINT DF_PhieuTraHang_DiemThuHoi DEFAULT 0,
    LyDo NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_PhieuTraHang PRIMARY KEY (MaPhieuTra),
    CONSTRAINT UQ_PhieuTraHang_SoPhieu UNIQUE (SoPhieu),
    CONSTRAINT FK_PhieuTraHang_HoaDon_MaHoaDon FOREIGN KEY (MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon),
    CONSTRAINT FK_PhieuTraHang_NhanVien_MaNhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
);
END
GO

-- ChiTietTraHang: Dòng hàng trả, gắn với dòng hóa đơn gốc.
IF OBJECT_ID(N'dbo.ChiTietTraHang', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ChiTietTraHang (
    MaPhieuTra INT NOT NULL,
    MaCTHD INT NOT NULL,
    SoLuongTra INT NOT NULL CONSTRAINT CK_ChiTietTraHang_SoLuongTra CHECK (SoLuongTra > 0),
    TienHoan DECIMAL(18,0) NOT NULL CONSTRAINT CK_ChiTietTraHang_TienHoan CHECK (TienHoan >= 0),
    TinhTrangHang NVARCHAR(20) NOT NULL CONSTRAINT CK_ChiTietTraHang_TinhTrangHang CHECK (TinhTrangHang IN (N'Nguyên vẹn', N'Hư hỏng')),
    DaNhapLaiKho BIT NOT NULL CONSTRAINT DF_ChiTietTraHang_DaNhapLaiKho DEFAULT 0,
    CONSTRAINT PK_ChiTietTraHang PRIMARY KEY (MaPhieuTra, MaCTHD),
    CONSTRAINT FK_ChiTietTraHang_PhieuTraHang_MaPhieuTra FOREIGN KEY (MaPhieuTra) REFERENCES dbo.PhieuTraHang(MaPhieuTra),
    CONSTRAINT FK_ChiTietTraHang_ChiTietHoaDon_MaCTHD FOREIGN KEY (MaCTHD) REFERENCES dbo.ChiTietHoaDon(MaCTHD)
);
END
GO

-- ThamSoHeThong: Tham số cấu hình: số lần sai mật khẩu, ngày cảnh báo hạn, hạn tối thiểu khi nhập, tỷ lệ điểm...
IF OBJECT_ID(N'dbo.ThamSoHeThong', N'U') IS NULL
BEGIN
CREATE TABLE dbo.ThamSoHeThong (
    MaThamSo VARCHAR(50) NOT NULL,
    GiaTri NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(200) NULL,
    CONSTRAINT PK_ThamSoHeThong PRIMARY KEY (MaThamSo)
);
END
GO
