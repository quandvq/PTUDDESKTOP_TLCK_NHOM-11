namespace VPharma.GUI.HeThong
{
    partial class FrmDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTieuDe;
        private VPharma.GUI.VChip lblTieuDe;
        private VPharma.GUI.VTitle lblMatKhauHienTai;
        private VPharma.GUI.VInputPanel pnlMatKhauHienTai;
        private System.Windows.Forms.TextBox txtMatKhauHienTai;
        private VPharma.GUI.VTitle lblMatKhauMoi;
        private VPharma.GUI.VInputPanel pnlMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private VPharma.GUI.VTitle lblNhapLaiMatKhauMoi;
        private VPharma.GUI.VInputPanel pnlNhapLaiMatKhauMoi;
        private System.Windows.Forms.TextBox txtNhapLaiMatKhauMoi;
        private System.Windows.Forms.Label lblDuongKe;
        private VPharma.GUI.VButton btnLuu;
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
            this.lblMatKhauHienTai = new VPharma.GUI.VTitle();
            this.pnlMatKhauHienTai = new VPharma.GUI.VInputPanel();
            this.txtMatKhauHienTai = new System.Windows.Forms.TextBox();
            this.lblMatKhauMoi = new VPharma.GUI.VTitle();
            this.pnlMatKhauMoi = new VPharma.GUI.VInputPanel();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblNhapLaiMatKhauMoi = new VPharma.GUI.VTitle();
            this.pnlNhapLaiMatKhauMoi = new VPharma.GUI.VInputPanel();
            this.txtNhapLaiMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblDuongKe = new System.Windows.Forms.Label();
            this.btnLuu = new VPharma.GUI.VButton();
            this.btnHuy = new VPharma.GUI.VButton();
            this.pnlTieuDe.SuspendLayout();
            this.pnlMatKhauHienTai.SuspendLayout();
            this.pnlMatKhauMoi.SuspendLayout();
            this.pnlNhapLaiMatKhauMoi.SuspendLayout();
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
            this.lblTieuDe.Icon = VPharma.GUI.VIcon.ChiaKhoa;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Nen = VPharma.GUI.VNenChip.TrenNenToi;
            this.lblTieuDe.Size = new System.Drawing.Size(240, 56);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đổi mật khẩu";
            //
            // lblMatKhauHienTai
            //
            this.lblMatKhauHienTai.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblMatKhauHienTai.Location = new System.Drawing.Point(24, 76);
            this.lblMatKhauHienTai.Name = "lblMatKhauHienTai";
            this.lblMatKhauHienTai.Size = new System.Drawing.Size(103, 15);
            this.lblMatKhauHienTai.TabIndex = 1;
            this.lblMatKhauHienTai.Text = "Mật khẩu hiện tại";
            //
            // pnlMatKhauHienTai
            //
            this.pnlMatKhauHienTai.Controls.Add(this.txtMatKhauHienTai);
            this.pnlMatKhauHienTai.Location = new System.Drawing.Point(24, 96);
            this.pnlMatKhauHienTai.Name = "pnlMatKhauHienTai";
            this.pnlMatKhauHienTai.Size = new System.Drawing.Size(372, 40);
            this.pnlMatKhauHienTai.TabIndex = 2;
            //
            // txtMatKhauHienTai
            //
            this.txtMatKhauHienTai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhauHienTai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhauHienTai.Location = new System.Drawing.Point(12, 10);
            this.txtMatKhauHienTai.MaxLength = 100;
            this.txtMatKhauHienTai.Name = "txtMatKhauHienTai";
            this.txtMatKhauHienTai.Size = new System.Drawing.Size(348, 18);
            this.txtMatKhauHienTai.TabIndex = 0;
            this.txtMatKhauHienTai.UseSystemPasswordChar = true;
            //
            // lblMatKhauMoi
            //
            this.lblMatKhauMoi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblMatKhauMoi.Location = new System.Drawing.Point(24, 152);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(180, 15);
            this.lblMatKhauMoi.TabIndex = 3;
            this.lblMatKhauMoi.Text = "Mật khẩu mới (tối thiểu 6 ký tự)";
            //
            // pnlMatKhauMoi
            //
            this.pnlMatKhauMoi.Controls.Add(this.txtMatKhauMoi);
            this.pnlMatKhauMoi.Location = new System.Drawing.Point(24, 172);
            this.pnlMatKhauMoi.Name = "pnlMatKhauMoi";
            this.pnlMatKhauMoi.Size = new System.Drawing.Size(372, 40);
            this.pnlMatKhauMoi.TabIndex = 4;
            //
            // txtMatKhauMoi
            //
            this.txtMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhauMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhauMoi.Location = new System.Drawing.Point(12, 10);
            this.txtMatKhauMoi.MaxLength = 100;
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(348, 18);
            this.txtMatKhauMoi.TabIndex = 0;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            //
            // lblNhapLaiMatKhauMoi
            //
            this.lblNhapLaiMatKhauMoi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNhapLaiMatKhauMoi.Location = new System.Drawing.Point(24, 228);
            this.lblNhapLaiMatKhauMoi.Name = "lblNhapLaiMatKhauMoi";
            this.lblNhapLaiMatKhauMoi.Size = new System.Drawing.Size(130, 15);
            this.lblNhapLaiMatKhauMoi.TabIndex = 5;
            this.lblNhapLaiMatKhauMoi.Text = "Nhập lại mật khẩu mới";
            //
            // pnlNhapLaiMatKhauMoi
            //
            this.pnlNhapLaiMatKhauMoi.Controls.Add(this.txtNhapLaiMatKhauMoi);
            this.pnlNhapLaiMatKhauMoi.Location = new System.Drawing.Point(24, 248);
            this.pnlNhapLaiMatKhauMoi.Name = "pnlNhapLaiMatKhauMoi";
            this.pnlNhapLaiMatKhauMoi.Size = new System.Drawing.Size(372, 40);
            this.pnlNhapLaiMatKhauMoi.TabIndex = 6;
            //
            // txtNhapLaiMatKhauMoi
            //
            this.txtNhapLaiMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNhapLaiMatKhauMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNhapLaiMatKhauMoi.Location = new System.Drawing.Point(12, 10);
            this.txtNhapLaiMatKhauMoi.MaxLength = 100;
            this.txtNhapLaiMatKhauMoi.Name = "txtNhapLaiMatKhauMoi";
            this.txtNhapLaiMatKhauMoi.Size = new System.Drawing.Size(348, 18);
            this.txtNhapLaiMatKhauMoi.TabIndex = 0;
            this.txtNhapLaiMatKhauMoi.UseSystemPasswordChar = true;
            //
            // lblDuongKe
            //
            this.lblDuongKe.Location = new System.Drawing.Point(24, 308);
            this.lblDuongKe.Name = "lblDuongKe";
            this.lblDuongKe.Size = new System.Drawing.Size(372, 1);
            this.lblDuongKe.TabIndex = 7;
            //
            // btnLuu
            //
            this.btnLuu.Icon = VPharma.GUI.VIcon.DauTich;
            this.btnLuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuu.Location = new System.Drawing.Point(296, 324);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 40);
            this.btnLuu.TabIndex = 9;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(204, 324);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(80, 40);
            this.btnHuy.TabIndex = 8;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // FrmDoiMatKhau
            //
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 388);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblDuongKe);
            this.Controls.Add(this.pnlNhapLaiMatKhauMoi);
            this.Controls.Add(this.lblNhapLaiMatKhauMoi);
            this.Controls.Add(this.pnlMatKhauMoi);
            this.Controls.Add(this.lblMatKhauMoi);
            this.Controls.Add(this.pnlMatKhauHienTai);
            this.Controls.Add(this.lblMatKhauHienTai);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDoiMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đổi mật khẩu";
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlMatKhauHienTai.ResumeLayout(false);
            this.pnlMatKhauHienTai.PerformLayout();
            this.pnlMatKhauMoi.ResumeLayout(false);
            this.pnlMatKhauMoi.PerformLayout();
            this.pnlNhapLaiMatKhauMoi.ResumeLayout(false);
            this.pnlNhapLaiMatKhauMoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
