namespace VPharma.GUI.HeThong
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlKhungDangNhap;
        private VPharma.GUI.VSidebar pnlBieuTuong;
        private VPharma.GUI.VLogo lblChuV;
        private System.Windows.Forms.Label lblTenThuongHieu;
        private System.Windows.Forms.Label lblMoTaHeThong;
        private VPharma.GUI.VTitle lblTenDangNhap;
        private VPharma.GUI.VInputPanel pnlTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private VPharma.GUI.VTitle lblMatKhau;
        private VPharma.GUI.VInputPanel pnlMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private VPharma.GUI.VInfoBox pnlThongBaoLoi;
        private VPharma.GUI.VButton btnDangNhap;
        private VPharma.GUI.VButton btnThoat;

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
            this.pnlKhungDangNhap = new System.Windows.Forms.Panel();
            this.btnThoat = new VPharma.GUI.VButton();
            this.btnDangNhap = new VPharma.GUI.VButton();
            this.pnlThongBaoLoi = new VPharma.GUI.VInfoBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.pnlMatKhau = new VPharma.GUI.VInputPanel();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new VPharma.GUI.VTitle();
            this.pnlTenDangNhap = new VPharma.GUI.VInputPanel();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new VPharma.GUI.VTitle();
            this.pnlBieuTuong = new VPharma.GUI.VSidebar();
            this.lblChuV = new VPharma.GUI.VLogo();
            this.lblTenThuongHieu = new System.Windows.Forms.Label();
            this.lblMoTaHeThong = new System.Windows.Forms.Label();
            this.pnlKhungDangNhap.SuspendLayout();
            this.pnlMatKhau.SuspendLayout();
            this.pnlTenDangNhap.SuspendLayout();
            this.pnlBieuTuong.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlKhungDangNhap
            //
            this.pnlKhungDangNhap.Controls.Add(this.btnThoat);
            this.pnlKhungDangNhap.Controls.Add(this.btnDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.pnlThongBaoLoi);
            this.pnlKhungDangNhap.Controls.Add(this.chkHienMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.pnlMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.lblMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.pnlTenDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.lblTenDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.pnlBieuTuong);
            this.pnlKhungDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhungDangNhap.Location = new System.Drawing.Point(0, 0);
            this.pnlKhungDangNhap.Name = "pnlKhungDangNhap";
            this.pnlKhungDangNhap.Size = new System.Drawing.Size(440, 489);
            this.pnlKhungDangNhap.TabIndex = 0;
            //
            // btnThoat
            //
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.Location = new System.Drawing.Point(300, 404);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(112, 44);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát (Esc)";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // btnDangNhap
            //
            this.btnDangNhap.Icon = VPharma.GUI.VIcon.DangNhap;
            this.btnDangNhap.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnDangNhap.Location = new System.Drawing.Point(28, 404);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(260, 44);
            this.btnDangNhap.TabIndex = 5;
            this.btnDangNhap.Text = "Đăng nhập (Enter)";
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            //
            // pnlThongBaoLoi
            //
            this.pnlThongBaoLoi.Loai = VPharma.GUI.VLoaiInfo.Loi;
            this.pnlThongBaoLoi.Location = new System.Drawing.Point(28, 306);
            this.pnlThongBaoLoi.Name = "pnlThongBaoLoi";
            this.pnlThongBaoLoi.Size = new System.Drawing.Size(384, 56);
            this.pnlThongBaoLoi.TabIndex = 7;
            this.pnlThongBaoLoi.Visible = false;
            //
            // chkHienMatKhau
            //
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhau.Location = new System.Drawing.Point(28, 266);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(117, 23);
            this.chkHienMatKhau.TabIndex = 4;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            //
            // pnlMatKhau
            //
            this.pnlMatKhau.Controls.Add(this.txtMatKhau);
            this.pnlMatKhau.Icon = VPharma.GUI.VIcon.Khoa;
            this.pnlMatKhau.Location = new System.Drawing.Point(28, 210);
            this.pnlMatKhau.Name = "pnlMatKhau";
            this.pnlMatKhau.Size = new System.Drawing.Size(384, 44);
            this.pnlMatKhau.TabIndex = 3;
            //
            // txtMatKhau
            //
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhau.Location = new System.Drawing.Point(40, 12);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(332, 18);
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.TextChanged += new System.EventHandler(this.oNhapLieu_TextChanged);
            //
            // lblMatKhau
            //
            this.lblMatKhau.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblMatKhau.Location = new System.Drawing.Point(28, 188);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(59, 15);
            this.lblMatKhau.TabIndex = 2;
            this.lblMatKhau.Text = "Mật khẩu";
            //
            // pnlTenDangNhap
            //
            this.pnlTenDangNhap.Controls.Add(this.txtTenDangNhap);
            this.pnlTenDangNhap.Icon = VPharma.GUI.VIcon.NguoiDung;
            this.pnlTenDangNhap.Location = new System.Drawing.Point(28, 124);
            this.pnlTenDangNhap.Name = "pnlTenDangNhap";
            this.pnlTenDangNhap.Size = new System.Drawing.Size(384, 44);
            this.pnlTenDangNhap.TabIndex = 1;
            //
            // txtTenDangNhap
            //
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenDangNhap.Location = new System.Drawing.Point(40, 12);
            this.txtTenDangNhap.MaxLength = 50;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(332, 18);
            this.txtTenDangNhap.TabIndex = 0;
            this.txtTenDangNhap.TextChanged += new System.EventHandler(this.oNhapLieu_TextChanged);
            //
            // lblTenDangNhap
            //
            this.lblTenDangNhap.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenDangNhap.Location = new System.Drawing.Point(28, 102);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(88, 15);
            this.lblTenDangNhap.TabIndex = 0;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            //
            // pnlBieuTuong
            //
            this.pnlBieuTuong.Controls.Add(this.lblChuV);
            this.pnlBieuTuong.Controls.Add(this.lblTenThuongHieu);
            this.pnlBieuTuong.Controls.Add(this.lblMoTaHeThong);
            this.pnlBieuTuong.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBieuTuong.Location = new System.Drawing.Point(0, 0);
            this.pnlBieuTuong.Name = "pnlBieuTuong";
            this.pnlBieuTuong.Size = new System.Drawing.Size(440, 64);
            this.pnlBieuTuong.TabIndex = 8;
            //
            // lblChuV
            //
            this.lblChuV.Location = new System.Drawing.Point(28, 12);
            this.lblChuV.Name = "lblChuV";
            this.lblChuV.TabIndex = 0;
            //
            // lblTenThuongHieu
            //
            this.lblTenThuongHieu.AutoSize = true;
            this.lblTenThuongHieu.BackColor = System.Drawing.Color.Transparent;
            this.lblTenThuongHieu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTenThuongHieu.Location = new System.Drawing.Point(78, 8);
            this.lblTenThuongHieu.Name = "lblTenThuongHieu";
            this.lblTenThuongHieu.Size = new System.Drawing.Size(107, 25);
            this.lblTenThuongHieu.TabIndex = 1;
            this.lblTenThuongHieu.Text = "V-PHARMA";
            //
            // lblMoTaHeThong
            //
            this.lblMoTaHeThong.AutoSize = true;
            this.lblMoTaHeThong.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTaHeThong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMoTaHeThong.Location = new System.Drawing.Point(80, 36);
            this.lblMoTaHeThong.Name = "lblMoTaHeThong";
            this.lblMoTaHeThong.Size = new System.Drawing.Size(158, 15);
            this.lblMoTaHeThong.TabIndex = 2;
            this.lblMoTaHeThong.Text = "Hệ thống quản lý nhà thuốc";
            //
            // FrmDangNhap
            //
            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(440, 489);
            this.Controls.Add(this.pnlKhungDangNhap);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập – V-Pharma";
            this.Resize += new System.EventHandler(this.FrmDangNhap_Resize);
            this.pnlKhungDangNhap.ResumeLayout(false);
            this.pnlKhungDangNhap.PerformLayout();
            this.pnlMatKhau.ResumeLayout(false);
            this.pnlMatKhau.PerformLayout();
            this.pnlTenDangNhap.ResumeLayout(false);
            this.pnlTenDangNhap.PerformLayout();
            this.pnlBieuTuong.ResumeLayout(false);
            this.pnlBieuTuong.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
