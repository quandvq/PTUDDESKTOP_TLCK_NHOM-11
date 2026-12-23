// Bộ icon V-Pharma
// Chức năng:
// - Liệt kê icon dùng trong giao diện, đặt tên tiếng Việt để file .Designer.cs đọc được (VIcon.Them thay vì ký tự "\uE710").
// - Mỗi icon là một ký tự của font "Segoe Fluent Icons" (Windows 11), dự phòng "Segoe MDL2 Assets" (Windows 10);
//   các mã dưới đây có trong cả hai font.
// - Vẽ icon bằng VIconGlyph.Ve, màu và cỡ do control gọi quyết định.

using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Icon dùng trong control V-Pharma.
    public enum VIcon
    {
        KhongCo,
        // Thao tác
        Them,
        TimKiem,
        Luu,
        Xoa,
        In,
        Huy,
        DauTich,
        LamMoi,
        Sua,
        Loc,
        XoaLoc,
        Xuat,
        Truoc,
        Sau,
        DangNhap,
        DangXuat,
        Khoa,
        MoKhoa,
        ChiaKhoa,
        // Đối tượng
        NguoiDung,
        NhomNguoi,
        DienThoai,
        Lich,
        Tien,
        HoaDon,
        QuetMa,
        The,
        // Trạng thái
        ThanhCong,
        CanhBao,
        Loi,
        ThongTin,
        // Menu
        TongQuan,
        BanHang,
        TraHang,
        NhapKho,
        TonKho,
        XuatHuy,
        NhaCungCap,
        SanPham,
        DanhMuc,
        KhuyenMai,
        PhanQuyen,
        BaoCao,
        BieuDo
    }

    // Tra ký tự và vẽ icon.
    public static class VIconGlyph
    {
        // Ký tự trong font icon ứng với từng VIcon; KhongCo trả chuỗi rỗng.
        public static string LayKyTu(VIcon icon)
        {
            // Máy không có Segoe Fluent Icons lẫn Segoe MDL2 Assets: không vẽ icon.
            if (ThemeManager.IconFontName == null) return "";
            switch (icon)
            {
                case VIcon.Them: return "\uE710";
                case VIcon.TimKiem: return "\uE721";
                case VIcon.Luu: return "\uE74E";
                case VIcon.Xoa: return "\uE74D";
                case VIcon.In: return "\uE749";
                case VIcon.Huy: return "\uE711";
                case VIcon.DauTich: return "\uE73E";
                case VIcon.LamMoi: return "\uE72C";
                case VIcon.Sua: return "\uE70F";
                case VIcon.Loc: return "\uE71C";
                case VIcon.XoaLoc: return "\uE894";
                case VIcon.Xuat: return "\uEDE1";
                case VIcon.Truoc: return "\uE76B";
                case VIcon.Sau: return "\uE76C";
                case VIcon.DangNhap: return "\uE72A";
                case VIcon.DangXuat: return "\uE7E8";
                case VIcon.Khoa: return "\uE72E";
                case VIcon.MoKhoa: return "\uE785";
                case VIcon.ChiaKhoa: return "\uE8D7";
                case VIcon.NguoiDung: return "\uE77B";
                case VIcon.NhomNguoi: return "\uE716";
                case VIcon.DienThoai: return "\uE717";
                case VIcon.Lich: return "\uE787";
                case VIcon.Tien: return "\uE825";
                case VIcon.HoaDon: return "\uE8A5";
                case VIcon.QuetMa: return "\uED14";
                case VIcon.The: return "\uE8EC";
                case VIcon.ThanhCong: return "\uE930";
                case VIcon.CanhBao: return "\uE7BA";
                case VIcon.Loi: return "\uE783";
                case VIcon.ThongTin: return "\uE946";
                case VIcon.TongQuan: return "\uECA5";
                case VIcon.BanHang: return "\uE7BF";
                case VIcon.TraHang: return "\uE7A7";
                case VIcon.NhapKho: return "\uE8B5";
                case VIcon.TonKho: return "\uE7B8";
                case VIcon.XuatHuy: return "\uE74D";
                case VIcon.NhaCungCap: return "\uE719";
                case VIcon.SanPham: return "\uE95E";
                case VIcon.DanhMuc: return "\uE8FD";
                case VIcon.KhuyenMai: return "\uE8EC";
                case VIcon.PhanQuyen: return "\uE8D7";
                case VIcon.BaoCao: return "\uE9D2";
                case VIcon.BieuDo: return "\uE9D2";
                default: return "";
            }
        }

        // Kích thước ô vuông chứa icon cỡ cho trước.
        public static Size DoKichThuoc(Graphics g, VIcon icon, float coChu)
        {
            string kyTu = LayKyTu(icon);
            if (kyTu.Length == 0) return Size.Empty;
            return TextRenderer.MeasureText(g, kyTu, ThemeManager.IconFont(coChu), Size.Empty, TextFormatFlags.NoPadding);
        }

        // Vẽ icon canh giữa trong khung.
        public static void Ve(Graphics g, VIcon icon, Rectangle khung, Color mau, float coChu)
        {
            string kyTu = LayKyTu(icon);
            if (kyTu.Length == 0) return;
            TextRenderer.DrawText(g, kyTu, ThemeManager.IconFont(coChu), khung, mau,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }
}
