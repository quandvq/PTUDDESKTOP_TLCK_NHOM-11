/* =====================================================================
   03_TruyVanBaoCao.sql – Các truy vấn mẫu cho báo cáo V-Pharma
   Chỉ đọc dữ liệu (SELECT), chạy bao nhiêu lần cũng được.
   Quy ước số liệu:
   - Doanh thu = TongThanhToan của hóa đơn "Đã thanh toán" (hóa đơn đã hủy không tính).
   - Doanh thu thuần = doanh thu − tiền hoàn của phiếu trả hàng (tính theo ngày trả).
   - Giá vốn = số lượng bán × giá nhập của đúng lô đã xuất (FEFO).
   Mỗi truy vấn có tham số @TuNgay, @DenNgay để dùng lại trong DAL / ReportViewer.
   ===================================================================== */
USE VPharmaDB;
GO
DECLARE @DenNgay DATE = CAST(GETDATE() AS DATE);
DECLARE @TuNgay  DATE = DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1));

-- 1. Doanh thu, giá vốn, lợi nhuận gộp theo tháng (12 tháng gần nhất)
WITH BanTheoThang AS (
    SELECT DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1) AS Thang,
           COUNT(DISTINCT hd.MaHoaDon) AS SoHoaDon,
           SUM(hd.TongThanhToan) AS DoanhThu
    FROM dbo.HoaDon hd
    WHERE hd.TrangThai = N'Đã thanh toán' AND CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1)
), GiaVon AS (
    SELECT DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1) AS Thang,
           SUM(ct.SoLuong * lo.GiaNhap) AS GiaVon
    FROM dbo.HoaDon hd
    JOIN dbo.ChiTietHoaDon ct ON ct.MaHoaDon = hd.MaHoaDon
    JOIN dbo.LoHang lo ON lo.MaLo = ct.MaLo
    WHERE hd.TrangThai = N'Đã thanh toán' AND CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1)
), TraHang AS (
    SELECT DATEFROMPARTS(YEAR(NgayTra), MONTH(NgayTra), 1) AS Thang, SUM(TongTienHoan) AS TienHoan
    FROM dbo.PhieuTraHang
    WHERE CAST(NgayTra AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY DATEFROMPARTS(YEAR(NgayTra), MONTH(NgayTra), 1)
)
SELECT FORMAT(b.Thang, 'MM/yyyy') AS Thang, b.SoHoaDon, b.DoanhThu,
       ISNULL(t.TienHoan, 0) AS TienHoanTraHang,
       b.DoanhThu - ISNULL(t.TienHoan, 0) AS DoanhThuThuan,
       g.GiaVon,
       b.DoanhThu - ISNULL(t.TienHoan, 0) - g.GiaVon AS LoiNhuanGopUocTinh
FROM BanTheoThang b
LEFT JOIN GiaVon g ON g.Thang = b.Thang
LEFT JOIN TraHang t ON t.Thang = b.Thang
ORDER BY b.Thang;

-- 2. Doanh thu từng ngày trong tháng hiện tại (biểu đồ cột trên dashboard)
SELECT CAST(NgayLap AS DATE) AS Ngay, COUNT(*) AS SoHoaDon, SUM(TongThanhToan) AS DoanhThu
FROM dbo.HoaDon
WHERE TrangThai = N'Đã thanh toán'
  AND NgayLap >= DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1)
GROUP BY CAST(NgayLap AS DATE)
ORDER BY Ngay;

-- 3. Top 10 sản phẩm bán chạy (theo doanh thu) trong khoảng ngày
SELECT TOP 10 sp.MaSanPham, sp.TenSanPham, dvt.TenDVT,
       SUM(ct.SoLuong) AS SoLuongBan,
       SUM(ct.ThanhTien) AS DoanhThu
