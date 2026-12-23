using System;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.GUI.HeThong;

namespace VPharma.GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Đăng xuất ở FrmChinh trả về DialogResult.Retry thì quay lại màn hình đăng nhập
            while (true)
            {
                using (var formDangNhap = new FrmDangNhap())
                {
                    if (formDangNhap.ShowDialog() != DialogResult.OK)
                        return;
                }

                DialogResult ketQua;
                using (var formChinh = new FrmChinh(TaiKhoanBLL.NguoiDungHienTai))
                {
                    ketQua = formChinh.ShowDialog();
                }

                TaiKhoanBLL.DangXuat();
                if (ketQua != DialogResult.Retry)
                    return;
            }
        }
    }
}
