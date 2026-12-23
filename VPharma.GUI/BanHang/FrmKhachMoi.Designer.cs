namespace VPharma.GUI.BanHang
{
    partial class FrmKhachMoi
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTieuDe;
        private VPharma.GUI.VChip lblTieuDe;
        private VPharma.GUI.VTitle lblHoTen;
        private VPharma.GUI.VInputPanel pnlHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private VPharma.GUI.VTitle lblSoDienThoai;
        private VPharma.GUI.VInputPanel pnlSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private VPharma.GUI.VTitle lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private VPharma.GUI.VTitle lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private VPharma.GUI.VTitle lblDiaChi;
        private VPharma.GUI.VInputPanel pnlDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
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
            this.lblHoTen = new VPharma.GUI.VTitle();
            this.pnlHoTen = new VPharma.GUI.VInputPanel();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new VPharma.GUI.VTitle();
            this.pnlSoDienThoai = new VPharma.GUI.VInputPanel();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new VPharma.GUI.VTitle();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblNgaySinh = new VPharma.GUI.VTitle();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblDiaChi = new VPharma.GUI.VTitle();
            this.pnlDiaChi = new VPharma.GUI.VInputPanel();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDuongKe = new System.Windows.Forms.Label();
            this.btnLuu = new VPharma.GUI.VButton();
            this.btnHuy = new VPharma.GUI.VButton();
            this.pnlTieuDe.SuspendLayout();
            this.pnlHoTen.SuspendLayout();
            this.pnlSoDienThoai.SuspendLayout();
            this.pnlDiaChi.SuspendLayout();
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
            this.lblTieuDe.Icon = VPharma.GUI.VIcon.NguoiDung;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Nen = VPharma.GUI.VNenChip.TrenNenToi;
            this.lblTieuDe.Size = new System.Drawing.Size(280, 56);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm khách hàng mới";
            //
            // lblHoTen
            //
            this.lblHoTen.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblHoTen.Location = new System.Drawing.Point(24, 76);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(180, 15);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên *";
            //
            // pnlHoTen
            //
            this.pnlHoTen.Controls.Add(this.txtHoTen);
            this.pnlHoTen.Location = new System.Drawing.Point(24, 96);
            this.pnlHoTen.Name = "pnlHoTen";
            this.pnlHoTen.Size = new System.Drawing.Size(372, 40);
            this.pnlHoTen.TabIndex = 2;
            //
            // txtHoTen
            //
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHoTen.Location = new System.Drawing.Point(12, 10);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(348, 18);
            this.txtHoTen.TabIndex = 0;
            //
            // lblSoDienThoai
            //
            this.lblSoDienThoai.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSoDienThoai.Location = new System.Drawing.Point(24, 152);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(180, 15);
            this.lblSoDienThoai.TabIndex = 3;
            this.lblSoDienThoai.Text = "Số điện thoại *";
            //
            // pnlSoDienThoai
            //
            this.pnlSoDienThoai.Controls.Add(this.txtSoDienThoai);
            this.pnlSoDienThoai.Icon = VPharma.GUI.VIcon.DienThoai;
            this.pnlSoDienThoai.Location = new System.Drawing.Point(24, 172);
            this.pnlSoDienThoai.Name = "pnlSoDienThoai";
            this.pnlSoDienThoai.Size = new System.Drawing.Size(372, 40);
            this.pnlSoDienThoai.TabIndex = 4;
            //
            // txtSoDienThoai
            //
            this.txtSoDienThoai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoDienThoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoDienThoai.Location = new System.Drawing.Point(40, 10);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(320, 18);
            this.txtSoDienThoai.TabIndex = 0;
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblGioiTinh.Location = new System.Drawing.Point(24, 228);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(120, 15);
            this.lblGioiTinh.TabIndex = 5;
            this.lblGioiTinh.Text = "Giới tính";
            //
            // cboGioiTinh
            //
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "(Không chọn)",
            "Nam",
            "Nữ"});
            this.cboGioiTinh.Location = new System.Drawing.Point(24, 248);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(172, 25);
            this.cboGioiTinh.TabIndex = 6;
            //
            // lblNgaySinh
            //
            this.lblNgaySinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgaySinh.Location = new System.Drawing.Point(224, 228);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(172, 15);
            this.lblNgaySinh.TabIndex = 7;
            this.lblNgaySinh.Text = "Ngày sinh (tích để nhập)";
            //
            // dtpNgaySinh
            //
            this.dtpNgaySinh.Checked = false;
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(224, 248);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(172, 25);
            this.dtpNgaySinh.TabIndex = 8;
            //
            // lblDiaChi
            //
            this.lblDiaChi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDiaChi.Location = new System.Drawing.Point(24, 292);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(180, 15);
            this.lblDiaChi.TabIndex = 9;
            this.lblDiaChi.Text = "Địa chỉ";
            //
            // pnlDiaChi
            //
            this.pnlDiaChi.Controls.Add(this.txtDiaChi);
            this.pnlDiaChi.Location = new System.Drawing.Point(24, 312);
            this.pnlDiaChi.Name = "pnlDiaChi";
            this.pnlDiaChi.Size = new System.Drawing.Size(372, 40);
            this.pnlDiaChi.TabIndex = 10;
            //
            // txtDiaChi
            //
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiaChi.Location = new System.Drawing.Point(12, 10);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(348, 18);
            this.txtDiaChi.TabIndex = 0;
            //
            // lblDuongKe
            //
            this.lblDuongKe.Location = new System.Drawing.Point(24, 372);
            this.lblDuongKe.Name = "lblDuongKe";
            this.lblDuongKe.Size = new System.Drawing.Size(372, 1);
            this.lblDuongKe.TabIndex = 11;
            //
            // btnLuu
            //
            this.btnLuu.Icon = VPharma.GUI.VIcon.DauTich;
            this.btnLuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuu.Location = new System.Drawing.Point(296, 388);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 40);
            this.btnLuu.TabIndex = 13;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(204, 388);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(80, 40);
            this.btnHuy.TabIndex = 12;
            this.btnHuy.Text = "Hủy";
            //
            // FrmKhachMoi
            //
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 452);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblDuongKe);
            this.Controls.Add(this.pnlDiaChi);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.lblNgaySinh);
            this.Controls.Add(this.cboGioiTinh);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.pnlSoDienThoai);
            this.Controls.Add(this.lblSoDienThoai);
            this.Controls.Add(this.pnlHoTen);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmKhachMoi";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Khách hàng mới";
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlHoTen.ResumeLayout(false);
            this.pnlHoTen.PerformLayout();
            this.pnlSoDienThoai.ResumeLayout(false);
            this.pnlSoDienThoai.PerformLayout();
            this.pnlDiaChi.ResumeLayout(false);
            this.pnlDiaChi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
