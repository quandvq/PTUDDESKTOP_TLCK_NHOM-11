namespace VPharma.GUI.BanHang
{
    partial class FrmQRChuyenKhoan
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTieuDe;
        private VPharma.GUI.VChip lblTieuDe;
        private System.Windows.Forms.PictureBox picQR;
        private VPharma.GUI.VTitle lblSoTienTieuDe;
        private System.Windows.Forms.Label lblSoTien;
        private VPharma.GUI.VTitle lblNganHangTieuDe;
        private System.Windows.Forms.Label lblNganHang;
        private VPharma.GUI.VTitle lblSoTaiKhoanTieuDe;
        private System.Windows.Forms.Label lblSoTaiKhoan;
        private VPharma.GUI.VTitle lblChuTaiKhoanTieuDe;
        private System.Windows.Forms.Label lblChuTaiKhoan;
        private VPharma.GUI.VTitle lblNoiDungTieuDe;
        private System.Windows.Forms.Label lblNoiDung;
        private VPharma.GUI.VInfoBox boxHuongDan;
        private System.Windows.Forms.Label lblDuongKe;
        private VPharma.GUI.VButton btnDaNhanTien;
        private VPharma.GUI.VButton btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new VPharma.GUI.VChip();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.lblSoTienTieuDe = new VPharma.GUI.VTitle();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.lblNganHangTieuDe = new VPharma.GUI.VTitle();
            this.lblNganHang = new System.Windows.Forms.Label();
            this.lblSoTaiKhoanTieuDe = new VPharma.GUI.VTitle();
            this.lblSoTaiKhoan = new System.Windows.Forms.Label();
            this.lblChuTaiKhoanTieuDe = new VPharma.GUI.VTitle();
            this.lblChuTaiKhoan = new System.Windows.Forms.Label();
            this.lblNoiDungTieuDe = new VPharma.GUI.VTitle();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.boxHuongDan = new VPharma.GUI.VInfoBox();
            this.lblDuongKe = new System.Windows.Forms.Label();
            this.btnDaNhanTien = new VPharma.GUI.VButton();
            this.btnHuy = new VPharma.GUI.VButton();
            this.pnlTieuDe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.pnlTieuDe.Size = new System.Drawing.Size(420, 56);
            this.pnlTieuDe.TabIndex = 0;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTieuDe.Icon = VPharma.GUI.VIcon.Tien;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Nen = VPharma.GUI.VNenChip.TrenNenToi;
            this.lblTieuDe.Size = new System.Drawing.Size(300, 56);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thanh toán chuyển khoản";
            //
            // picQR
            //
            this.picQR.Location = new System.Drawing.Point(80, 68);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(260, 260);
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQR.TabIndex = 1;
            this.picQR.TabStop = false;
            //
            // lblSoTienTieuDe
            //
            this.lblSoTienTieuDe.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSoTienTieuDe.Location = new System.Drawing.Point(24, 338);
            this.lblSoTienTieuDe.Name = "lblSoTienTieuDe";
            this.lblSoTienTieuDe.Size = new System.Drawing.Size(120, 15);
            this.lblSoTienTieuDe.TabIndex = 2;
            this.lblSoTienTieuDe.Text = "Số tiền";
            //
            // lblSoTien
            //
            this.lblSoTien.Location = new System.Drawing.Point(24, 356);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Size = new System.Drawing.Size(372, 34);
            this.lblSoTien.TabIndex = 3;
            this.lblSoTien.Text = "0 ₫";
            this.lblSoTien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNganHangTieuDe
            //
            this.lblNganHangTieuDe.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNganHangTieuDe.Location = new System.Drawing.Point(24, 402);
            this.lblNganHangTieuDe.Name = "lblNganHangTieuDe";
            this.lblNganHangTieuDe.Size = new System.Drawing.Size(110, 15);
            this.lblNganHangTieuDe.TabIndex = 4;
            this.lblNganHangTieuDe.Text = "Ngân hàng";
            //
            // lblNganHang
            //
            this.lblNganHang.Location = new System.Drawing.Point(140, 398);
            this.lblNganHang.Name = "lblNganHang";
            this.lblNganHang.Size = new System.Drawing.Size(256, 22);
            this.lblNganHang.TabIndex = 5;
            this.lblNganHang.Text = "—";
            this.lblNganHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSoTaiKhoanTieuDe
            //
            this.lblSoTaiKhoanTieuDe.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSoTaiKhoanTieuDe.Location = new System.Drawing.Point(24, 430);
            this.lblSoTaiKhoanTieuDe.Name = "lblSoTaiKhoanTieuDe";
            this.lblSoTaiKhoanTieuDe.Size = new System.Drawing.Size(110, 15);
            this.lblSoTaiKhoanTieuDe.TabIndex = 6;
            this.lblSoTaiKhoanTieuDe.Text = "Số tài khoản";
            //
            // lblSoTaiKhoan
            //
            this.lblSoTaiKhoan.Location = new System.Drawing.Point(140, 426);
            this.lblSoTaiKhoan.Name = "lblSoTaiKhoan";
            this.lblSoTaiKhoan.Size = new System.Drawing.Size(256, 22);
            this.lblSoTaiKhoan.TabIndex = 7;
            this.lblSoTaiKhoan.Text = "—";
            this.lblSoTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblChuTaiKhoanTieuDe
            //
            this.lblChuTaiKhoanTieuDe.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblChuTaiKhoanTieuDe.Location = new System.Drawing.Point(24, 458);
            this.lblChuTaiKhoanTieuDe.Name = "lblChuTaiKhoanTieuDe";
            this.lblChuTaiKhoanTieuDe.Size = new System.Drawing.Size(110, 15);
            this.lblChuTaiKhoanTieuDe.TabIndex = 8;
            this.lblChuTaiKhoanTieuDe.Text = "Chủ tài khoản";
            //
            // lblChuTaiKhoan
            //
            this.lblChuTaiKhoan.Location = new System.Drawing.Point(140, 454);
            this.lblChuTaiKhoan.Name = "lblChuTaiKhoan";
            this.lblChuTaiKhoan.Size = new System.Drawing.Size(256, 22);
            this.lblChuTaiKhoan.TabIndex = 9;
            this.lblChuTaiKhoan.Text = "—";
            this.lblChuTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblNoiDungTieuDe
            //
            this.lblNoiDungTieuDe.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNoiDungTieuDe.Location = new System.Drawing.Point(24, 486);
            this.lblNoiDungTieuDe.Name = "lblNoiDungTieuDe";
            this.lblNoiDungTieuDe.Size = new System.Drawing.Size(110, 15);
            this.lblNoiDungTieuDe.TabIndex = 10;
            this.lblNoiDungTieuDe.Text = "Nội dung";
            //
            // lblNoiDung
            //
            this.lblNoiDung.Location = new System.Drawing.Point(140, 482);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(256, 22);
            this.lblNoiDung.TabIndex = 11;
            this.lblNoiDung.Text = "—";
            this.lblNoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // boxHuongDan
            //
            this.boxHuongDan.Loai = VPharma.GUI.VLoaiInfo.ThongTin;
            this.boxHuongDan.Location = new System.Drawing.Point(24, 516);
            this.boxHuongDan.Name = "boxHuongDan";
            this.boxHuongDan.NoiDung = "Khách quét mã bằng app ngân hàng. Kiểm tra đã nhận đủ tiền rồi mới bấm \"Đã nhận tiền\".";
            this.boxHuongDan.Size = new System.Drawing.Size(372, 56);
            this.boxHuongDan.TabIndex = 12;
            //
            // lblDuongKe
            //
            this.lblDuongKe.Location = new System.Drawing.Point(24, 588);
            this.lblDuongKe.Name = "lblDuongKe";
            this.lblDuongKe.Size = new System.Drawing.Size(372, 1);
            this.lblDuongKe.TabIndex = 13;
            //
            // btnDaNhanTien
            //
            this.btnDaNhanTien.Icon = VPharma.GUI.VIcon.DauTich;
            this.btnDaNhanTien.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnDaNhanTien.Location = new System.Drawing.Point(240, 604);
            this.btnDaNhanTien.Name = "btnDaNhanTien";
            this.btnDaNhanTien.Size = new System.Drawing.Size(156, 40);
            this.btnDaNhanTien.TabIndex = 15;
            this.btnDaNhanTien.Text = "Đã nhận tiền";
            this.btnDaNhanTien.Click += new System.EventHandler(this.btnDaNhanTien_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(148, 604);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(80, 40);
            this.btnHuy.TabIndex = 14;
            this.btnHuy.Text = "Hủy";
            //
            // FrmQRChuyenKhoan
            //
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 668);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnDaNhanTien);
            this.Controls.Add(this.lblDuongKe);
            this.Controls.Add(this.boxHuongDan);
            this.Controls.Add(this.lblNoiDung);
            this.Controls.Add(this.lblNoiDungTieuDe);
            this.Controls.Add(this.lblChuTaiKhoan);
            this.Controls.Add(this.lblChuTaiKhoanTieuDe);
            this.Controls.Add(this.lblSoTaiKhoan);
            this.Controls.Add(this.lblSoTaiKhoanTieuDe);
            this.Controls.Add(this.lblNganHang);
            this.Controls.Add(this.lblNganHangTieuDe);
            this.Controls.Add(this.lblSoTien);
            this.Controls.Add(this.lblSoTienTieuDe);
            this.Controls.Add(this.picQR);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmQRChuyenKhoan";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán chuyển khoản";
            this.pnlTieuDe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
