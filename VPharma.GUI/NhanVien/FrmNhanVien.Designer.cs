namespace VPharma.GUI.NhanVien
{
    partial class FrmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._tabControl = new VPharma.GUI.VPillTabs();
            this.tabDanhSach = new System.Windows.Forms.TabPage();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDanhSach = new VPharma.GUI.VCard();
            this._dgvNhanVien = new VPharma.GUI.VGrid();
            this.pnlInput = new VPharma.GUI.VCard();
            this.tlpHoSo = new System.Windows.Forms.TableLayoutPanel();
            this.lblHoTen = new VPharma.GUI.VTitle();
            this.pnlHoTen = new VPharma.GUI.VInputPanel();
            this._txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new VPharma.GUI.VTitle();
            this._dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new VPharma.GUI.VTitle();
            this._cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblSDT = new VPharma.GUI.VTitle();
            this.pnlSDT = new VPharma.GUI.VInputPanel();
            this._txtSDT = new System.Windows.Forms.TextBox();
            this.lblNgayVaoLam = new VPharma.GUI.VTitle();
            this._dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblEmail = new VPharma.GUI.VTitle();
            this.pnlEmail = new VPharma.GUI.VInputPanel();
            this._txtEmail = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new VPharma.GUI.VTitle();
            this.pnlDiaChi = new VPharma.GUI.VInputPanel();
            this._txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTaiKhoan = new VPharma.GUI.VTitle();
            this.lblTenDN = new VPharma.GUI.VTitle();
            this.pnlTenDN = new VPharma.GUI.VInputPanel();
            this._txtTenDN = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new VPharma.GUI.VTitle();
            this._cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblMatKhau = new VPharma.GUI.VTitle();
            this.pnlMatKhau = new VPharma.GUI.VInputPanel();
            this._txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new VPharma.GUI.VTitle();
            this._cboTrangThai = new System.Windows.Forms.ComboBox();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this._btnKhoaMo = new VPharma.GUI.VButton();
            this._btnSua = new VPharma.GUI.VButton();
            this._btnLamMoi = new VPharma.GUI.VButton();
            this._btnThem = new VPharma.GUI.VButton();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.pnlTop = new VPharma.GUI.VCard();
            this.tlpLoc = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTuKhoa = new VPharma.GUI.VInputPanel();
            this._txtTuKhoa = new System.Windows.Forms.TextBox();
            this._cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this._cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this._btnTim = new VPharma.GUI.VButton();
            this.tabDoanhSo = new System.Windows.Forms.TabPage();
            this.pnlDoanhSo = new VPharma.GUI.VCard();
            this._dgvDoanhSo = new VPharma.GUI.VGrid();
            this.pnlTopDS = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTuNgay = new VPharma.GUI.VTitle();
            this._dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new VPharma.GUI.VTitle();
            this._dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this._btnXemDoanhSo = new VPharma.GUI.VButton();
            this._tabControl.SuspendLayout();
            this.tabDanhSach.SuspendLayout();
            this.tlpChinh.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvNhanVien)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.tlpHoSo.SuspendLayout();
            this.pnlHoTen.SuspendLayout();
            this.pnlSDT.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.pnlDiaChi.SuspendLayout();
            this.pnlTenDN.SuspendLayout();
            this.pnlMatKhau.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.tlpLoc.SuspendLayout();
            this.pnlTuKhoa.SuspendLayout();
            this.tabDoanhSo.SuspendLayout();
            this.pnlDoanhSo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvDoanhSo)).BeginInit();
            this.pnlTopDS.SuspendLayout();
            this.SuspendLayout();
            // 
            // _tabControl
            // 
            this._tabControl.Controls.Add(this.tabDanhSach);
            this._tabControl.Controls.Add(this.tabDoanhSo);
            this._tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabControl.Location = new System.Drawing.Point(0, 0);
            this._tabControl.Name = "_tabControl";
            this._tabControl.SelectedIndex = 0;
            this._tabControl.Size = new System.Drawing.Size(1090, 650);
            this._tabControl.TabIndex = 0;
            // 
            // tabDanhSach
            // 
            this.tabDanhSach.Controls.Add(this.tlpChinh);
            this.tabDanhSach.Controls.Add(this.pnlKhoangCach);
            this.tabDanhSach.Controls.Add(this.pnlTop);
            this.tabDanhSach.Location = new System.Drawing.Point(0, 48);
            this.tabDanhSach.Name = "tabDanhSach";
            this.tabDanhSach.Size = new System.Drawing.Size(1090, 602);
            this.tabDanhSach.TabIndex = 0;
            this.tabDanhSach.Text = "Danh sách nhân viên";
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.tlpLoc);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1090, 68);
            this.pnlTop.TabIndex = 0;
            // 
            // tlpLoc
            // 
            this.tlpLoc.ColumnCount = 4;
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpLoc.Controls.Add(this.pnlTuKhoa, 0, 0);
            this.tlpLoc.Controls.Add(this._cboLocVaiTro, 1, 0);
            this.tlpLoc.Controls.Add(this._cboLocTrangThai, 2, 0);
            this.tlpLoc.Controls.Add(this._btnTim, 3, 0);
            this.tlpLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoc.Name = "tlpLoc";
            this.tlpLoc.RowCount = 1;
            this.tlpLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoc.Size = new System.Drawing.Size(1058, 36);
            this.tlpLoc.TabIndex = 0;
            // 
            // pnlTuKhoa
            // 
            this.pnlTuKhoa.Controls.Add(this._txtTuKhoa);
            this.pnlTuKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTuKhoa.Icon = VPharma.GUI.VIcon.TimKiem;
            this.pnlTuKhoa.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlTuKhoa.Name = "pnlTuKhoa";
            this.pnlTuKhoa.TabIndex = 0;
            // 
            // _txtTuKhoa
            // 
            this._txtTuKhoa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtTuKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtTuKhoa.Name = "_txtTuKhoa";
            this._txtTuKhoa.TabIndex = 0;
            this._txtTuKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtTuKhoa_KeyDown);
            // 
            // _cboLocVaiTro
            // 
            this._cboLocVaiTro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboLocVaiTro.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this._cboLocVaiTro.Name = "_cboLocVaiTro";
            this._cboLocVaiTro.TabIndex = 1;
            // 
            // _cboLocTrangThai
            // 
            this._cboLocTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboLocTrangThai.Items.AddRange(new object[] {
            "Hoạt động",
            "Khóa",
            "Nghỉ việc"});
            this._cboLocTrangThai.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this._cboLocTrangThai.Name = "_cboLocTrangThai";
            this._cboLocTrangThai.TabIndex = 2;
            // 
            // _btnTim
            // 
            this._btnTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnTim.Margin = new System.Windows.Forms.Padding(0);
            this._btnTim.Name = "_btnTim";
            this._btnTim.TabIndex = 3;
            this._btnTim.Text = "Tìm";
            this._btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            // 
            // pnlKhoangCach
            // 
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach.TabIndex = 1;
            // 
            // tlpChinh
            // 
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpChinh.Controls.Add(this.pnlDanhSach, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlInput, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1090, 522);
            this.tlpChinh.TabIndex = 2;
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.Controls.Add(this._dgvNhanVien);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 0;
            // 
            // _dgvNhanVien
            // 
            this._dgvNhanVien.AllowUserToAddRows = false;
            this._dgvNhanVien.AllowUserToDeleteRows = false;
            this._dgvNhanVien.CotTrangThai = "TrangThai";
            this._dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvNhanVien.Name = "_dgvNhanVien";
            this._dgvNhanVien.ReadOnly = true;
            this._dgvNhanVien.TabIndex = 0;
            this._dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvNhanVien_CellClick);
            this._dgvNhanVien.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvNhanVien_DataBindingComplete);
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.tlpHoSo);
            this.pnlInput.Controls.Add(this.flpNut);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.TabIndex = 1;
            this.pnlInput.TieuDe = "Hồ sơ";
            // 
            // tlpHoSo
            // 
            this.tlpHoSo.ColumnCount = 2;
            this.tlpHoSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHoSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHoSo.Controls.Add(this.lblHoTen, 0, 0);
            this.tlpHoSo.Controls.Add(this.pnlHoTen, 0, 1);
            this.tlpHoSo.Controls.Add(this.lblNgaySinh, 0, 2);
            this.tlpHoSo.Controls.Add(this.lblGioiTinh, 1, 2);
            this.tlpHoSo.Controls.Add(this._dtpNgaySinh, 0, 3);
            this.tlpHoSo.Controls.Add(this._cboGioiTinh, 1, 3);
            this.tlpHoSo.Controls.Add(this.lblSDT, 0, 4);
            this.tlpHoSo.Controls.Add(this.lblNgayVaoLam, 1, 4);
            this.tlpHoSo.Controls.Add(this.pnlSDT, 0, 5);
            this.tlpHoSo.Controls.Add(this._dtpNgayVaoLam, 1, 5);
            this.tlpHoSo.Controls.Add(this.lblEmail, 0, 6);
            this.tlpHoSo.Controls.Add(this.lblDiaChi, 1, 6);
            this.tlpHoSo.Controls.Add(this.pnlEmail, 0, 7);
            this.tlpHoSo.Controls.Add(this.pnlDiaChi, 1, 7);
            this.tlpHoSo.Controls.Add(this.lblTaiKhoan, 0, 8);
            this.tlpHoSo.Controls.Add(this.lblTenDN, 0, 9);
            this.tlpHoSo.Controls.Add(this.lblVaiTro, 1, 9);
            this.tlpHoSo.Controls.Add(this.pnlTenDN, 0, 10);
            this.tlpHoSo.Controls.Add(this._cboVaiTro, 1, 10);
            this.tlpHoSo.Controls.Add(this.lblMatKhau, 0, 11);
            this.tlpHoSo.Controls.Add(this.lblTrangThai, 1, 11);
            this.tlpHoSo.Controls.Add(this.pnlMatKhau, 0, 12);
            this.tlpHoSo.Controls.Add(this._cboTrangThai, 1, 12);
            this.tlpHoSo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpHoSo.Name = "tlpHoSo";
            this.tlpHoSo.RowCount = 13;
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHoSo.SetColumnSpan(this.lblHoTen, 2);
            this.tlpHoSo.SetColumnSpan(this.pnlHoTen, 2);
            this.tlpHoSo.SetColumnSpan(this.lblTaiKhoan, 2);
            this.tlpHoSo.Size = new System.Drawing.Size(458, 394);
            this.tlpHoSo.TabIndex = 0;
            // 
            // lblHoTen
            // 
            this.lblHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHoTen.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên";
            // 
            // pnlHoTen
            // 
            this.pnlHoTen.Controls.Add(this._txtHoTen);
            this.pnlHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlHoTen.Name = "pnlHoTen";
            this.pnlHoTen.Size = new System.Drawing.Size(200, 36);
            this.pnlHoTen.TabIndex = 1;
            // 
            // _txtHoTen
            // 
            this._txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtHoTen.Name = "_txtHoTen";
            this._txtHoTen.TabIndex = 0;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNgaySinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgaySinh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.TabIndex = 2;
            this.lblNgaySinh.Text = "Ngày sinh";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGioiTinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblGioiTinh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.TabIndex = 3;
            this.lblGioiTinh.Text = "Giới tính";
            // 
            // _dtpNgaySinh
            // 
            this._dtpNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this._dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpNgaySinh.Margin = new System.Windows.Forms.Padding(0, 6, 12, 0);
            this._dtpNgaySinh.Name = "_dtpNgaySinh";
            this._dtpNgaySinh.TabIndex = 4;
            // 
            // _cboGioiTinh
            // 
            this._cboGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
            this._cboGioiTinh.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._cboGioiTinh.Name = "_cboGioiTinh";
            this._cboGioiTinh.TabIndex = 5;
            // 
            // lblSDT
            // 
            this.lblSDT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSDT.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSDT.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.TabIndex = 6;
            this.lblSDT.Text = "Số điện thoại";
            // 
            // lblNgayVaoLam
            // 
            this.lblNgayVaoLam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNgayVaoLam.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgayVaoLam.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.TabIndex = 7;
            this.lblNgayVaoLam.Text = "Ngày vào làm";
            // 
            // pnlSDT
            // 
            this.pnlSDT.Controls.Add(this._txtSDT);
            this.pnlSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSDT.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSDT.Name = "pnlSDT";
            this.pnlSDT.Size = new System.Drawing.Size(200, 36);
            this.pnlSDT.TabIndex = 8;
            // 
            // _txtSDT
            // 
            this._txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSDT.Name = "_txtSDT";
            this._txtSDT.TabIndex = 0;
            // 
            // _dtpNgayVaoLam
            // 
            this._dtpNgayVaoLam.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            this._dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpNgayVaoLam.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._dtpNgayVaoLam.Name = "_dtpNgayVaoLam";
            this._dtpNgayVaoLam.TabIndex = 9;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEmail.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 10;
            this.lblEmail.Text = "Email";
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDiaChi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDiaChi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.TabIndex = 11;
            this.lblDiaChi.Text = "Địa chỉ";
            // 
            // pnlEmail
            // 
            this.pnlEmail.Controls.Add(this._txtEmail);
            this.pnlEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmail.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlEmail.Name = "pnlEmail";
            this.pnlEmail.Size = new System.Drawing.Size(200, 36);
            this.pnlEmail.TabIndex = 12;
            // 
            // _txtEmail
            // 
            this._txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtEmail.Name = "_txtEmail";
            this._txtEmail.TabIndex = 0;
            // 
            // pnlDiaChi
            // 
            this.pnlDiaChi.Controls.Add(this._txtDiaChi);
            this.pnlDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiaChi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlDiaChi.Name = "pnlDiaChi";
            this.pnlDiaChi.Size = new System.Drawing.Size(200, 36);
            this.pnlDiaChi.TabIndex = 13;
            // 
            // _txtDiaChi
            // 
            this._txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtDiaChi.Name = "_txtDiaChi";
            this._txtDiaChi.TabIndex = 0;
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.AutoSize = false;
            this.lblTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaiKhoan.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblTaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.TabIndex = 14;
            this.lblTaiKhoan.Text = "Tài khoản";
            this.lblTaiKhoan.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblTaiKhoan.Paint += new System.Windows.Forms.PaintEventHandler(this.LblTaiKhoan_Paint);
            // 
            // lblTenDN
            // 
            this.lblTenDN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenDN.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenDN.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.TabIndex = 15;
            this.lblTenDN.Text = "Tên đăng nhập";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblVaiTro.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.TabIndex = 16;
            this.lblVaiTro.Text = "Vai trò";
            // 
            // pnlTenDN
            // 
            this.pnlTenDN.Controls.Add(this._txtTenDN);
            this.pnlTenDN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTenDN.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlTenDN.Name = "pnlTenDN";
            this.pnlTenDN.Size = new System.Drawing.Size(200, 36);
            this.pnlTenDN.TabIndex = 17;
            // 
            // _txtTenDN
            // 
            this._txtTenDN.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtTenDN.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtTenDN.Name = "_txtTenDN";
            this._txtTenDN.TabIndex = 0;
            // 
            // _cboVaiTro
            // 
            this._cboVaiTro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboVaiTro.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._cboVaiTro.Name = "_cboVaiTro";
            this._cboVaiTro.TabIndex = 18;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMatKhau.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.TabIndex = 19;
            this.lblMatKhau.Text = "Mật khẩu (khi thêm mới)";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTrangThai.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 20;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // pnlMatKhau
            // 
            this.pnlMatKhau.Controls.Add(this._txtMatKhau);
            this.pnlMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlMatKhau.Name = "pnlMatKhau";
            this.pnlMatKhau.Size = new System.Drawing.Size(200, 36);
            this.pnlMatKhau.TabIndex = 21;
            // 
            // _txtMatKhau
            // 
            this._txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtMatKhau.UseSystemPasswordChar = true;
            this._txtMatKhau.Name = "_txtMatKhau";
            this._txtMatKhau.TabIndex = 0;
            // 
            // _cboTrangThai
            // 
            this._cboTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboTrangThai.Items.AddRange(new object[] {
            "Hoạt động",
            "Khóa",
            "Nghỉ việc"});
            this._cboTrangThai.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._cboTrangThai.Name = "_cboTrangThai";
            this._cboTrangThai.TabIndex = 22;
            // 
            // flpNut
            // 
            this.flpNut.Controls.Add(this._btnKhoaMo);
            this.flpNut.Controls.Add(this._btnSua);
            this.flpNut.Controls.Add(this._btnLamMoi);
            this.flpNut.Controls.Add(this._btnThem);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Name = "flpNut";
            this.flpNut.Size = new System.Drawing.Size(458, 40);
            this.flpNut.TabIndex = 1;
            // 
            // _btnKhoaMo
            // 
            this._btnKhoaMo.Kind = VPharma.GUI.ThemeManager.ButtonKind.Warning;
            this._btnKhoaMo.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnKhoaMo.Name = "_btnKhoaMo";
            this._btnKhoaMo.Size = new System.Drawing.Size(100, 38);
            this._btnKhoaMo.TabIndex = 2;
            this._btnKhoaMo.Text = "Khóa / Mở";
            this._btnKhoaMo.Click += new System.EventHandler(this.BtnKhoaMo_Click);
            // 
            // _btnSua
            // 
            this._btnSua.Icon = VPharma.GUI.VIcon.Luu;
            this._btnSua.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnSua.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnSua.Name = "_btnSua";
            this._btnSua.Size = new System.Drawing.Size(90, 38);
            this._btnSua.TabIndex = 1;
            this._btnSua.Text = "Lưu";
            this._btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            // 
            // _btnLamMoi
            // 
            this._btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnLamMoi.Name = "_btnLamMoi";
            this._btnLamMoi.Size = new System.Drawing.Size(110, 38);
            this._btnLamMoi.TabIndex = 0;
            this._btnLamMoi.Text = "Thêm mới";
            this._btnLamMoi.Click += new System.EventHandler(this.BtnLamMoi_Click);
            // 
            // _btnThem
            // 
            this._btnThem.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnThem.Name = "_btnThem";
            this._btnThem.Size = new System.Drawing.Size(90, 38);
            this._btnThem.TabIndex = 3;
            this._btnThem.Text = "Thêm";
            this._btnThem.Visible = false;
            this._btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            // 
            // tabDoanhSo
            // 
            this.tabDoanhSo.Controls.Add(this.pnlDoanhSo);
            this.tabDoanhSo.Location = new System.Drawing.Point(0, 48);
            this.tabDoanhSo.Name = "tabDoanhSo";
            this.tabDoanhSo.Size = new System.Drawing.Size(1090, 602);
            this.tabDoanhSo.TabIndex = 1;
            this.tabDoanhSo.Text = "Doanh số nhân viên";
            // 
            // pnlDoanhSo
            // 
            this.pnlDoanhSo.Controls.Add(this._dgvDoanhSo);
            this.pnlDoanhSo.Controls.Add(this.pnlTopDS);
            this.pnlDoanhSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDoanhSo.Name = "pnlDoanhSo";
            this.pnlDoanhSo.TabIndex = 0;
            // 
            // _dgvDoanhSo
            // 
            this._dgvDoanhSo.AllowUserToAddRows = false;
            this._dgvDoanhSo.AllowUserToDeleteRows = false;
            this._dgvDoanhSo.CotTien = "TongDoanhSo";
            this._dgvDoanhSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvDoanhSo.Name = "_dgvDoanhSo";
            this._dgvDoanhSo.ReadOnly = true;
            this._dgvDoanhSo.TabIndex = 1;
            this._dgvDoanhSo.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvDoanhSo_DataBindingComplete);
            // 
            // pnlTopDS
            // 
            this.pnlTopDS.Controls.Add(this.lblTuNgay);
            this.pnlTopDS.Controls.Add(this._dtpTuNgay);
            this.pnlTopDS.Controls.Add(this.lblDenNgay);
            this.pnlTopDS.Controls.Add(this._dtpDenNgay);
            this.pnlTopDS.Controls.Add(this._btnXemDoanhSo);
            this.pnlTopDS.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopDS.Name = "pnlTopDS";
            this.pnlTopDS.Size = new System.Drawing.Size(1058, 52);
            this.pnlTopDS.TabIndex = 0;
            this.pnlTopDS.WrapContents = false;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTuNgay.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày";
            // 
            // _dtpTuNgay
            // 
            this._dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this._dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpTuNgay.Margin = new System.Windows.Forms.Padding(0, 7, 20, 0);
            this._dtpTuNgay.Name = "_dtpTuNgay";
            this._dtpTuNgay.Size = new System.Drawing.Size(140, 25);
            this._dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDenNgay.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày";
            // 
            // _dtpDenNgay
            // 
            this._dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this._dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpDenNgay.Margin = new System.Windows.Forms.Padding(0, 7, 20, 0);
            this._dtpDenNgay.Name = "_dtpDenNgay";
            this._dtpDenNgay.Size = new System.Drawing.Size(140, 25);
            this._dtpDenNgay.TabIndex = 3;
            // 
            // _btnXemDoanhSo
            // 
            this._btnXemDoanhSo.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnXemDoanhSo.Margin = new System.Windows.Forms.Padding(0);
            this._btnXemDoanhSo.Name = "_btnXemDoanhSo";
            this._btnXemDoanhSo.Size = new System.Drawing.Size(130, 38);
            this._btnXemDoanhSo.TabIndex = 4;
            this._btnXemDoanhSo.Text = "Xem doanh số";
            this._btnXemDoanhSo.Click += new System.EventHandler(this.BtnXemDoanhSo_Click);
            // 
            // FrmNhanVien
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this._tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmNhanVien";
            this.Text = "Quản lý nhân viên";
            this._tabControl.ResumeLayout(false);
            this.tabDanhSach.ResumeLayout(false);
            this.tlpChinh.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvNhanVien)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.tlpHoSo.ResumeLayout(false);
            this.tlpHoSo.PerformLayout();
            this.pnlHoTen.ResumeLayout(false);
            this.pnlHoTen.PerformLayout();
            this.pnlSDT.ResumeLayout(false);
            this.pnlSDT.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.pnlDiaChi.ResumeLayout(false);
            this.pnlDiaChi.PerformLayout();
            this.pnlTenDN.ResumeLayout(false);
            this.pnlTenDN.PerformLayout();
            this.pnlMatKhau.ResumeLayout(false);
            this.pnlMatKhau.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.tlpLoc.ResumeLayout(false);
            this.pnlTuKhoa.ResumeLayout(false);
            this.pnlTuKhoa.PerformLayout();
            this.tabDoanhSo.ResumeLayout(false);
            this.pnlDoanhSo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvDoanhSo)).EndInit();
            this.pnlTopDS.ResumeLayout(false);
            this.pnlTopDS.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VPillTabs _tabControl;
        private System.Windows.Forms.TabPage tabDanhSach;
        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private VPharma.GUI.VCard pnlDanhSach;
        private VPharma.GUI.VGrid _dgvNhanVien;
        private VPharma.GUI.VCard pnlInput;
        private System.Windows.Forms.TableLayoutPanel tlpHoSo;
        private VPharma.GUI.VTitle lblHoTen;
        private VPharma.GUI.VInputPanel pnlHoTen;
        private System.Windows.Forms.TextBox _txtHoTen;
        private VPharma.GUI.VTitle lblNgaySinh;
        private System.Windows.Forms.DateTimePicker _dtpNgaySinh;
        private VPharma.GUI.VTitle lblGioiTinh;
        private System.Windows.Forms.ComboBox _cboGioiTinh;
        private VPharma.GUI.VTitle lblSDT;
        private VPharma.GUI.VInputPanel pnlSDT;
        private System.Windows.Forms.TextBox _txtSDT;
        private VPharma.GUI.VTitle lblNgayVaoLam;
        private System.Windows.Forms.DateTimePicker _dtpNgayVaoLam;
        private VPharma.GUI.VTitle lblEmail;
        private VPharma.GUI.VInputPanel pnlEmail;
        private System.Windows.Forms.TextBox _txtEmail;
        private VPharma.GUI.VTitle lblDiaChi;
        private VPharma.GUI.VInputPanel pnlDiaChi;
        private System.Windows.Forms.TextBox _txtDiaChi;
        private VPharma.GUI.VTitle lblTaiKhoan;
        private VPharma.GUI.VTitle lblTenDN;
        private VPharma.GUI.VInputPanel pnlTenDN;
        private System.Windows.Forms.TextBox _txtTenDN;
        private VPharma.GUI.VTitle lblVaiTro;
        private System.Windows.Forms.ComboBox _cboVaiTro;
        private VPharma.GUI.VTitle lblMatKhau;
        private VPharma.GUI.VInputPanel pnlMatKhau;
        private System.Windows.Forms.TextBox _txtMatKhau;
        private VPharma.GUI.VTitle lblTrangThai;
        private System.Windows.Forms.ComboBox _cboTrangThai;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private VPharma.GUI.VButton _btnKhoaMo;
        private VPharma.GUI.VButton _btnSua;
        private VPharma.GUI.VButton _btnLamMoi;
        private VPharma.GUI.VButton _btnThem;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private VPharma.GUI.VCard pnlTop;
        private System.Windows.Forms.TableLayoutPanel tlpLoc;
        private VPharma.GUI.VInputPanel pnlTuKhoa;
        private System.Windows.Forms.TextBox _txtTuKhoa;
        private System.Windows.Forms.ComboBox _cboLocVaiTro;
        private System.Windows.Forms.ComboBox _cboLocTrangThai;
        private VPharma.GUI.VButton _btnTim;
        private System.Windows.Forms.TabPage tabDoanhSo;
        private VPharma.GUI.VCard pnlDoanhSo;
        private VPharma.GUI.VGrid _dgvDoanhSo;
        private System.Windows.Forms.FlowLayoutPanel pnlTopDS;
        private VPharma.GUI.VTitle lblTuNgay;
        private System.Windows.Forms.DateTimePicker _dtpTuNgay;
        private VPharma.GUI.VTitle lblDenNgay;
        private System.Windows.Forms.DateTimePicker _dtpDenNgay;
        private VPharma.GUI.VButton _btnXemDoanhSo;
    }
}
