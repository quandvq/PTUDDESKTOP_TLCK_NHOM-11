using System;
using System.Security.Cryptography;
using VPharma.DAL.HeThong;
using VPharma.DTO;

namespace VPharma.BLL.HeThong
{
    public class TaiKhoanBLL : BaseBLL
    {
        private const int SoVongBamMatKhau = 10000;
        private const int DoDaiMuoiBam = 16;
        private const int DoDaiMatKhauBam = 32;
        private const int DoDaiMatKhauToiThieu = 6;

        private readonly TaiKhoanDAL truyCapTaiKhoan = new TaiKhoanDAL();

        public static NhanVienDTO NguoiDungHienTai { get; private set; }

        public static void DangXuat()
        {
            NguoiDungHienTai = null;
        }

        public ServiceResult<NhanVienDTO> DangNhap(string tenDangNhap, string matKhau)
        {
            return Try(() =>
            {
                if (ValidationHelper.IsBlank(tenDangNhap))
                    return ServiceResult<NhanVienDTO>.Fail("Vui lòng nhập tên đăng nhập.");

                if (ValidationHelper.IsBlank(matKhau))
                    return ServiceResult<NhanVienDTO>.Fail("Vui lòng nhập mật khẩu.");

                NhanVienDTO nhanVien = truyCapTaiKhoan.LayThongTinTheoTenDangNhap(tenDangNhap.Trim());
                if (nhanVien == null)
                    return ServiceResult<NhanVienDTO>.Fail("Sai tên đăng nhập hoặc mật khẩu.");

                if (nhanVien.TrangThai == AppConstants.TrangThaiKhoa)
                    return ServiceResult<NhanVienDTO>.Fail("Tài khoản đã bị khóa. Vui lòng liên hệ chủ nhà thuốc.");

                if (nhanVien.TrangThai == AppConstants.TrangThaiNghiViec)
                    return ServiceResult<NhanVienDTO>.Fail("Tài khoản đã nghỉ việc, không thể đăng nhập.");

                if (nhanVien.TrangThai != AppConstants.TrangThaiHoatDong)
                    return ServiceResult<NhanVienDTO>.Fail("Tài khoản hiện không ở trạng thái hoạt động.");

                if (!KiemTraMatKhau(matKhau, nhanVien.MatKhauHash, nhanVien.MatKhauSalt))
                {
                    int soLanSaiToiDa = truyCapTaiKhoan.LaySoLanSaiMatKhauToiDa();
                    int soLanSaiMoi = nhanVien.SoLanSaiMatKhau + 1;

                    if (soLanSaiMoi >= soLanSaiToiDa)
                    {
                        truyCapTaiKhoan.CapNhatSoLanSaiMatKhau(nhanVien.MaNhanVien, soLanSaiMoi, AppConstants.TrangThaiKhoa);
                        return ServiceResult<NhanVienDTO>.Fail(
                            "Bạn đã nhập sai mật khẩu " + soLanSaiToiDa + " lần. Tài khoản đã bị khóa.");
                    }

                    truyCapTaiKhoan.CapNhatSoLanSaiMatKhau(nhanVien.MaNhanVien, soLanSaiMoi, nhanVien.TrangThai);
                    int soLanThuConLai = soLanSaiToiDa - soLanSaiMoi;
                    return ServiceResult<NhanVienDTO>.Fail(
                        "Sai tên đăng nhập hoặc mật khẩu. Còn " + soLanThuConLai + " lần thử.");
                }

                truyCapTaiKhoan.CapNhatDangNhapThanhCong(nhanVien.MaNhanVien);
                nhanVien.SoLanSaiMatKhau = 0;
                nhanVien.LanDangNhapCuoi = DateTime.Now;
                nhanVien.MatKhauHash = null;
                nhanVien.MatKhauSalt = null;
                NguoiDungHienTai = nhanVien;

                return ServiceResult<NhanVienDTO>.Ok(nhanVien, "Đăng nhập thành công.");
            });
        }

