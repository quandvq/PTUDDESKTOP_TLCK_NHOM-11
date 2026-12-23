namespace VPharma.GUI.KhuyenMai
{
    partial class FrmKhuyenMai
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabMain = new VPharma.GUI.VPillTabs();
            this.tpKhuyenMai = new System.Windows.Forms.TabPage();
            this.tlpKhuyenMai = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDsKhuyenMai = new VPharma.GUI.VCard();
            this.dgvKhuyenMai = new VPharma.GUI.VGrid();
            this.pnlChiTiet = new VPharma.GUI.VCard();
            this.tlpChiTiet = new System.Windows.Forms.TableLayoutPanel();
            this.lbl1 = new VPharma.GUI.VTitle();
            this.pnlTenKM = new VPharma.GUI.VInputPanel();
            this.txtTenKM = new System.Windows.Forms.TextBox();
            this.lbl2 = new VPharma.GUI.VTitle();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lbl3 = new VPharma.GUI.VTitle();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.lbl4 = new VPharma.GUI.VTitle();
            this.pnlGiaTri = new VPharma.GUI.VInputPanel();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.lbl5 = new VPharma.GUI.VTitle();
            this.pnlGiamToiDa = new VPharma.GUI.VInputPanel();
            this.txtGiamToiDa = new System.Windows.Forms.TextBox();
            this.lbl6 = new VPharma.GUI.VTitle();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lbl7 = new VPharma.GUI.VTitle();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.chkDangBat = new System.Windows.Forms.CheckBox();
            this.lblSanPhamApDung = new VPharma.GUI.VTitle();
            this.lstSanPhamApDung = new System.Windows.Forms.ListBox();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBatTat = new VPharma.GUI.VButton();
            this.btnLuu = new VPharma.GUI.VButton();
            this.btnThem = new VPharma.GUI.VButton();
            this.tpVoucher = new System.Windows.Forms.TabPage();
            this.pnlDsVoucher = new VPharma.GUI.VCard();
            this.dgvVoucher = new VPharma.GUI.VGrid();
            this.tabMain.SuspendLayout();
            this.tpKhuyenMai.SuspendLayout();
            this.tlpKhuyenMai.SuspendLayout();
            this.pnlDsKhuyenMai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            this.tlpChiTiet.SuspendLayout();
            this.pnlTenKM.SuspendLayout();
            this.pnlGiaTri.SuspendLayout();
            this.pnlGiamToiDa.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.tpVoucher.SuspendLayout();
            this.pnlDsVoucher.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVoucher)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tpKhuyenMai);
            this.tabMain.Controls.Add(this.tpVoucher);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1090, 650);
            this.tabMain.TabIndex = 0;
            // 
            // tpKhuyenMai
            // 
            this.tpKhuyenMai.Controls.Add(this.tlpKhuyenMai);
            this.tpKhuyenMai.Location = new System.Drawing.Point(0, 48);
            this.tpKhuyenMai.Name = "tpKhuyenMai";
            this.tpKhuyenMai.Size = new System.Drawing.Size(1090, 602);
            this.tpKhuyenMai.TabIndex = 0;
            this.tpKhuyenMai.Text = "Chương trình khuyến mãi";
            // 
            // tlpKhuyenMai
            // 
            this.tlpKhuyenMai.ColumnCount = 2;
            this.tlpKhuyenMai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpKhuyenMai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpKhuyenMai.Controls.Add(this.pnlDsKhuyenMai, 0, 0);
            this.tlpKhuyenMai.Controls.Add(this.pnlChiTiet, 1, 0);
            this.tlpKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKhuyenMai.Name = "tlpKhuyenMai";
            this.tlpKhuyenMai.RowCount = 1;
            this.tlpKhuyenMai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKhuyenMai.Size = new System.Drawing.Size(1090, 602);
            this.tlpKhuyenMai.TabIndex = 0;
            // 
            // pnlDsKhuyenMai
            // 
            this.pnlDsKhuyenMai.Controls.Add(this.dgvKhuyenMai);
            this.pnlDsKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDsKhuyenMai.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlDsKhuyenMai.Name = "pnlDsKhuyenMai";
            this.pnlDsKhuyenMai.Size = new System.Drawing.Size(609, 602);
            this.pnlDsKhuyenMai.TabIndex = 0;
            // 
            // dgvKhuyenMai
            // 
            this.dgvKhuyenMai.AllowUserToAddRows = false;
            this.dgvKhuyenMai.AllowUserToDeleteRows = false;
            this.dgvKhuyenMai.CotTrangThai = "TT";
            this.dgvKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhuyenMai.Name = "dgvKhuyenMai";
            this.dgvKhuyenMai.ReadOnly = true;
            this.dgvKhuyenMai.TabIndex = 0;
            this.dgvKhuyenMai.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhuyenMai_CellClick);
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.Controls.Add(this.lstSanPhamApDung);
            this.pnlChiTiet.Controls.Add(this.lblSanPhamApDung);
            this.pnlChiTiet.Controls.Add(this.tlpChiTiet);
            this.pnlChiTiet.Controls.Add(this.flpNut);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Margin = new System.Windows.Forms.Padding(0);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(469, 602);
            this.pnlChiTiet.TabIndex = 1;
            this.pnlChiTiet.TieuDe = "Chi tiết chương trình";
            // 
            // tlpChiTiet
            // 
            this.tlpChiTiet.ColumnCount = 2;
            this.tlpChiTiet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChiTiet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpChiTiet.Controls.Add(this.lbl1, 0, 0);
            this.tlpChiTiet.Controls.Add(this.pnlTenKM, 0, 1);
            this.tlpChiTiet.Controls.Add(this.lbl2, 0, 2);
            this.tlpChiTiet.Controls.Add(this.lbl3, 1, 2);
            this.tlpChiTiet.Controls.Add(this.cboLoai, 0, 3);
            this.tlpChiTiet.Controls.Add(this.cboHinhThuc, 1, 3);
            this.tlpChiTiet.Controls.Add(this.lbl4, 0, 4);
            this.tlpChiTiet.Controls.Add(this.lbl5, 1, 4);
            this.tlpChiTiet.Controls.Add(this.pnlGiaTri, 0, 5);
            this.tlpChiTiet.Controls.Add(this.pnlGiamToiDa, 1, 5);
            this.tlpChiTiet.Controls.Add(this.lbl6, 0, 6);
            this.tlpChiTiet.Controls.Add(this.lbl7, 1, 6);
            this.tlpChiTiet.Controls.Add(this.dtpTuNgay, 0, 7);
            this.tlpChiTiet.Controls.Add(this.dtpDenNgay, 1, 7);
            this.tlpChiTiet.Controls.Add(this.chkDangBat, 0, 8);
            this.tlpChiTiet.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpChiTiet.Name = "tlpChiTiet";
            this.tlpChiTiet.RowCount = 9;
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpChiTiet.SetColumnSpan(this.lbl1, 2);
            this.tlpChiTiet.SetColumnSpan(this.pnlTenKM, 2);
            this.tlpChiTiet.SetColumnSpan(this.chkDangBat, 2);
            this.tlpChiTiet.Size = new System.Drawing.Size(437, 308);
            this.tlpChiTiet.TabIndex = 0;
            // 
            // lbl1
            // 
            this.lbl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl1.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl1.Name = "lbl1";
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Tên chương trình";
            // 
            // pnlTenKM
            // 
            this.pnlTenKM.Controls.Add(this.txtTenKM);
            this.pnlTenKM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTenKM.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTenKM.Name = "pnlTenKM";
            this.pnlTenKM.Size = new System.Drawing.Size(200, 40);
            this.pnlTenKM.TabIndex = 1;
            // 
            // txtTenKM
            // 
            this.txtTenKM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenKM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenKM.Name = "txtTenKM";
            this.txtTenKM.TabIndex = 0;
            // 
            // lbl2
            // 
            this.lbl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl2.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl2.Name = "lbl2";
            this.lbl2.TabIndex = 2;
            this.lbl2.Text = "Loại áp dụng";
            // 
            // lbl3
            // 
            this.lbl3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl3.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl3.Name = "lbl3";
            this.lbl3.TabIndex = 3;
            this.lbl3.Text = "Hình thức giảm";
            // 
            // cboLoai
            // 
            this.cboLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.TabIndex = 4;
            // 
            // cboHinhThuc
            // 
            this.cboHinhThuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.TabIndex = 5;
            // 
            // lbl4
            // 
            this.lbl4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl4.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl4.Name = "lbl4";
            this.lbl4.TabIndex = 6;
            this.lbl4.Text = "Giá trị giảm";
            // 
            // lbl5
            // 
            this.lbl5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl5.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl5.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl5.Name = "lbl5";
            this.lbl5.TabIndex = 7;
            this.lbl5.Text = "Giảm tối đa (đ)";
            // 
            // pnlGiaTri
            // 
            this.pnlGiaTri.Controls.Add(this.txtGiaTri);
            this.pnlGiaTri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGiaTri.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlGiaTri.Name = "pnlGiaTri";
            this.pnlGiaTri.Size = new System.Drawing.Size(200, 40);
            this.pnlGiaTri.TabIndex = 8;
            // 
            // txtGiaTri
            // 
            this.txtGiaTri.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGiaTri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.TabIndex = 0;
            // 
            // pnlGiamToiDa
            // 
            this.pnlGiamToiDa.Controls.Add(this.txtGiamToiDa);
            this.pnlGiamToiDa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGiamToiDa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlGiamToiDa.Name = "pnlGiamToiDa";
            this.pnlGiamToiDa.Size = new System.Drawing.Size(200, 40);
            this.pnlGiamToiDa.TabIndex = 9;
            // 
            // txtGiamToiDa
            // 
            this.txtGiamToiDa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGiamToiDa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGiamToiDa.Name = "txtGiamToiDa";
            this.txtGiamToiDa.TabIndex = 0;
            // 
            // lbl6
            // 
            this.lbl6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl6.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl6.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl6.Name = "lbl6";
            this.lbl6.TabIndex = 10;
            this.lbl6.Text = "Từ ngày";
            // 
            // lbl7
            // 
            this.lbl7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl7.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lbl7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lbl7.Name = "lbl7";
            this.lbl7.TabIndex = 11;
            this.lbl7.Text = "Đến ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.TabIndex = 12;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.TabIndex = 13;
            // 
            // chkDangBat
            // 
            this.chkDangBat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkDangBat.AutoSize = true;
            this.chkDangBat.Margin = new System.Windows.Forms.Padding(0);
            this.chkDangBat.Name = "chkDangBat";
            this.chkDangBat.TabIndex = 14;
            this.chkDangBat.Text = "Đang bật";
            // 
            // lblSanPhamApDung
            // 
            this.lblSanPhamApDung.AutoSize = false;
            this.lblSanPhamApDung.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSanPhamApDung.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblSanPhamApDung.Name = "lblSanPhamApDung";
            this.lblSanPhamApDung.Size = new System.Drawing.Size(437, 36);
            this.lblSanPhamApDung.TabIndex = 1;
            this.lblSanPhamApDung.Text = "Sản phẩm áp dụng (0 sản phẩm)";
            this.lblSanPhamApDung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSanPhamApDung.Paint += new System.Windows.Forms.PaintEventHandler(this.lblSanPhamApDung_Paint);
            // 
            // lstSanPhamApDung
            // 
            this.lstSanPhamApDung.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstSanPhamApDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSanPhamApDung.IntegralHeight = false;
            this.lstSanPhamApDung.ItemHeight = 24;
            this.lstSanPhamApDung.Name = "lstSanPhamApDung";
            this.lstSanPhamApDung.TabIndex = 2;
            // 
            // flpNut
            // 
            this.flpNut.Controls.Add(this.btnBatTat);
            this.flpNut.Controls.Add(this.btnLuu);
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Name = "flpNut";
            this.flpNut.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNut.Size = new System.Drawing.Size(437, 56);
            this.flpNut.TabIndex = 3;
            // 
            // btnBatTat
            // 
            this.btnBatTat.Kind = VPharma.GUI.ThemeManager.ButtonKind.Warning;
            this.btnBatTat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnBatTat.Name = "btnBatTat";
            this.btnBatTat.Size = new System.Drawing.Size(100, 40);
            this.btnBatTat.TabIndex = 2;
            this.btnBatTat.Text = "Bật / Tắt";
            this.btnBatTat.Click += new System.EventHandler(this.btnBatTat_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuu.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(90, 40);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThem
            // 
            this.btnThem.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 40);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // tpVoucher
            // 
            this.tpVoucher.Controls.Add(this.pnlDsVoucher);
            this.tpVoucher.Location = new System.Drawing.Point(0, 48);
            this.tpVoucher.Name = "tpVoucher";
            this.tpVoucher.Size = new System.Drawing.Size(1090, 602);
            this.tpVoucher.TabIndex = 1;
            this.tpVoucher.Text = "Voucher";
            // 
            // pnlDsVoucher
            // 
            this.pnlDsVoucher.Controls.Add(this.dgvVoucher);
            this.pnlDsVoucher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDsVoucher.Name = "pnlDsVoucher";
            this.pnlDsVoucher.Size = new System.Drawing.Size(1090, 602);
            this.pnlDsVoucher.TabIndex = 0;
            this.pnlDsVoucher.TieuDe = "Danh sách voucher";
            // 
            // dgvVoucher
            // 
            this.dgvVoucher.AllowUserToAddRows = false;
            this.dgvVoucher.AllowUserToDeleteRows = false;
            this.dgvVoucher.CotTien = "GiamToiDa,DonToiThieu";
            this.dgvVoucher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVoucher.Name = "dgvVoucher";
            this.dgvVoucher.ReadOnly = true;
            this.dgvVoucher.TabIndex = 0;
            this.dgvVoucher.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvVoucher_DataBindingComplete);
            // 
            // FrmKhuyenMai
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmKhuyenMai";
            this.Text = "Khuyến mãi và voucher";
            this.Load += new System.EventHandler(this.FrmKhuyenMai_Load);
            this.tabMain.ResumeLayout(false);
            this.tpKhuyenMai.ResumeLayout(false);
            this.tlpKhuyenMai.ResumeLayout(false);
            this.pnlDsKhuyenMai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.tlpChiTiet.ResumeLayout(false);
            this.tlpChiTiet.PerformLayout();
            this.pnlTenKM.ResumeLayout(false);
            this.pnlTenKM.PerformLayout();
            this.pnlGiaTri.ResumeLayout(false);
            this.pnlGiaTri.PerformLayout();
            this.pnlGiamToiDa.ResumeLayout(false);
            this.pnlGiamToiDa.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.tpVoucher.ResumeLayout(false);
            this.pnlDsVoucher.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVoucher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VPillTabs tabMain;
        private System.Windows.Forms.TabPage tpKhuyenMai;
        private System.Windows.Forms.TableLayoutPanel tlpKhuyenMai;
        private VPharma.GUI.VCard pnlDsKhuyenMai;
        private VPharma.GUI.VGrid dgvKhuyenMai;
        private VPharma.GUI.VCard pnlChiTiet;
        private System.Windows.Forms.TableLayoutPanel tlpChiTiet;
        private VPharma.GUI.VTitle lbl1;
        private VPharma.GUI.VInputPanel pnlTenKM;
        private System.Windows.Forms.TextBox txtTenKM;
        private VPharma.GUI.VTitle lbl2;
        private System.Windows.Forms.ComboBox cboLoai;
        private VPharma.GUI.VTitle lbl3;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private VPharma.GUI.VTitle lbl4;
        private VPharma.GUI.VInputPanel pnlGiaTri;
        private System.Windows.Forms.TextBox txtGiaTri;
        private VPharma.GUI.VTitle lbl5;
        private VPharma.GUI.VInputPanel pnlGiamToiDa;
        private System.Windows.Forms.TextBox txtGiamToiDa;
        private VPharma.GUI.VTitle lbl6;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private VPharma.GUI.VTitle lbl7;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.CheckBox chkDangBat;
        private VPharma.GUI.VTitle lblSanPhamApDung;
        private System.Windows.Forms.ListBox lstSanPhamApDung;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private VPharma.GUI.VButton btnBatTat;
        private VPharma.GUI.VButton btnLuu;
        private VPharma.GUI.VButton btnThem;
        private System.Windows.Forms.TabPage tpVoucher;
        private VPharma.GUI.VCard pnlDsVoucher;
        private VPharma.GUI.VGrid dgvVoucher;
    }
}