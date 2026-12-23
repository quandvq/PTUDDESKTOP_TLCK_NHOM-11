// Lớp VietQR
// Chức năng:
// - Dựng chuỗi mã QR chuyển khoản theo chuẩn VietQR (NAPAS, dựa trên EMVCo Merchant-Presented QR).
//   Khách quét bằng app ngân hàng bất kỳ: số tài khoản, số tiền và nội dung được điền sẵn.
// - Chỉ dựng chuỗi; vẽ ảnh QR do tầng GUI làm.
// - Cấu trúc (mỗi trường = mã 2 số + độ dài 2 số + giá trị):
//   00 phiên bản "01" | 01 "12" = QR động (có số tiền)
//   38 thông tin người nhận: 00 GUID NAPAS "A000000727" | 01 (00 mã BIN ngân hàng, 01 số tài khoản) | 02 "QRIBFTTA" (chuyển đến tài khoản)
//   53 tiền tệ "704" (VND) | 54 số tiền | 58 quốc gia "VN" | 62 thông tin thêm: 08 nội dung chuyển khoản
//   63 CRC16-CCITT (đa thức 0x1021, khởi tạo 0xFFFF) tính trên toàn bộ chuỗi kể cả "6304".

using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace VPharma.BLL.BanHang
{
    public static class VietQR
    {
        private const string GuidNapas = "A000000727";
        private const string DichVuChuyenDenTaiKhoan = "QRIBFTTA";
        public const int DoDaiNoiDungToiDa = 25;

        // Chuỗi QR cho một lần chuyển khoản. noiDung được bỏ dấu, viết hoa, cắt còn 25 ký tự.
        public static string TaoChuoi(string maBin, string soTaiKhoan, decimal soTien, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(maBin) || !Regex.IsMatch(maBin.Trim(), @"^\d{6}$"))
                throw new ArgumentException("Mã BIN ngân hàng phải gồm 6 chữ số.");
            if (string.IsNullOrWhiteSpace(soTaiKhoan) || !Regex.IsMatch(soTaiKhoan.Trim(), @"^[0-9A-Za-z]{1,19}$"))
                throw new ArgumentException("Số tài khoản chỉ gồm chữ và số, tối đa 19 ký tự.");
            if (soTien <= 0 || soTien != decimal.Truncate(soTien) || soTien > 9999999999999m)
                throw new ArgumentException("Số tiền chuyển khoản phải là số nguyên dương.");

            string nguoiNhan = Truong("00", maBin.Trim()) + Truong("01", soTaiKhoan.Trim());
            string thongTinNhan = Truong("00", GuidNapas)
                                + Truong("01", nguoiNhan)
                                + Truong("02", DichVuChuyenDenTaiKhoan);

            var sb = new StringBuilder();
            sb.Append(Truong("00", "01"));
            sb.Append(Truong("01", "12"));
            sb.Append(Truong("38", thongTinNhan));
            sb.Append(Truong("53", "704"));
            sb.Append(Truong("54", soTien.ToString("0", CultureInfo.InvariantCulture)));
            sb.Append(Truong("58", "VN"));

            string nd = ChuanHoaNoiDung(noiDung);
            if (nd.Length > 0) sb.Append(Truong("62", Truong("08", nd)));

            sb.Append("6304");
            sb.Append(Crc16(sb.ToString()).ToString("X4"));
            return sb.ToString();
        }

        // Nội dung chuyển khoản an toàn cho mọi ngân hàng: không dấu, chữ hoa, chỉ chữ / số / khoảng trắng.
        public static string ChuanHoaNoiDung(string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung)) return "";
            var sb = new StringBuilder();
            foreach (char c in noiDung.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                char k = c == 'đ' ? 'd' : c == 'Đ' ? 'D' : c;
                if ((k >= 'a' && k <= 'z') || (k >= 'A' && k <= 'Z') || (k >= '0' && k <= '9') || k == ' ')
                    sb.Append(char.ToUpperInvariant(k));
            }
            string kq = Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
            return kq.Length > DoDaiNoiDungToiDa ? kq.Substring(0, DoDaiNoiDungToiDa).TrimEnd() : kq;
        }

        private static string Truong(string ma, string giaTri)
        {
            if (giaTri.Length > 99) throw new ArgumentException("Trường " + ma + " quá dài.");
            return ma + giaTri.Length.ToString("00", CultureInfo.InvariantCulture) + giaTri;
        }

        // CRC-16/CCITT-FALSE trên các byte ASCII của chuỗi.
        public static ushort Crc16(string chuoi)
        {
            ushort crc = 0xFFFF;
            foreach (byte b in Encoding.ASCII.GetBytes(chuoi))
            {
                crc ^= (ushort)(b << 8);
                for (int i = 0; i < 8; i++)
                    crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
            }
            return crc;
        }
    }
}