FROM dbo.ChiTietHoaDon ct
JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon AND hd.TrangThai = N'Đã thanh toán'
JOIN dbo.LoHang lo ON lo.MaLo = ct.MaLo
JOIN dbo.SanPham sp ON sp.MaSanPham = lo.MaSanPham
JOIN dbo.DonViTinh dvt ON dvt.MaDVT = sp.MaDVT
WHERE CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
GROUP BY sp.MaSanPham, sp.TenSanPham, dvt.TenDVT
ORDER BY DoanhThu DESC;

-- 4. Doanh thu theo nhóm sản phẩm cấp 1 (biểu đồ tròn)
SELECT ISNULL(cha.TenNhom, n.TenNhom) AS NhomCap1, SUM(ct.ThanhTien) AS DoanhThu,
       CAST(100.0 * SUM(ct.ThanhTien) / SUM(SUM(ct.ThanhTien)) OVER () AS DECIMAL(5,2)) AS TyLePhanTram
FROM dbo.ChiTietHoaDon ct
JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon AND hd.TrangThai = N'Đã thanh toán'
JOIN dbo.LoHang lo ON lo.MaLo = ct.MaLo
JOIN dbo.SanPham sp ON sp.MaSanPham = lo.MaSanPham
JOIN dbo.NhomSanPham n ON n.MaNhom = sp.MaNhom
LEFT JOIN dbo.NhomSanPham cha ON cha.MaNhom = n.MaNhomCha
WHERE CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
GROUP BY ISNULL(cha.TenNhom, n.TenNhom)
ORDER BY DoanhThu DESC;

-- 5. Doanh số theo nhân viên
SELECT nv.MaNhanVien, nv.HoTen, vt.TenVaiTro, nv.TrangThai,
       COUNT(hd.MaHoaDon) AS SoHoaDon,
       SUM(hd.TongThanhToan) AS DoanhThu,
       AVG(hd.TongThanhToan) AS GiaTriTrungBinhMoiHoaDon
FROM dbo.NhanVien nv
JOIN dbo.VaiTro vt ON vt.MaVaiTro = nv.MaVaiTro
LEFT JOIN dbo.HoaDon hd ON hd.MaNhanVien = nv.MaNhanVien AND hd.TrangThai = N'Đã thanh toán'
     AND CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
GROUP BY nv.MaNhanVien, nv.HoTen, vt.TenVaiTro, nv.TrangThai
ORDER BY DoanhThu DESC;

-- 6. Tồn kho hiện tại theo sản phẩm (chỉ tính lô còn hạn) và cảnh báo dưới mức tối thiểu
SELECT sp.MaSanPham, sp.TenSanPham, sp.TrangThai, sp.MucTonToiThieu,
       ISNULL(SUM(CASE WHEN lo.HanSuDung > @DenNgay THEN lo.SoLuongTon END), 0) AS TonBanDuoc,
       ISNULL(SUM(CASE WHEN lo.HanSuDung <= @DenNgay THEN lo.SoLuongTon END), 0) AS TonDaHetHan,
       CASE WHEN ISNULL(SUM(CASE WHEN lo.HanSuDung > @DenNgay THEN lo.SoLuongTon END), 0) = 0 THEN N'Hết hàng'
            WHEN SUM(CASE WHEN lo.HanSuDung > @DenNgay THEN lo.SoLuongTon END) < sp.MucTonToiThieu THEN N'Dưới mức tối thiểu'
            ELSE N'Đủ hàng' END AS CanhBao
FROM dbo.SanPham sp
LEFT JOIN dbo.LoHang lo ON lo.MaSanPham = sp.MaSanPham
GROUP BY sp.MaSanPham, sp.TenSanPham, sp.TrangThai, sp.MucTonToiThieu
ORDER BY CanhBao, sp.TenSanPham;