        public ServiceResult DoiMatKhau(string matKhauHienTai, string matKhauMoi, string nhapLaiMatKhau)
        {
            return Try(() =>
            {
                if (NguoiDungHienTai == null)
                    return ServiceResult.Fail("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");

                if (ValidationHelper.IsBlank(matKhauHienTai))
                    return ServiceResult.Fail("Vui lòng nhập mật khẩu hiện tại.");

                if (ValidationHelper.IsBlank(matKhauMoi))
                    return ServiceResult.Fail("Vui lòng nhập mật khẩu mới.");

                if (matKhauMoi.Length < DoDaiMatKhauToiThieu)
                    return ServiceResult.Fail("Mật khẩu mới phải có ít nhất " + DoDaiMatKhauToiThieu + " ký tự.");

                if (matKhauMoi == matKhauHienTai)
                    return ServiceResult.Fail("Mật khẩu mới phải khác mật khẩu hiện tại.");

                if (ValidationHelper.IsBlank(nhapLaiMatKhau))
                    return ServiceResult.Fail("Vui lòng nhập lại mật khẩu mới.");

                if (nhapLaiMatKhau != matKhauMoi)
                    return ServiceResult.Fail("Nhập lại mật khẩu mới không khớp.");

                NhanVienDTO nhanVien = truyCapTaiKhoan.LayThongTinTheoMaNhanVien(NguoiDungHienTai.MaNhanVien);
                if (nhanVien == null)
                    return ServiceResult.Fail("Không tìm thấy tài khoản đang đăng nhập.");

                if (!KiemTraMatKhau(matKhauHienTai, nhanVien.MatKhauHash, nhanVien.MatKhauSalt))
                    return ServiceResult.Fail("Mật khẩu hiện tại không đúng.");

                byte[] muoiMoi = TaoMuoiNgauNhien();
                byte[] matKhauHashMoi = BamMatKhau(matKhauMoi, muoiMoi, DoDaiMatKhauBam);

                truyCapTaiKhoan.CapNhatMatKhau(nhanVien.MaNhanVien, matKhauHashMoi, muoiMoi);
                return ServiceResult.Ok("Đổi mật khẩu thành công.");
            });
        }

        // Tạo muối và mật khẩu băm cho tài khoản mới, cùng thuật toán với lúc đăng nhập
        // (NhanVienBLL dùng hàm này khi thêm nhân viên).
        public static void TaoMatKhauBam(string matKhau, out byte[] matKhauHash, out byte[] matKhauSalt)
        {
            matKhauSalt = TaoMuoiNgauNhien();
            matKhauHash = BamMatKhau(matKhau, matKhauSalt, DoDaiMatKhauBam);
        }

        private static byte[] BamMatKhau(string matKhau, byte[] muoiBam, int doDaiKetQua)
        {
            using (var boBamMatKhau = new Rfc2898DeriveBytes(matKhau, muoiBam, SoVongBamMatKhau, HashAlgorithmName.SHA256))
            {
                return boBamMatKhau.GetBytes(doDaiKetQua);
            }
        }

        private static byte[] TaoMuoiNgauNhien()
        {
            byte[] muoiBam = new byte[DoDaiMuoiBam];
            using (var boSinhNgauNhien = new RNGCryptoServiceProvider())
            {
                boSinhNgauNhien.GetBytes(muoiBam);
            }
            return muoiBam;
        }

        private static bool KiemTraMatKhau(string matKhauNhap, byte[] matKhauDaBam, byte[] muoiBam)
        {
            if (matKhauDaBam == null || muoiBam == null || matKhauDaBam.Length == 0 || muoiBam.Length == 0)
                return false;

            byte[] matKhauVuaBam = BamMatKhau(matKhauNhap, muoiBam, matKhauDaBam.Length);
            return SoSanhHaiMangByte(matKhauVuaBam, matKhauDaBam);
        }

        private static bool SoSanhHaiMangByte(byte[] mangThuNhat, byte[] mangThuHai)
        {
            if (mangThuNhat == null || mangThuHai == null || mangThuNhat.Length != mangThuHai.Length)
                return false;

            int tongSaiKhac = 0;
            for (int chiSo = 0; chiSo < mangThuNhat.Length; chiSo++)
            {
                tongSaiKhac |= mangThuNhat[chiSo] ^ mangThuHai[chiSo];
            }
            return tongSaiKhac == 0;
        }
    }
}
