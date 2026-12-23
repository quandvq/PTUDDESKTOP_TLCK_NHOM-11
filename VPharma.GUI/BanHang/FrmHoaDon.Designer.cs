namespace VPharma.GUI.BanHang
{
    partial class FrmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFilter = new VPharma.GUI.VCard();
            this.tlpFilter = new System.Windows.Forms.TableLayoutPanel();
            this.lblTuNgay = new VPharma.GUI.VTitle();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new VPharma.GUI.VTitle();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblNhanVien = new VPharma.GUI.VTitle();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblSDT = new VPharma.GUI.VTitle();
            this.pnlSDT = new VPharma.GUI.VInputPanel();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new VPharma.GUI.VTitle();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTim = new VPharma.GUI.VButton();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.pnlDanhSach = new VPharma.GUI.VCard();
            this.tabMain = new VPharma.GUI.VPillTabs();
            this.tpHoaDon = new System.Windows.Forms.TabPage();
            this.dgvHoaDon = new VPharma.GUI.VGrid();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.dgvChiTiet = new VPharma.GUI.VGrid();
            this.pnlChiTietDau = new System.Windows.Forms.Panel();
            this.lblChiTietTitle = new VPharma.GUI.VTitle();
            this.btnInLai = new VPharma.GUI.VButton();
            this.btnGuiYeuCauHuy = new VPharma.GUI.VButton();
            this.tpYeuCauHuy = new System.Windows.Forms.TabPage();
            this.dgvYeuCauHuy = new VPharma.GUI.VGrid();
            this.pnlDuyetHuy = new System.Windows.Forms.Panel();
            this.btnDuyetHuy = new VPharma.GUI.VButton();
            this.pnlFilter.SuspendLayout();
            this.tlpFilter.SuspendLayout();
            this.pnlSDT.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tpHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlChiTietDau.SuspendLayout();
            this.tpYeuCauHuy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCauHuy)).BeginInit();
            this.pnlDuyetHuy.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.tlpFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1090, 96);
            this.pnlFilter.TabIndex = 0;
            //
            // tlpFilter
            //
            this.tlpFilter.ColumnCount = 6;
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpFilter.Controls.Add(this.lblTuNgay, 0, 0);
            this.tlpFilter.Controls.Add(this.dtpTuNgay, 0, 1);
            this.tlpFilter.Controls.Add(this.lblDenNgay, 1, 0);
            this.tlpFilter.Controls.Add(this.dtpDenNgay, 1, 1);
            this.tlpFilter.Controls.Add(this.lblNhanVien, 2, 0);
            this.tlpFilter.Controls.Add(this.cboNhanVien, 2, 1);
            this.tlpFilter.Controls.Add(this.lblSDT, 3, 0);
            this.tlpFilter.Controls.Add(this.pnlSDT, 3, 1);
            this.tlpFilter.Controls.Add(this.lblTrangThai, 4, 0);
            this.tlpFilter.Controls.Add(this.cboTrangThai, 4, 1);
            this.tlpFilter.Controls.Add(this.btnTim, 5, 1);
            this.tlpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilter.Location = new System.Drawing.Point(16, 16);
            this.tlpFilter.Name = "tlpFilter";
            this.tlpFilter.RowCount = 2;
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilter.Size = new System.Drawing.Size(1058, 64);
            this.tlpFilter.TabIndex = 0;
            //
            // lblTuNgay
            //
            this.lblTuNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTuNgay.Location = new System.Drawing.Point(3, 0);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(50, 15);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(3, 25);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(171, 25);
            this.dtpTuNgay.TabIndex = 1;
            //
            // lblDenNgay
            //
            this.lblDenNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDenNgay.Location = new System.Drawing.Point(186, 0);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 15);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày";
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(183, 25);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(171, 25);
            this.dtpDenNgay.TabIndex = 3;
            //
            // lblNhanVien
            //
            this.lblNhanVien.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNhanVien.Location = new System.Drawing.Point(366, 0);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(60, 15);
            this.lblNhanVien.TabIndex = 4;
            this.lblNhanVien.Text = "Nhân viên";
            //
            // cboNhanVien
            //
            this.cboNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Location = new System.Drawing.Point(366, 25);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(171, 25);
            this.cboNhanVien.TabIndex = 5;
            //
            // lblSDT
            //
            this.lblSDT.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSDT.Location = new System.Drawing.Point(549, 0);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(100, 15);
            this.lblSDT.TabIndex = 6;
            this.lblSDT.Text = "Khách hàng (SĐT)";
            //
            // pnlSDT
            //
            this.pnlSDT.Controls.Add(this.txtSDT);
            this.pnlSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSDT.Location = new System.Drawing.Point(549, 22);
            this.pnlSDT.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSDT.Name = "pnlSDT";
            this.pnlSDT.Size = new System.Drawing.Size(171, 42);
            this.pnlSDT.TabIndex = 7;
            //
            // txtSDT
            //
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDT.Location = new System.Drawing.Point(12, 10);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(147, 18);
            this.txtSDT.TabIndex = 0;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTrangThai.Location = new System.Drawing.Point(732, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(60, 15);
            this.lblTrangThai.TabIndex = 8;
            this.lblTrangThai.Text = "Trạng thái";
            //
            // cboTrangThai
            //
            this.cboTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Location = new System.Drawing.Point(732, 25);
            this.cboTrangThai.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(171, 25);
            this.cboTrangThai.TabIndex = 9;
            //
            // btnTim
            //
            this.btnTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTim.Icon = VPharma.GUI.VIcon.TimKiem;
            this.btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnTim.Location = new System.Drawing.Point(918, 22);
            this.btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(140, 40);
            this.btnTim.TabIndex = 10;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            //
            // pnlKhoangCach
            //
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Location = new System.Drawing.Point(0, 96);
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach.TabIndex = 2;
            //
            // pnlDanhSach
            //
            this.pnlDanhSach.Controls.Add(this.tabMain);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 108);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1090, 542);
            this.pnlDanhSach.TabIndex = 1;
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tpHoaDon);
            this.tabMain.Controls.Add(this.tpYeuCauHuy);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(16, 16);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1058, 510);
            this.tabMain.TabIndex = 0;
            //
            // tpHoaDon
            //
            this.tpHoaDon.Controls.Add(this.dgvHoaDon);
            this.tpHoaDon.Controls.Add(this.pnlChiTiet);
            this.tpHoaDon.Location = new System.Drawing.Point(0, 48);
            this.tpHoaDon.Name = "tpHoaDon";
            this.tpHoaDon.Size = new System.Drawing.Size(1058, 462);
            this.tpHoaDon.TabIndex = 0;
            this.tpHoaDon.Text = "Hóa đơn";
            //
            // dgvHoaDon
            //
            this.dgvHoaDon.CotTien = "TongThanhToan";
            this.dgvHoaDon.CotTrangThai = "TrangThai";
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.Location = new System.Drawing.Point(0, 0);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.Size = new System.Drawing.Size(1058, 222);
            this.dgvHoaDon.TabIndex = 0;
            this.dgvHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.Controls.Add(this.dgvChiTiet);
            this.pnlChiTiet.Controls.Add(this.pnlChiTietDau);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 222);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlChiTiet.Size = new System.Drawing.Size(1058, 240);
            this.pnlChiTiet.TabIndex = 1;
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.CotTien = "DonGia,TienGiam,ThanhTien";
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(0, 64);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.Size = new System.Drawing.Size(1058, 176);
            this.dgvChiTiet.TabIndex = 1;
            //
            // pnlChiTietDau
            //
            this.pnlChiTietDau.Controls.Add(this.lblChiTietTitle);
            this.pnlChiTietDau.Controls.Add(this.btnInLai);
            this.pnlChiTietDau.Controls.Add(this.btnGuiYeuCauHuy);
            this.pnlChiTietDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChiTietDau.Location = new System.Drawing.Point(0, 12);
            this.pnlChiTietDau.Name = "pnlChiTietDau";
            this.pnlChiTietDau.Size = new System.Drawing.Size(1058, 52);
            this.pnlChiTietDau.TabIndex = 0;
            //
            // lblChiTietTitle
            //
            this.lblChiTietTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblChiTietTitle.Location = new System.Drawing.Point(0, 12);
            this.lblChiTietTitle.Name = "lblChiTietTitle";
            this.lblChiTietTitle.Size = new System.Drawing.Size(200, 20);
            this.lblChiTietTitle.TabIndex = 0;
            this.lblChiTietTitle.Text = "Chi tiết hóa đơn (chưa chọn)";
            //
            // btnInLai
            //
            this.btnInLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInLai.Icon = VPharma.GUI.VIcon.In;
            this.btnInLai.Location = new System.Drawing.Point(744, 0);
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Size = new System.Drawing.Size(150, 40);
            this.btnInLai.TabIndex = 1;
            this.btnInLai.Text = "In lại hóa đơn";
            this.btnInLai.Click += new System.EventHandler(this.btnInLai_Click);
            //
            // btnGuiYeuCauHuy
            //
            this.btnGuiYeuCauHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuiYeuCauHuy.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnGuiYeuCauHuy.Location = new System.Drawing.Point(906, 0);
            this.btnGuiYeuCauHuy.Name = "btnGuiYeuCauHuy";
            this.btnGuiYeuCauHuy.Size = new System.Drawing.Size(152, 40);
            this.btnGuiYeuCauHuy.TabIndex = 2;
            this.btnGuiYeuCauHuy.Text = "Gửi yêu cầu hủy";
            this.btnGuiYeuCauHuy.Click += new System.EventHandler(this.btnGuiYeuCauHuy_Click);
            //
            // tpYeuCauHuy
            //
            this.tpYeuCauHuy.Controls.Add(this.dgvYeuCauHuy);
            this.tpYeuCauHuy.Controls.Add(this.pnlDuyetHuy);
            this.tpYeuCauHuy.Location = new System.Drawing.Point(0, 48);
            this.tpYeuCauHuy.Name = "tpYeuCauHuy";
            this.tpYeuCauHuy.Size = new System.Drawing.Size(1058, 462);
            this.tpYeuCauHuy.TabIndex = 1;
            this.tpYeuCauHuy.Text = "Yêu cầu hủy (0 chờ duyệt)";
            //
            // dgvYeuCauHuy
            //
            this.dgvYeuCauHuy.CotTien = "TongThanhToan";
            this.dgvYeuCauHuy.CotTrangThai = "TrangThai";
            this.dgvYeuCauHuy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvYeuCauHuy.Location = new System.Drawing.Point(0, 0);
            this.dgvYeuCauHuy.Name = "dgvYeuCauHuy";
            this.dgvYeuCauHuy.ReadOnly = true;
            this.dgvYeuCauHuy.Size = new System.Drawing.Size(1058, 410);
            this.dgvYeuCauHuy.TabIndex = 0;
            this.dgvYeuCauHuy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYeuCauHuy_CellClick);
            //
            // pnlDuyetHuy
            //
            this.pnlDuyetHuy.Controls.Add(this.btnDuyetHuy);
            this.pnlDuyetHuy.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuyetHuy.Location = new System.Drawing.Point(0, 410);
            this.pnlDuyetHuy.Name = "pnlDuyetHuy";
            this.pnlDuyetHuy.Size = new System.Drawing.Size(1058, 52);
            this.pnlDuyetHuy.TabIndex = 1;
            //
            // btnDuyetHuy
            //
            this.btnDuyetHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDuyetHuy.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnDuyetHuy.Location = new System.Drawing.Point(878, 12);
            this.btnDuyetHuy.Name = "btnDuyetHuy";
            this.btnDuyetHuy.Size = new System.Drawing.Size(180, 40);
            this.btnDuyetHuy.TabIndex = 0;
            this.btnDuyetHuy.Text = "Duyệt hủy hóa đơn";
            this.btnDuyetHuy.Click += new System.EventHandler(this.btnDuyetHuy_Click);
            //
            // FrmHoaDon
            //
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlKhoangCach);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu hóa đơn - V-Pharma";
            this.Load += new System.EventHandler(this.FrmHoaDon_Load);
            this.pnlFilter.ResumeLayout(false);
            this.tlpFilter.ResumeLayout(false);
            this.pnlSDT.ResumeLayout(false);
            this.pnlSDT.PerformLayout();
            this.pnlDanhSach.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tpHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlChiTietDau.ResumeLayout(false);
            this.tpYeuCauHuy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCauHuy)).EndInit();
            this.pnlDuyetHuy.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private VPharma.GUI.VCard pnlFilter;
        private System.Windows.Forms.TableLayoutPanel tlpFilter;
        private VPharma.GUI.VTitle lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private VPharma.GUI.VTitle lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private VPharma.GUI.VTitle lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private VPharma.GUI.VTitle lblSDT;
        private VPharma.GUI.VInputPanel pnlSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private VPharma.GUI.VTitle lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private VPharma.GUI.VButton btnTim;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private VPharma.GUI.VCard pnlDanhSach;
        private VPharma.GUI.VPillTabs tabMain;
        private System.Windows.Forms.TabPage tpHoaDon;
        private VPharma.GUI.VGrid dgvHoaDon;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Panel pnlChiTietDau;
        private VPharma.GUI.VTitle lblChiTietTitle;
        private VPharma.GUI.VGrid dgvChiTiet;
        private VPharma.GUI.VButton btnInLai;
        private VPharma.GUI.VButton btnGuiYeuCauHuy;
        private System.Windows.Forms.TabPage tpYeuCauHuy;
        private VPharma.GUI.VGrid dgvYeuCauHuy;
        private System.Windows.Forms.Panel pnlDuyetHuy;
        private VPharma.GUI.VButton btnDuyetHuy;
    }
}