-- 7. Lô đã hết hạn còn tồn và lô sắp hết hạn (≤ NGAY_CANH_BAO_HSD ngày)
DECLARE @NgayCanhBao INT = (SELECT CAST(GiaTri AS INT) FROM dbo.ThamSoHeThong WHERE MaThamSo = 'NGAY_CANH_BAO_HSD');
SELECT sp.TenSanPham, lo.SoLo, lo.HanSuDung, lo.SoLuongTon, lo.GiaNhap,
       lo.SoLuongTon * lo.GiaNhap AS GiaTriTon,
       DATEDIFF(DAY, @DenNgay, lo.HanSuDung) AS SoNgayConLai,
       CASE WHEN lo.HanSuDung <= @DenNgay THEN N'Đã hết hạn – cần xuất hủy' ELSE N'Sắp hết hạn' END AS TinhTrang
FROM dbo.LoHang lo
JOIN dbo.SanPham sp ON sp.MaSanPham = lo.MaSanPham
WHERE lo.SoLuongTon > 0 AND lo.HanSuDung <= DATEADD(DAY, @NgayCanhBao, @DenNgay)
ORDER BY lo.HanSuDung;

-- 8. Giá trị nhập hàng theo nhà cung cấp
SELECT ncc.TenNCC, COUNT(pn.MaPhieuNhap) AS SoPhieuNhap, SUM(pn.TongTien) AS TongGiaTriNhap,
       MAX(pn.NgayNhap) AS LanNhapGanNhat
FROM dbo.NhaCungCap ncc
LEFT JOIN dbo.PhieuNhap pn ON pn.MaNCC = ncc.MaNCC AND CAST(pn.NgayNhap AS DATE) BETWEEN @TuNgay AND @DenNgay
GROUP BY ncc.TenNCC
ORDER BY TongGiaTriNhap DESC;

-- 9. Top 10 khách hàng thân thiết
SELECT TOP 10 kh.MaKhachHang, kh.HoTen, kh.SoDienThoai, kh.DiemTichLuy,
       COUNT(hd.MaHoaDon) AS SoLanMua, SUM(hd.TongThanhToan) AS TongChiTieu, MAX(hd.NgayLap) AS LanMuaGanNhat
FROM dbo.KhachHang kh
JOIN dbo.HoaDon hd ON hd.MaKhachHang = kh.MaKhachHang AND hd.TrangThai = N'Đã thanh toán'
GROUP BY kh.MaKhachHang, kh.HoTen, kh.SoDienThoai, kh.DiemTichLuy
ORDER BY TongChiTieu DESC;

-- 10. Hiệu quả khuyến mãi (theo sản phẩm và theo đơn) và voucher
SELECT km.TenKhuyenMai AS ChuongTrinh, km.LoaiApDung, km.TuNgay, km.DenNgay,
       COUNT(DISTINCT x.MaHoaDon) AS SoHoaDonApDung, SUM(x.TienGiam) AS TongTienGiam
FROM dbo.KhuyenMai km
LEFT JOIN (
    SELECT ct.MaKhuyenMai, ct.MaHoaDon, ct.TienGiam
    FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon AND hd.TrangThai = N'Đã thanh toán'
    WHERE ct.MaKhuyenMai IS NOT NULL
    UNION ALL
    SELECT hd.MaKhuyenMai, hd.MaHoaDon,
           hd.TienGiamKhuyenMai - ISNULL((SELECT SUM(c.TienGiam) FROM dbo.ChiTietHoaDon c WHERE c.MaHoaDon = hd.MaHoaDon), 0)
    FROM dbo.HoaDon hd
    WHERE hd.MaKhuyenMai IS NOT NULL AND hd.TrangThai = N'Đã thanh toán'
) x ON x.MaKhuyenMai = km.MaKhuyenMai
GROUP BY km.TenKhuyenMai, km.LoaiApDung, km.TuNgay, km.DenNgay
UNION ALL
SELECT N'Voucher ' + v.MaCode, N'Voucher', v.TuNgay, v.DenNgay,
       COUNT(hd.MaHoaDon), SUM(hd.TienGiamVoucher)
