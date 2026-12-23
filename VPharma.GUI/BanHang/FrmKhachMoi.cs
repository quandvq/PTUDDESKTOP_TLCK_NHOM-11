// Hộp thoại FrmKhachMoi
// Chức năng:
// - Thêm nhanh khách hàng ngay tại quầy bán hàng (nút "+ Khách mới" của FrmBanHang).
// - Kiểm tra và lưu qua KhachHangBLL.Luu (họ tên, SĐT 10 số bắt đầu bằng 0, SĐT chưa dùng, ngày sinh...).
// - Lưu xong trả DialogResult.OK, khách vừa tạo (đã có mã) nằm ở KhachMoi.

using System;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.BanHang
{
    public partial class FrmKhachMoi : Form
    {
        private readonly KhachHangBLL _bll = new KhachHangBLL();

        public FrmKhachMoi() : this(null)
        {
        }

        // soDienThoai: SĐT thu ngân đã gõ ở ô tìm khách (nếu có) để điền sẵn.
        public FrmKhachMoi(string soDienThoai)
        {
            InitializeComponent();
            ApDungGiaoDien();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-30);
            dtpNgaySinh.Checked = false;
            if (!string.IsNullOrWhiteSpace(soDienThoai)) txtSoDienThoai.Text = soDienThoai.Trim();
        }

        // Khách vừa lưu (có MaKhachHang); null nếu chưa lưu.
        public KhachHangDTO KhachMoi { get; private set; }

        private void ApDungGiaoDien()
        {
            ThemeManager.ApplyForm(this);

            // Thân hộp nền trắng, dải tiêu đề nền Primary, đường kẻ trên hàng nút màu Border.
            BackColor = ThemeManager.Surface;
            pnlTieuDe.BackColor = ThemeManager.Primary;
            lblDuongKe.BackColor = ThemeManager.Border;

            UiHelpers.DatGoiY(txtHoTen, "Nguyễn Văn A");
            UiHelpers.DatGoiY(txtSoDienThoai, "10 số, bắt đầu bằng 0");
            UiHelpers.DatGoiY(txtDiaChi, "Không bắt buộc");
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtHoTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var kh = new KhachHangDTO
            {
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                GioiTinh = cboGioiTinh.SelectedIndex > 0 ? cboGioiTinh.SelectedItem.ToString() : null,
                NgaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value.Date : null,
                DiaChi = txtDiaChi.Text
            };

            string loi;
            try
            {
                loi = _bll.Luu(kh);
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Không lưu được khách hàng: " + ex.Message);
                return;
            }

            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                if (string.IsNullOrWhiteSpace(txtHoTen.Text) || loi.Contains("Họ tên")) txtHoTen.Focus();
                else if (loi.Contains("điện thoại")) txtSoDienThoai.Focus();
                else if (loi.Contains("Ngày sinh")) dtpNgaySinh.Focus();
                else if (loi.Contains("Địa chỉ")) txtDiaChi.Focus();
                return;
            }

            KhachMoi = kh;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
