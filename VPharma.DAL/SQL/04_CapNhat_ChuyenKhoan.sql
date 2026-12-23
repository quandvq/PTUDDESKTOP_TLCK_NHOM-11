/* =====================================================================
   04_CapNhat_ChuyenKhoan.sql
   Thêm / cập nhật tài khoản nhận tiền chuyển khoản (mã QR VietQR) cho CSDL VPharmaDB đang có,
   không cần chạy lại 00 -> 02. Chạy lại nhiều lần vẫn an toàn.
   Đổi tài khoản nhận tiền: sửa 4 giá trị bên dưới rồi chạy lại.
   Mã BIN NAPAS một số ngân hàng: Sacombank 970403, Vietcombank 970436, VietinBank 970415,
   BIDV 970418, Agribank 970405, Techcombank 970407, MB 970422, ACB 970416, VPBank 970432.
   ===================================================================== */
USE VPharmaDB;
GO

MERGE dbo.ThamSoHeThong AS dich
USING (VALUES
    ('NGAN_HANG_TEN',    N'Sacombank',      N'Tên ngân hàng nhận tiền chuyển khoản (hiện trên mã QR)'),
    ('NGAN_HANG_BIN',    N'970403',         N'Mã BIN NAPAS của ngân hàng nhận tiền (Sacombank = 970403)'),
    ('NGAN_HANG_SO_TK',  N'0000000000',         N'Số tài khoản nhận tiền chuyển khoản'),
    ('NGAN_HANG_CHU_TK', N'NGUYEN VAN A', N'Tên chủ tài khoản nhận tiền (không dấu, chữ hoa)')
) AS nguon (MaThamSo, GiaTri, MoTa)
ON dich.MaThamSo = nguon.MaThamSo
WHEN MATCHED THEN
    UPDATE SET GiaTri = nguon.GiaTri, MoTa = nguon.MoTa
WHEN NOT MATCHED THEN
    INSERT (MaThamSo, GiaTri, MoTa) VALUES (nguon.MaThamSo, nguon.GiaTri, nguon.MoTa);
GO

SELECT MaThamSo, GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo LIKE 'NGAN_HANG%';
GO