FROM dbo.Voucher v
LEFT JOIN dbo.HoaDon hd ON hd.MaVoucher = v.MaVoucher AND hd.TrangThai = N'Đã thanh toán'
GROUP BY v.MaCode, v.TuNgay, v.DenNgay
ORDER BY TongTienGiam DESC;

-- 11. Khung giờ cao điểm (số hóa đơn trung bình theo giờ)
SELECT DATEPART(HOUR, NgayLap) AS Gio, COUNT(*) AS SoHoaDon, SUM(TongThanhToan) AS DoanhThu
FROM dbo.HoaDon
WHERE TrangThai = N'Đã thanh toán' AND CAST(NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
GROUP BY DATEPART(HOUR, NgayLap)
ORDER BY Gio;

-- 12. Tổng hợp hủy hóa đơn, trả hàng, xuất hủy theo tháng
SELECT FORMAT(Thang, 'MM/yyyy') AS Thang, SUM(SoHoaDonHuy) AS SoHoaDonHuy, SUM(SoPhieuTra) AS SoPhieuTra,
       SUM(TienHoan) AS TienHoanTraHang, SUM(GiaTriXuatHuy) AS GiaTriXuatHuy
FROM (
    SELECT DATEFROMPARTS(YEAR(hd.NgayLap), MONTH(hd.NgayLap), 1) AS Thang, 1 AS SoHoaDonHuy, 0 AS SoPhieuTra, 0 AS TienHoan, 0 AS GiaTriXuatHuy
    FROM dbo.HoaDon hd WHERE hd.TrangThai = N'Đã hủy'
    UNION ALL
    SELECT DATEFROMPARTS(YEAR(NgayTra), MONTH(NgayTra), 1), 0, 1, TongTienHoan, 0 FROM dbo.PhieuTraHang
    UNION ALL
    SELECT DATEFROMPARTS(YEAR(NgayLap), MONTH(NgayLap), 1), 0, 0, 0, TongGiaTri FROM dbo.PhieuXuatHuy
) t
WHERE Thang BETWEEN @TuNgay AND @DenNgay
GROUP BY Thang
ORDER BY Thang;

-- 13. Đối soát tồn kho: tồn lô phải bằng nhập − bán + hoàn hủy + trả nguyên vẹn − xuất hủy (kết quả rỗng = khớp)
SELECT lo.MaLo, lo.SoLuongTon,
       n.SL - ISNULL(b.SL, 0) + ISNULL(h.SL, 0) + ISNULL(t.SL, 0) - ISNULL(x.SL, 0) AS TonTheoChungTu
FROM dbo.LoHang lo
JOIN (SELECT MaLo, SUM(SoLuong) SL FROM dbo.ChiTietPhieuNhap GROUP BY MaLo) n ON n.MaLo = lo.MaLo
LEFT JOIN (SELECT MaLo, SUM(SoLuong) SL FROM dbo.ChiTietHoaDon GROUP BY MaLo) b ON b.MaLo = lo.MaLo
LEFT JOIN (SELECT ct.MaLo, SUM(ct.SoLuong) SL FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
           WHERE hd.TrangThai = N'Đã hủy' GROUP BY ct.MaLo) h ON h.MaLo = lo.MaLo
LEFT JOIN (SELECT ct.MaLo, SUM(tr.SoLuongTra) SL FROM dbo.ChiTietTraHang tr JOIN dbo.ChiTietHoaDon ct ON ct.MaCTHD = tr.MaCTHD
           WHERE tr.DaNhapLaiKho = 1 GROUP BY ct.MaLo) t ON t.MaLo = lo.MaLo
LEFT JOIN (SELECT MaLo, SUM(SoLuong) SL FROM dbo.ChiTietXuatHuy GROUP BY MaLo) x ON x.MaLo = lo.MaLo
WHERE lo.SoLuongTon <> n.SL - ISNULL(b.SL, 0) + ISNULL(h.SL, 0) + ISNULL(t.SL, 0) - ISNULL(x.SL, 0);
GO
