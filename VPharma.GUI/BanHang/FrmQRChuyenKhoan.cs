// Hộp thoại FrmQRChuyenKhoan
// Chức năng:
// - Hiện mã QR VietQR (tài khoản nhận tiền + số tiền + nội dung) để khách quét bằng app ngân hàng.
// - Thu ngân kiểm tra tiền đã về rồi bấm "Đã nhận tiền" (DialogResult.OK) để lưu hóa đơn;
//   "Hủy" / Esc quay lại đơn, chưa lưu gì. Ứng dụng không tự biết khách đã chuyển hay chưa.
// - Ảnh QR vẽ bằng thư viện QRCoder (NuGet), không cần internet.

using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QRCoder;
using VPharma.DTO.BanHang;

namespace VPharma.GUI.BanHang
{
    public partial class FrmQRChuyenKhoan : Form
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        // Chỉ dùng cho View Designer.
        public FrmQRChuyenKhoan()
        {
            InitializeComponent();
            ApDungGiaoDien();
        }

        // chuoiQR: chuỗi VietQR do BanHangBLL.TaoChuoiVietQR dựng.
        public FrmQRChuyenKhoan(TaiKhoanNhanTienDTO tk, decimal soTien, string noiDung, string chuoiQR) : this()
        {
            ChuoiQR = chuoiQR;
            lblSoTien.Text = soTien.ToString("N0", ViVN) + " ₫";
            lblNganHang.Text = tk.TenNganHang;
            lblSoTaiKhoan.Text = tk.SoTaiKhoan;
            lblChuTaiKhoan.Text = string.IsNullOrEmpty(tk.TenChuTaiKhoan) ? "—" : tk.TenChuTaiKhoan;
            lblNoiDung.Text = noiDung;
            picQR.Image = VeMaQR(chuoiQR);
        }

        public string ChuoiQR { get; private set; }

        // Ảnh QR mức sửa lỗi M, có viền trắng (quiet zone) để máy quét dễ nhận.
        public static Bitmap VeMaQR(string chuoi)
        {
            using (var boTao = new QRCodeGenerator())
            using (QRCodeData duLieu = boTao.CreateQrCode(chuoi, QRCodeGenerator.ECCLevel.M))
            using (var qr = new QRCode(duLieu))
            {
                return qr.GetGraphic(10, Color.Black, Color.White, true);
            }
        }

        private void ApDungGiaoDien()
        {
            ThemeManager.ApplyForm(this);

            // Thân hộp nền trắng, dải tiêu đề nền Primary, đường kẻ trên hàng nút màu Border.
            BackColor = ThemeManager.Surface;
            pnlTieuDe.BackColor = ThemeManager.Primary;
            lblDuongKe.BackColor = ThemeManager.Border;
            picQR.BackColor = Color.White;

            lblSoTien.Font = ThemeManager.AmountFont;
            lblSoTien.ForeColor = ThemeManager.Primary;
            foreach (var lbl in new[] { lblNganHang, lblSoTaiKhoan, lblChuTaiKhoan, lblNoiDung })
            {
                lbl.Font = ThemeManager.BodyBoldFont;
                lbl.ForeColor = ThemeManager.TextMain;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            btnHuy.Focus();   // tránh bấm nhầm Enter xác nhận khi chưa kiểm tra tiền về
        }

        private void btnDaNhanTien_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Ảnh QR do form tự tạo: giải phóng khi đóng.
            if (picQR.Image != null)
            {
                picQR.Image.Dispose();
                picQR.Image = null;
            }
            base.OnFormClosed(e);
        }
    }
}
