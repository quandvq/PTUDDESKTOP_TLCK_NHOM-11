using System;
using System.Drawing;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.DTO;

namespace VPharma.GUI.HeThong
{
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanBLL nghiepVuTaiKhoan = new TaiKhoanBLL();

        public NhanVienDTO NguoiDungDangNhap { get; private set; }

        public FrmDangNhap()
        {
            InitializeComponent();
            ApDungGiaoDien();
            CanGiuaKhungDangNhap();
        }

        private void ApDungGiaoDien()
        {
            ThemeManager.ApplyForm(this);

            // Thân hộp nền trắng; dải đầu (VSidebar), logo, ô nhập, hộp báo lỗi tự lấy màu từ ThemeManager.
            BackColor = ThemeManager.Surface;
            pnlKhungDangNhap.BackColor = ThemeManager.Surface;
            chkHienMatKhau.ForeColor = ThemeManager.TextMuted;
        }

        private void btnDangNhap_Click(object nguonPhatSinh, EventArgs suKien)
        {
            AnThongBaoLoi();

            ServiceResult<NhanVienDTO> ketQuaDangNhap = nghiepVuTaiKhoan.DangNhap(
                txtTenDangNhap.Text,
                txtMatKhau.Text);

            if (!ketQuaDangNhap.Success)
            {
                HienThongBaoLoi(ketQuaDangNhap.Message);
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    txtTenDangNhap.Focus();
                }
                else
                {
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                }
                return;
            }

            NguoiDungDangNhap = ketQuaDangNhap.Data;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnThoat_Click(object nguonPhatSinh, EventArgs suKien)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object nguonPhatSinh, EventArgs suKien)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void oNhapLieu_TextChanged(object nguonPhatSinh, EventArgs suKien)
        {
            AnThongBaoLoi();
        }

        private void HienThongBaoLoi(string noiDungLoi)
        {
            pnlThongBaoLoi.NoiDung = noiDungLoi;
            pnlThongBaoLoi.Visible = true;
        }

        private void AnThongBaoLoi()
        {
            if (!pnlThongBaoLoi.Visible) return;
            pnlThongBaoLoi.NoiDung = string.Empty;
            pnlThongBaoLoi.Visible = false;
        }

        private void FrmDangNhap_Resize(object nguonPhatSinh, EventArgs suKien)
        {
            CanGiuaKhungDangNhap();
        }

        // Khung đăng nhập lấp đầy hộp (Dock = Fill) thì không cần canh giữa;
        // chỉ canh khi khung đặt vị trí tự do.
        private void CanGiuaKhungDangNhap()
        {
            if (pnlKhungDangNhap.Dock == DockStyle.Fill) return;
            int viTriX = Math.Max(16, (ClientSize.Width - pnlKhungDangNhap.Width) / 2);
            int viTriY = Math.Max(16, (ClientSize.Height - pnlKhungDangNhap.Height) / 2);
            pnlKhungDangNhap.Location = new Point(viTriX, viTriY);
        }
    }
}
