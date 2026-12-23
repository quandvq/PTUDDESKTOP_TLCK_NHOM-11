namespace VPharma.GUI.Kho
{
    partial class FrmNhapKho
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
            this.grpPhieu = new VPharma.GUI.VCard();
            this.tlpPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new VPharma.GUI.VTitle();
            this.pnlSoPhieu = new VPharma.GUI.VInputPanel();
            this.txtSoPhieu = new System.Windows.Forms.TextBox();
            this.label9 = new VPharma.GUI.VTitle();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.label5 = new VPharma.GUI.VTitle();
            this.cboNCC = new System.Windows.Forms.ComboBox();
            this.label7 = new VPharma.GUI.VTitle();
            this.pnlSoHoaDonNCC = new VPharma.GUI.VInputPanel();
            this.txtSoHoaDonNCC = new System.Windows.Forms.TextBox();
            this.label6 = new VPharma.GUI.VTitle();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.label8 = new VPharma.GUI.VTitle();
            this.pnlGhiChu = new VPharma.GUI.VInputPanel();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.pnlKhoangCach1 = new System.Windows.Forms.Panel();
            this.grpDong = new VPharma.GUI.VCard();
            this.tlpDong = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new VPharma.GUI.VTitle();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.label12 = new VPharma.GUI.VTitle();
            this.pnlSoLo = new VPharma.GUI.VInputPanel();
            this.txtSoLo = new System.Windows.Forms.TextBox();
            this.label11 = new VPharma.GUI.VTitle();
            this.dtpNSX = new System.Windows.Forms.DateTimePicker();
            this.label13 = new VPharma.GUI.VTitle();
            this.dtpHSD = new System.Windows.Forms.DateTimePicker();
            this.label14 = new VPharma.GUI.VTitle();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.label15 = new VPharma.GUI.VTitle();
            this.pnlGiaNhap = new VPharma.GUI.VInputPanel();
            this.txtGiaNhap = new System.Windows.Forms.TextBox();
            this.btnThemDong = new VPharma.GUI.VButton();
            this.btnXoaDong = new VPharma.GUI.VButton();
            this.pnlKhoangCach2 = new System.Windows.Forms.Panel();
            this.groupBox3 = new VPharma.GUI.VCard();
            this.dgvChiTiet = new VPharma.GUI.VGrid();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblGhiChuHSD = new VPharma.GUI.VChip();
            this.lblTongTienTitle = new VPharma.GUI.VTitle();
            this.lblTongTien = new VPharma.GUI.VTitle();
            this.btnPhieuMoi = new VPharma.GUI.VButton();
            this.btnHuyBo = new VPharma.GUI.VButton();
            this.btnLuuPhieu = new VPharma.GUI.VButton();
            this.grpPhieu.SuspendLayout();
            this.tlpPhieu.SuspendLayout();
            this.pnlSoPhieu.SuspendLayout();
            this.pnlSoHoaDonNCC.SuspendLayout();
            this.pnlGhiChu.SuspendLayout();
            this.grpDong.SuspendLayout();
            this.tlpDong.SuspendLayout();
            this.pnlSoLo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.pnlGiaNhap.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // grpPhieu
            //
            this.grpPhieu.Controls.Add(this.tlpPhieu);
            this.grpPhieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPhieu.Location = new System.Drawing.Point(0, 0);
            this.grpPhieu.Name = "grpPhieu";
            this.grpPhieu.Size = new System.Drawing.Size(1090, 132);
            this.grpPhieu.TabIndex = 0;
            this.grpPhieu.TieuDe = "Đầu phiếu";
            //
            // tlpPhieu
            //
            this.tlpPhieu.ColumnCount = 6;
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpPhieu.Controls.Add(this.label4, 0, 0);
            this.tlpPhieu.Controls.Add(this.pnlSoPhieu, 0, 1);
            this.tlpPhieu.Controls.Add(this.label9, 1, 0);
            this.tlpPhieu.Controls.Add(this.dtpNgayNhap, 1, 1);
            this.tlpPhieu.Controls.Add(this.label5, 2, 0);
            this.tlpPhieu.Controls.Add(this.cboNCC, 2, 1);
            this.tlpPhieu.Controls.Add(this.label7, 3, 0);
            this.tlpPhieu.Controls.Add(this.pnlSoHoaDonNCC, 3, 1);
            this.tlpPhieu.Controls.Add(this.label6, 4, 0);
            this.tlpPhieu.Controls.Add(this.cboNhanVien, 4, 1);
            this.tlpPhieu.Controls.Add(this.label8, 5, 0);
            this.tlpPhieu.Controls.Add(this.pnlGhiChu, 5, 1);
            this.tlpPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPhieu.Location = new System.Drawing.Point(16, 52);
            this.tlpPhieu.Name = "tlpPhieu";
            this.tlpPhieu.RowCount = 2;
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhieu.Size = new System.Drawing.Size(1058, 64);
            this.tlpPhieu.TabIndex = 0;
            //
            // label4
            //
            this.label4.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Số phiếu";
            //
            // pnlSoPhieu
            //
            this.pnlSoPhieu.Controls.Add(this.txtSoPhieu);
            this.pnlSoPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoPhieu.Location = new System.Drawing.Point(0, 22);
            this.pnlSoPhieu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSoPhieu.Name = "pnlSoPhieu";
            this.pnlSoPhieu.Size = new System.Drawing.Size(146, 42);
            this.pnlSoPhieu.TabIndex = 1;
            //
            // txtSoPhieu
            //
            this.txtSoPhieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoPhieu.Location = new System.Drawing.Point(12, 10);
            this.txtSoPhieu.Name = "txtSoPhieu";
            this.txtSoPhieu.ReadOnly = true;
            this.txtSoPhieu.Size = new System.Drawing.Size(122, 18);
            this.txtSoPhieu.TabIndex = 0;
            this.txtSoPhieu.TabStop = false;
            //
            // label9
            //
            this.label9.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label9.Location = new System.Drawing.Point(158, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 15);
            this.label9.TabIndex = 2;
            this.label9.Text = "Ngày nhập";
            //
            // dtpNgayNhap
            //
            this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhap.Location = new System.Drawing.Point(158, 31);
            this.dtpNgayNhap.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new System.Drawing.Size(146, 25);
            this.dtpNgayNhap.TabIndex = 3;
            //
            // label5
            //
            this.label5.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label5.Location = new System.Drawing.Point(316, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Nhà cung cấp";
            //
            // cboNCC
            //
            this.cboNCC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNCC.FormattingEnabled = true;
            this.cboNCC.Location = new System.Drawing.Point(316, 31);
            this.cboNCC.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboNCC.Name = "cboNCC";
            this.cboNCC.Size = new System.Drawing.Size(220, 25);
            this.cboNCC.TabIndex = 5;
            //
            // label7
            //
            this.label7.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label7.Location = new System.Drawing.Point(548, 0);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 15);
            this.label7.TabIndex = 6;
            this.label7.Text = "Số HĐ của NCC";
            //
            // pnlSoHoaDonNCC
            //
            this.pnlSoHoaDonNCC.Controls.Add(this.txtSoHoaDonNCC);
            this.pnlSoHoaDonNCC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoHoaDonNCC.Location = new System.Drawing.Point(548, 22);
            this.pnlSoHoaDonNCC.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSoHoaDonNCC.Name = "pnlSoHoaDonNCC";
            this.pnlSoHoaDonNCC.Size = new System.Drawing.Size(136, 42);
            this.pnlSoHoaDonNCC.TabIndex = 7;
            //
            // txtSoHoaDonNCC
            //
            this.txtSoHoaDonNCC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoHoaDonNCC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoHoaDonNCC.Location = new System.Drawing.Point(12, 10);
            this.txtSoHoaDonNCC.Name = "txtSoHoaDonNCC";
            this.txtSoHoaDonNCC.Size = new System.Drawing.Size(112, 18);
            this.txtSoHoaDonNCC.TabIndex = 0;
            //
            // label6
            //
            this.label6.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label6.Location = new System.Drawing.Point(696, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 15);
            this.label6.TabIndex = 8;
            this.label6.Text = "Nhân viên";
            //
            // cboNhanVien
            //
            this.cboNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(696, 31);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(167, 25);
            this.cboNhanVien.TabIndex = 9;
            //
            // label8
            //
            this.label8.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label8.Location = new System.Drawing.Point(875, 0);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 15);
            this.label8.TabIndex = 10;
            this.label8.Text = "Ghi chú";
            //
            // pnlGhiChu
            //
            this.pnlGhiChu.Controls.Add(this.txtGhiChu);
            this.pnlGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGhiChu.Location = new System.Drawing.Point(875, 22);
            this.pnlGhiChu.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGhiChu.Name = "pnlGhiChu";
            this.pnlGhiChu.Size = new System.Drawing.Size(183, 42);
            this.pnlGhiChu.TabIndex = 11;
            //
            // txtGhiChu
            //
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGhiChu.Location = new System.Drawing.Point(12, 10);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(159, 18);
            this.txtGhiChu.TabIndex = 0;
            //
            // pnlKhoangCach1
            //
            this.pnlKhoangCach1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach1.Location = new System.Drawing.Point(0, 132);
            this.pnlKhoangCach1.Name = "pnlKhoangCach1";
            this.pnlKhoangCach1.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach1.TabIndex = 1;
            //
            // grpDong
            //
            this.grpDong.Controls.Add(this.tlpDong);
            this.grpDong.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDong.Location = new System.Drawing.Point(0, 144);
            this.grpDong.Name = "grpDong";
            this.grpDong.Size = new System.Drawing.Size(1090, 132);
            this.grpDong.TabIndex = 2;
            this.grpDong.TieuDe = "Thêm dòng hàng";
            //
            // tlpDong
            //
            this.tlpDong.ColumnCount = 7;
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpDong.Controls.Add(this.label10, 0, 0);
            this.tlpDong.Controls.Add(this.cboSanPham, 0, 1);
            this.tlpDong.Controls.Add(this.label12, 1, 0);
            this.tlpDong.Controls.Add(this.pnlSoLo, 1, 1);
            this.tlpDong.Controls.Add(this.label11, 2, 0);
            this.tlpDong.Controls.Add(this.dtpNSX, 2, 1);
            this.tlpDong.Controls.Add(this.label13, 3, 0);
            this.tlpDong.Controls.Add(this.dtpHSD, 3, 1);
            this.tlpDong.Controls.Add(this.label14, 4, 0);
            this.tlpDong.Controls.Add(this.nudSoLuong, 4, 1);
            this.tlpDong.Controls.Add(this.label15, 5, 0);
            this.tlpDong.Controls.Add(this.pnlGiaNhap, 5, 1);
            this.tlpDong.Controls.Add(this.btnThemDong, 6, 1);
            this.tlpDong.Controls.Add(this.btnXoaDong, 6, 0);
            this.tlpDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDong.Location = new System.Drawing.Point(16, 52);
            this.tlpDong.Name = "tlpDong";
            this.tlpDong.RowCount = 2;
            this.tlpDong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpDong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDong.Size = new System.Drawing.Size(1058, 64);
            this.tlpDong.TabIndex = 0;
            //
            // label10
            //
            this.label10.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Margin = new System.Windows.Forms.Padding(0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 15);
            this.label10.TabIndex = 0;
            this.label10.Text = "Sản phẩm";
            //
            // cboSanPham
            //
            this.cboSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboSanPham.FormattingEnabled = true;
            this.cboSanPham.Location = new System.Drawing.Point(0, 31);
            this.cboSanPham.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(230, 25);
            this.cboSanPham.TabIndex = 1;
            //
            // label12
            //
            this.label12.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label12.Location = new System.Drawing.Point(242, 0);
            this.label12.Margin = new System.Windows.Forms.Padding(0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(33, 15);
            this.label12.TabIndex = 2;
            this.label12.Text = "Số lô";
            //
            // pnlSoLo
            //
            this.pnlSoLo.Controls.Add(this.txtSoLo);
            this.pnlSoLo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoLo.Location = new System.Drawing.Point(242, 22);
            this.pnlSoLo.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSoLo.Name = "pnlSoLo";
            this.pnlSoLo.Size = new System.Drawing.Size(105, 42);
            this.pnlSoLo.TabIndex = 3;
            //
            // txtSoLo
            //
            this.txtSoLo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoLo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoLo.Location = new System.Drawing.Point(12, 10);
            this.txtSoLo.Name = "txtSoLo";
            this.txtSoLo.Size = new System.Drawing.Size(81, 18);
            this.txtSoLo.TabIndex = 0;
            //
            // label11
            //
            this.label11.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label11.Location = new System.Drawing.Point(359, 0);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 15);
            this.label11.TabIndex = 4;
            this.label11.Text = "Ngày SX";
            //
            // dtpNSX
            //
            this.dtpNSX.CustomFormat = "dd/MM/yyyy";
            this.dtpNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNSX.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNSX.Location = new System.Drawing.Point(359, 31);
            this.dtpNSX.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpNSX.Name = "dtpNSX";
            this.dtpNSX.Size = new System.Drawing.Size(114, 25);
            this.dtpNSX.TabIndex = 5;
            //
            // label13
            //
            this.label13.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label13.Location = new System.Drawing.Point(485, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 15);
            this.label13.TabIndex = 6;
            this.label13.Text = "Hạn dùng";
            //
            // dtpHSD
            //
            this.dtpHSD.CustomFormat = "dd/MM/yyyy";
            this.dtpHSD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpHSD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHSD.Location = new System.Drawing.Point(485, 31);
            this.dtpHSD.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpHSD.Name = "dtpHSD";
            this.dtpHSD.Size = new System.Drawing.Size(114, 25);
            this.dtpHSD.TabIndex = 7;
            //
            // label14
            //
            this.label14.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label14.Location = new System.Drawing.Point(611, 0);
            this.label14.Margin = new System.Windows.Forms.Padding(0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(52, 15);
            this.label14.TabIndex = 8;
            this.label14.Text = "Số lượng";
            //
            // nudSoLuong
            //
            this.nudSoLuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudSoLuong.Location = new System.Drawing.Point(611, 31);
            this.nudSoLuong.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(81, 25);
            this.nudSoLuong.TabIndex = 9;
            //
            // label15
            //
            this.label15.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label15.Location = new System.Drawing.Point(704, 0);
            this.label15.Margin = new System.Windows.Forms.Padding(0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 15);
            this.label15.TabIndex = 10;
            this.label15.Text = "Giá nhập";
            //
            // pnlGiaNhap
            //
            this.pnlGiaNhap.Controls.Add(this.txtGiaNhap);
            this.pnlGiaNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGiaNhap.Location = new System.Drawing.Point(704, 22);
            this.pnlGiaNhap.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlGiaNhap.Name = "pnlGiaNhap";
            this.pnlGiaNhap.Size = new System.Drawing.Size(105, 42);
            this.pnlGiaNhap.TabIndex = 11;
            //
            // txtGiaNhap
            //
            this.txtGiaNhap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGiaNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGiaNhap.Location = new System.Drawing.Point(12, 10);
            this.txtGiaNhap.Name = "txtGiaNhap";
            this.txtGiaNhap.Size = new System.Drawing.Size(81, 18);
            this.txtGiaNhap.TabIndex = 0;
            this.txtGiaNhap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // btnThemDong
            //
            this.btnThemDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemDong.Kind = VPharma.GUI.ThemeManager.ButtonKind.Tonal;
            this.btnThemDong.Location = new System.Drawing.Point(938, 22);
            this.btnThemDong.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(120, 40);
            this.btnThemDong.TabIndex = 12;
            this.btnThemDong.Text = "+ Thêm dòng";
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            //
            // btnXoaDong
            //
            this.btnXoaDong.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaDong.Location = new System.Drawing.Point(938, 0);
            this.btnXoaDong.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(120, 22);
            this.btnXoaDong.TabIndex = 13;
            this.btnXoaDong.TabStop = false;
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.Visible = false;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            //
            // pnlKhoangCach2
            //
            this.pnlKhoangCach2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach2.Location = new System.Drawing.Point(0, 276);
            this.pnlKhoangCach2.Name = "pnlKhoangCach2";
            this.pnlKhoangCach2.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach2.TabIndex = 3;
            //
            // groupBox3
            //
            this.groupBox3.Controls.Add(this.dgvChiTiet);
            this.groupBox3.Controls.Add(this.pnlBottom);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 288);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1090, 362);
            this.groupBox3.TabIndex = 4;
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.CotTien = "GiaNhap,ThanhTien";
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(16, 16);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.Size = new System.Drawing.Size(1058, 274);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTiet_CellContentClick);
            //
            // pnlBottom
            //
            this.pnlBottom.Controls.Add(this.lblGhiChuHSD);
            this.pnlBottom.Controls.Add(this.lblTongTienTitle);
            this.pnlBottom.Controls.Add(this.lblTongTien);
            this.pnlBottom.Controls.Add(this.btnPhieuMoi);
            this.pnlBottom.Controls.Add(this.btnHuyBo);
            this.pnlBottom.Controls.Add(this.btnLuuPhieu);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(16, 290);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1058, 56);
            this.pnlBottom.TabIndex = 1;
            //
            // lblGhiChuHSD
            //
            this.lblGhiChuHSD.Icon = VPharma.GUI.VIcon.Lich;
            this.lblGhiChuHSD.Location = new System.Drawing.Point(0, 24);
            this.lblGhiChuHSD.Name = "lblGhiChuHSD";
            this.lblGhiChuHSD.Nen = VPharma.GUI.VNenChip.GhiChuChuY;
            this.lblGhiChuHSD.Size = new System.Drawing.Size(240, 24);
            this.lblGhiChuHSD.TabIndex = 0;
            this.lblGhiChuHSD.Text = "Lô phải còn hạn ít nhất 180 ngày.";
            //
            // lblTongTienTitle
            //
            this.lblTongTienTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongTienTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblTongTienTitle.Location = new System.Drawing.Point(452, 26);
            this.lblTongTienTitle.Name = "lblTongTienTitle";
            this.lblTongTienTitle.Size = new System.Drawing.Size(66, 20);
            this.lblTongTienTitle.TabIndex = 1;
            this.lblTongTienTitle.Text = "Tổng tiền";
            //
            // lblTongTien
            //
            this.lblTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongTien.AutoSize = false;
            this.lblTongTien.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblTongTien.Location = new System.Drawing.Point(522, 16);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(150, 40);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnPhieuMoi
            //
            this.btnPhieuMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPhieuMoi.Location = new System.Drawing.Point(680, 16);
            this.btnPhieuMoi.Name = "btnPhieuMoi";
            this.btnPhieuMoi.Size = new System.Drawing.Size(110, 40);
            this.btnPhieuMoi.TabIndex = 3;
            this.btnPhieuMoi.Text = "Phiếu mới";
            this.btnPhieuMoi.Click += new System.EventHandler(this.btnPhieuMoi_Click);
            //
            // btnHuyBo
            //
            this.btnHuyBo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuyBo.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnHuyBo.Location = new System.Drawing.Point(800, 16);
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.Size = new System.Drawing.Size(110, 40);
            this.btnHuyBo.TabIndex = 4;
            this.btnHuyBo.Text = "Hủy phiếu";
            this.btnHuyBo.Click += new System.EventHandler(this.btnHuyBo_Click);
            //
            // btnLuuPhieu
            //
            this.btnLuuPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuPhieu.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuPhieu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuPhieu.Location = new System.Drawing.Point(920, 16);
            this.btnLuuPhieu.Name = "btnLuuPhieu";
            this.btnLuuPhieu.Size = new System.Drawing.Size(138, 40);
            this.btnLuuPhieu.TabIndex = 5;
            this.btnLuuPhieu.Text = "Lưu phiếu";
            this.btnLuuPhieu.Click += new System.EventHandler(this.btnLuuPhieu_Click);
            //
            // FrmNhapKho
            //
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.pnlKhoangCach2);
            this.Controls.Add(this.grpDong);
            this.Controls.Add(this.pnlKhoangCach1);
            this.Controls.Add(this.grpPhieu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmNhapKho";
            this.Text = "Lập phiếu nhập kho";
            this.Load += new System.EventHandler(this.FrmNhapKho_Load);
            this.grpPhieu.ResumeLayout(false);
            this.tlpPhieu.ResumeLayout(false);
            this.pnlSoPhieu.ResumeLayout(false);
            this.pnlSoPhieu.PerformLayout();
            this.pnlSoHoaDonNCC.ResumeLayout(false);
            this.pnlSoHoaDonNCC.PerformLayout();
            this.pnlGhiChu.ResumeLayout(false);
            this.pnlGhiChu.PerformLayout();
            this.grpDong.ResumeLayout(false);
            this.tlpDong.ResumeLayout(false);
            this.pnlSoLo.ResumeLayout(false);
            this.pnlSoLo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.pnlGiaNhap.ResumeLayout(false);
            this.pnlGiaNhap.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VCard grpPhieu;
        private System.Windows.Forms.TableLayoutPanel tlpPhieu;
        private VPharma.GUI.VTitle label4;
        private VPharma.GUI.VInputPanel pnlSoPhieu;
        private System.Windows.Forms.TextBox txtSoPhieu;
        private VPharma.GUI.VTitle label9;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private VPharma.GUI.VTitle label5;
        private System.Windows.Forms.ComboBox cboNCC;
        private VPharma.GUI.VTitle label7;
        private VPharma.GUI.VInputPanel pnlSoHoaDonNCC;
        private System.Windows.Forms.TextBox txtSoHoaDonNCC;
        private VPharma.GUI.VTitle label6;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private VPharma.GUI.VTitle label8;
        private VPharma.GUI.VInputPanel pnlGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Panel pnlKhoangCach1;
        private VPharma.GUI.VCard grpDong;
        private System.Windows.Forms.TableLayoutPanel tlpDong;
        private VPharma.GUI.VTitle label10;
        private System.Windows.Forms.ComboBox cboSanPham;
        private VPharma.GUI.VTitle label12;
        private VPharma.GUI.VInputPanel pnlSoLo;
        private System.Windows.Forms.TextBox txtSoLo;
        private VPharma.GUI.VTitle label11;
        private System.Windows.Forms.DateTimePicker dtpNSX;
        private VPharma.GUI.VTitle label13;
        private System.Windows.Forms.DateTimePicker dtpHSD;
        private VPharma.GUI.VTitle label14;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private VPharma.GUI.VTitle label15;
        private VPharma.GUI.VInputPanel pnlGiaNhap;
        private System.Windows.Forms.TextBox txtGiaNhap;
        private VPharma.GUI.VButton btnThemDong;
        private VPharma.GUI.VButton btnXoaDong;
        private System.Windows.Forms.Panel pnlKhoangCach2;
        private VPharma.GUI.VCard groupBox3;
        private VPharma.GUI.VGrid dgvChiTiet;
        private System.Windows.Forms.Panel pnlBottom;
        private VPharma.GUI.VChip lblGhiChuHSD;
        private VPharma.GUI.VTitle lblTongTienTitle;
        private VPharma.GUI.VTitle lblTongTien;
        private VPharma.GUI.VButton btnPhieuMoi;
        private VPharma.GUI.VButton btnHuyBo;
        private VPharma.GUI.VButton btnLuuPhieu;
    }
}
