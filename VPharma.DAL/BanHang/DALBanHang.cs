// Lớp truy cập dữ liệu BanHangDAL
// Chức năng:
// - Tìm lô hàng để bán theo nguyên tắc FEFO và tìm khách hàng theo số điện thoại.
// - Lưu hóa đơn trong một giao dịch: sinh số hóa đơn, thêm hóa đơn và chi tiết, trừ tồn lô,
//   cộng điểm khách hàng, tăng lượt dùng voucher.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;
using VPharma.DTO.BanHang;

namespace VPharma.DAL.BanHang
{
    // Lớp truy cập dữ liệu cho màn hình Bán hàng.
    public class BanHangDAL
    {
        // Lấy lô hàng bán theo nguyên tắc FEFO (hạn sử dụng gần nhất, còn hạn, tồn > 0).
        public DataTable TimSanPhamFEFO(string tuKhoa)
        {
            const string sql = @"
                SELECT TOP 1
                    sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon,
                    l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon
                FROM dbo.SanPham sp
                INNER JOIN dbo.LoHang l ON sp.MaSanPham = l.MaSanPham
                WHERE sp.TrangThai = N'Đang kinh doanh'
                  AND l.SoLuongTon > 0
                  AND l.HanSuDung >= CAST(GETDATE() AS DATE)
                  AND (sp.MaVach = @kw OR sp.TenSanPham COLLATE Latin1_General_CI_AI LIKE N'%' + @kw + N'%')
                ORDER BY l.HanSuDung ASC, l.MaLo ASC";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@kw", tuKhoa));
        }

        // Lô FEFO (hạn gần nhất, còn tồn, còn hạn) của đúng một sản phẩm: dùng khi chọn từ danh sách gợi ý.
        public DataTable TimSanPhamFEFOTheoMa(int maSanPham)
        {
            const string sql = @"
                SELECT TOP 1
                    sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon,
                    l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon
                FROM dbo.SanPham sp
                INNER JOIN dbo.LoHang l ON sp.MaSanPham = l.MaSanPham
                WHERE sp.MaSanPham = @MaSP
                  AND sp.TrangThai = @TrangThaiDangKD
                  AND l.SoLuongTon > 0
                  AND l.HanSuDung >= @Ngay
                ORDER BY l.HanSuDung ASC, l.MaLo ASC";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@MaSP", SqlDbType.Int) { Value = maSanPham },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDangKinhDoanh },
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = DateTime.Today });
        }

        // Mọi lô còn hạn (HanSuDung >= @Ngay), còn tồn của một sản phẩm đang kinh doanh, theo thứ tự FEFO:
        // hạn sử dụng gần nhất trước, cùng hạn thì lô nhập trước (MaLo nhỏ) trước. Kèm tên đơn vị tính.
        public DataTable LayLoConHanTheoSanPham(int maSanPham)
        {
            const string sql = @"
                SELECT sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon, dvt.TenDVT,
                       l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon
                FROM dbo.SanPham sp
                INNER JOIN dbo.LoHang l ON l.MaSanPham = sp.MaSanPham
                INNER JOIN dbo.DonViTinh dvt ON dvt.MaDVT = sp.MaDVT
                WHERE sp.MaSanPham = @MaSP
                  AND sp.TrangThai = @TrangThaiDangKD
                  AND l.SoLuongTon > 0
                  AND l.HanSuDung >= @Ngay
                ORDER BY l.HanSuDung ASC, l.MaLo ASC";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@MaSP", SqlDbType.Int) { Value = maSanPham },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDangKinhDoanh },
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = DateTime.Today });
        }

        // Gợi ý sản phẩm khi gõ: khớp ở bất kỳ vị trí nào trong tên (không phân biệt hoa thường, có dấu / không dấu)
        // hoặc phần đầu mã vạch. Chỉ sản phẩm đang kinh doanh còn lô còn hạn, còn tồn.
        // Tên bắt đầu bằng từ khóa xếp trước. tuKhoa đã được BLL thoát ký tự đại diện của LIKE.
        public DataTable GoiYSanPham(string tuKhoa, int soDong)
        {
            const string sql = @"
                SELECT TOP (@SoDong)
                    sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon,
                    SUM(l.SoLuongTon) AS TonBanDuoc,
                    MIN(l.HanSuDung) AS HanGanNhat
                FROM dbo.SanPham sp
                INNER JOIN dbo.LoHang l ON l.MaSanPham = sp.MaSanPham
                WHERE sp.TrangThai = @TrangThaiDangKD
                  AND l.SoLuongTon > 0
                  AND l.HanSuDung >= @Ngay
                  AND (sp.TenSanPham COLLATE Latin1_General_CI_AI LIKE N'%' + @kw + N'%'
                       OR sp.MaVach LIKE @kw + '%')
                GROUP BY sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon
                ORDER BY CASE WHEN sp.TenSanPham COLLATE Latin1_General_CI_AI LIKE @kw + N'%' THEN 0 ELSE 1 END,
                         sp.TenSanPham";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@kw", SqlDbType.NVarChar, 200) { Value = tuKhoa },
                new SqlParameter("@SoDong", SqlDbType.Int) { Value = soDong },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDangKinhDoanh },
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = DateTime.Today });
        }

        // Đầu hóa đơn để in, kèm tên / địa chỉ nhà thuốc (ThamSoHeThong). Truyền mã hoặc số hóa đơn.
        public DataTable LayDauHoaDonDeIn(int? maHoaDon, string soHoaDon)
        {
            const string sql = @"
                SELECT hd.MaHoaDon, hd.SoHoaDon, hd.NgayLap,
                       nv.HoTen AS TenNhanVien, kh.HoTen AS TenKhachHang, kh.SoDienThoai,
                       hd.TongTienHang, hd.TienGiamKhuyenMai, km.TenKhuyenMai,
                       hd.TienGiamVoucher, vc.MaCode,
                       hd.TongThanhToan, hd.PhuongThucTT, hd.TienKhachDua, hd.TienThoi, hd.DiemCong, hd.TrangThai,
                       (SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = 'TEN_NHA_THUOC') AS TenNhaThuoc,
                       (SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = 'DIA_CHI_NHA_THUOC') AS DiaChiNhaThuoc
                FROM dbo.HoaDon hd
                INNER JOIN dbo.NhanVien nv ON nv.MaNhanVien = hd.MaNhanVien
                LEFT JOIN dbo.KhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
                LEFT JOIN dbo.KhuyenMai km ON km.MaKhuyenMai = hd.MaKhuyenMai
                LEFT JOIN dbo.Voucher vc ON vc.MaVoucher = hd.MaVoucher
                WHERE (@MaHD IS NOT NULL AND hd.MaHoaDon = @MaHD)
                   OR (@SoHD IS NOT NULL AND hd.SoHoaDon = @SoHD)";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@MaHD", SqlDbType.Int) { Value = (object)maHoaDon ?? DBNull.Value },
                new SqlParameter("@SoHD", SqlDbType.VarChar, 30) { Value = (object)soHoaDon ?? DBNull.Value });
        }

        // Các dòng của hóa đơn để in, theo thứ tự đã bán.
        public DataTable LayDongHoaDonDeIn(int maHoaDon)
        {
            const string sql = @"
                SELECT sp.TenSanPham, l.SoLo, ct.SoLuong, ct.DonGia, ct.TienGiam, ct.ThanhTien
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN dbo.SanPham sp ON sp.MaSanPham = l.MaSanPham
                WHERE ct.MaHoaDon = @MaHD
                ORDER BY ct.MaCTHD";

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHoaDon });
        }

        // Các tham số tài khoản nhận tiền chuyển khoản (MaThamSo -> GiaTri).
        public DataTable LayThamSoChuyenKhoan()
        {
            const string sql = @"
                SELECT MaThamSo, GiaTri
                FROM dbo.ThamSoHeThong
                WHERE MaThamSo IN ('NGAN_HANG_TEN', 'NGAN_HANG_BIN', 'NGAN_HANG_SO_TK', 'NGAN_HANG_CHU_TK')";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Tìm khách hàng theo số điện thoại.
        public DataTable TimKhachHangTheoSDT(string sdt)
        {
            const string sql = @"SELECT MaKhachHang, HoTen, SoDienThoai, DiemTichLuy
                                 FROM dbo.KhachHang WHERE SoDienThoai = @sdt";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@sdt", sdt));
        }

        // Lưu hóa đơn trong một giao dịch: HoaDon + ChiTietHoaDon + trừ LoHang + cộng điểm + tăng lượt voucher.
        // Trả về số hóa đơn vừa tạo.
        public string ThanhToanHoaDon(HoaDonDTO hd, List<GioHangItemDTO> items)
        {
            string soHoaDon = null;

            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                // 1. Sinh số hóa đơn (HD + 7 chữ số); khóa bảng tới hết giao dịch để hai quầy không trùng số.
                const string sqlMax = "SELECT ISNULL(MAX(MaHoaDon), 0) + 1 FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)";
                int nextId = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlMax));
                soHoaDon = "HD" + nextId.ToString("D7");

                // 2. Thêm hóa đơn, lấy mã vừa tạo.
                const string sqlHD = @"
                    INSERT INTO dbo.HoaDon
                    (SoHoaDon, NgayLap, MaNhanVien, MaKhachHang, MaKhuyenMai, MaVoucher,
                     TongTienHang, TienGiamKhuyenMai, TienGiamVoucher, TongThanhToan,
                     PhuongThucTT, TienKhachDua, TienThoi, DiemCong,
                     DaXacNhanKeDon, ThoiDiemXacNhan, TrangThai)
                    VALUES
                    (@SoHD, GETDATE(), @MaNV, @MaKH, @MaKM, @MaVC,
                     @TongHang, @GiamKM, @GiamVC, @TongTT,
                     @PTTT, @KhachDua, @TienThoi, @DiemCong,
                     @XacNhanKD, @ThoiDiemXN, N'Đã thanh toán');
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int maHoaDon = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlHD,
                    new SqlParameter("@SoHD", soHoaDon),
                    new SqlParameter("@MaNV", hd.MaNhanVien),
                    new SqlParameter("@MaKH", hd.MaKhachHang),
                    new SqlParameter("@MaKM", hd.MaKhuyenMai),
                    new SqlParameter("@MaVC", hd.MaVoucher),
                    new SqlParameter("@TongHang", hd.TongTienHang),
                    new SqlParameter("@GiamKM", hd.TienGiamKhuyenMai),
                    new SqlParameter("@GiamVC", hd.TienGiamVoucher),
                    new SqlParameter("@TongTT", hd.TongThanhToan),
                    new SqlParameter("@PTTT", hd.PhuongThucTT),
                    new SqlParameter("@KhachDua", hd.TienKhachDua),
                    new SqlParameter("@TienThoi", hd.TienThoi),
                    new SqlParameter("@DiemCong", hd.DiemCong),
                    new SqlParameter("@XacNhanKD", hd.DaXacNhanKeDon),
                    new SqlParameter("@ThoiDiemXN", hd.ThoiDiemXacNhan)));

                // 3. Trừ tồn đúng lô rồi thêm chi tiết; lô không đủ tồn thì hủy cả giao dịch.
                // ThanhTien là cột tính toán PERSISTED (SoLuong * DonGia - TienGiam) nên không ghi vào.
                const string sqlTruLo = @"
                    UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon - @SL
                    WHERE MaLo = @MaLo AND SoLuongTon >= @SL";
                const string sqlCT = @"
                    INSERT INTO dbo.ChiTietHoaDon (MaHoaDon, MaLo, SoLuong, DonGia, TienGiam, SoLuongDaTra)
                    VALUES (@MaHD, @MaLo, @SL, @DonGia, @Giam, 0)";

                foreach (var item in items)
                {
                    int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruLo,
                        new SqlParameter("@SL", item.SoLuong),
                        new SqlParameter("@MaLo", item.MaLo));
                    if (soDong == 0)
                        throw new Exception("Lô " + item.SoLo + " của sản phẩm " + item.TenSanPham + " không đủ tồn kho!");

                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlCT,
                        new SqlParameter("@MaHD", maHoaDon),
                        new SqlParameter("@MaLo", item.MaLo),
                        new SqlParameter("@SL", item.SoLuong),
                        new SqlParameter("@DonGia", item.DonGia),
                        new SqlParameter("@Giam", item.GiamGiaDong));
                }

                // 4. Cộng điểm khách hàng (10.000đ = 1 điểm).
                if (hd.MaKhachHang.HasValue && hd.DiemCong > 0)
                {
                    const string sqlDiem = "UPDATE dbo.KhachHang SET DiemTichLuy = DiemTichLuy + @Diem WHERE MaKhachHang = @MaKH";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlDiem,
                        new SqlParameter("@Diem", hd.DiemCong),
                        new SqlParameter("@MaKH", hd.MaKhachHang.Value));
                }

                // 5. Tăng số lượt đã dùng của voucher.
                if (hd.MaVoucher.HasValue)
                {
                    const string sqlVC = "UPDATE dbo.Voucher SET SoLuotDaDung = SoLuotDaDung + 1 WHERE MaVoucher = @MaVC";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlVC,
                        new SqlParameter("@MaVC", hd.MaVoucher.Value));
                }
            });

            return soHoaDon;
        }
    }
}
