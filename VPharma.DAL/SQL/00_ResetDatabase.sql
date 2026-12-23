/* 00_ResetDatabase.sql – XÓA TOÀN BỘ CSDL VPharmaDB (mất hết dữ liệu).
   Dùng khi muốn nạp lại từ đầu: 00_ResetDatabase.sql → 01_Schema.sql → 02_SeedData.sql */
USE master;
GO
IF DB_ID(N'VPharmaDB') IS NOT NULL
BEGIN
    ALTER DATABASE VPharmaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE VPharmaDB;
END
GO
