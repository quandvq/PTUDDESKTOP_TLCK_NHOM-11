namespace VPharma.GUI.Kho
{
    partial class FrmXuatHuy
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
            this.groupBox1 = new VPharma.GUI.VCard();
            this.tlpPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new VPharma.GUI.VTitle();
            this.pnlSoPhieu = new VPharma.GUI.VInputPanel();
            this.txtSoPhieu = new System.Windows.Forms.TextBox();
            this.label4 = new VPharma.GUI.VTitle();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.label5 = new VPharma.GUI.VTitle();
            this.pnlGhiChu = new VPharma.GUI.VInputPanel();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.pnlKhoangCach1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new VPharma.GUI.VCard();
            this.tlpDong = new System.Windows.Forms.TableLayoutPanel();
            this.label7 = new VPharma.GUI.VTitle();
            this.cboLoHang = new System.Windows.Forms.ComboBox();
            this.label8 = new VPharma.GUI.VTitle();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.label9 = new VPharma.GUI.VTitle();
            this.cboLyDo = new System.Windows.Forms.ComboBox();
            this.btnThemDong = new VPharma.GUI.VButton();
            this.btnLayLoHetHan = new VPharma.GUI.VButton();
            this.pnlKhoangCach2 = new System.Windows.Forms.Panel();
            this.pnlDanhSach = new VPharma.GUI.VCard();
            this.dgvChiTiet = new VPharma.GUI.VGrid();
            this.colLo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.olGiaTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLyDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.label10 = new VPharma.GUI.VTitle();
            this.lblTongGiaTri = new System.Windows.Forms.Label();
            this.btnPhieuMoi = new VPharma.GUI.VButton();
            this.btnLuuPhieu = new VPharma.GUI.VButton();
            this.groupBox1.SuspendLayout();
            this.tlpPhieu.SuspendLayout();
            this.pnlSoPhieu.SuspendLayout();
            this.pnlGhiChu.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tlpDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tlpPhieu);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1090, 132);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TieuDe = "Đầu phiếu";
            // 
            // tlpPhieu
            // 
            this.tlpPhieu.ColumnCount = 3;
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpPhieu.Controls.Add(this.label3, 0, 0);
            this.tlpPhieu.Controls.Add(this.pnlSoPhieu, 0, 1);
            this.tlpPhieu.Controls.Add(this.label4, 1, 0);
            this.tlpPhieu.Controls.Add(this.dtpNgayLap, 1, 1);
            this.tlpPhieu.Controls.Add(this.label5, 2, 0);
            this.tlpPhieu.Controls.Add(this.pnlGhiChu, 2, 1);
            this.tlpPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPhieu.Location = new System.Drawing.Point(16, 52);
            this.tlpPhieu.Name = "tlpPhieu";
            this.tlpPhieu.RowCount = 2;
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhieu.Size = new System.Drawing.Size(1058, 64);
            this.tlpPhieu.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Số phiếu";
            // 
            // pnlSoPhieu
            // 
            this.pnlSoPhieu.Controls.Add(this.txtSoPhieu);
            this.pnlSoPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoPhieu.Location = new System.Drawing.Point(0, 22);
            this.pnlSoPhieu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSoPhieu.Name = "pnlSoPhieu";
            this.pnlSoPhieu.Size = new System.Drawing.Size(340, 42);
            this.pnlSoPhieu.TabIndex = 1;
            // 
            // txtSoPhieu
            // 
            this.txtSoPhieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoPhieu.Location = new System.Drawing.Point(12, 10);
            this.txtSoPhieu.Name = "txtSoPhieu";
            this.txtSoPhieu.ReadOnly = true;
            this.txtSoPhieu.Size = new System.Drawing.Size(316, 18);
            this.txtSoPhieu.TabIndex = 0;
            this.txtSoPhieu.TabStop = false;
            // 
            // label4
            // 
            this.label4.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label4.Location = new System.Drawing.Point(352, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Ngày lập";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLap.Location = new System.Drawing.Point(352, 31);
            this.dtpNgayLap.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(340, 25);
            this.dtpNgayLap.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label5.Location = new System.Drawing.Point(704, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ghi chú";
            // 
            // pnlGhiChu
            // 
            this.pnlGhiChu.Controls.Add(this.txtGhiChu);
            this.pnlGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGhiChu.Location = new System.Drawing.Point(704, 22);
            this.pnlGhiChu.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGhiChu.Name = "pnlGhiChu";
            this.pnlGhiChu.Size = new System.Drawing.Size(354, 42);
            this.pnlGhiChu.TabIndex = 5;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGhiChu.Location = new System.Drawing.Point(12, 10);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(330, 18);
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
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tlpDong);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(0, 144);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1090, 132);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TieuDe = "Thêm dòng hủy";
            // 
            // tlpDong
            // 
            this.tlpDong.ColumnCount = 5;
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpDong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tlpDong.Controls.Add(this.label7, 0, 0);
            this.tlpDong.Controls.Add(this.cboLoHang, 0, 1);
            this.tlpDong.Controls.Add(this.label8, 1, 0);
            this.tlpDong.Controls.Add(this.nudSoLuong, 1, 1);
            this.tlpDong.Controls.Add(this.label9, 2, 0);
            this.tlpDong.Controls.Add(this.cboLyDo, 2, 1);
            this.tlpDong.Controls.Add(this.btnThemDong, 3, 1);
            this.tlpDong.Controls.Add(this.btnLayLoHetHan, 4, 1);
            this.tlpDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDong.Location = new System.Drawing.Point(16, 52);
            this.tlpDong.Name = "tlpDong";
            this.tlpDong.RowCount = 2;
            this.tlpDong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpDong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDong.Size = new System.Drawing.Size(1058, 64);
            this.tlpDong.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "Lô hàng";
            // 
            // cboLoHang
            // 
            this.cboLoHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLoHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoHang.FormattingEnabled = true;
            this.cboLoHang.Location = new System.Drawing.Point(0, 31);
            this.cboLoHang.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboLoHang.Name = "cboLoHang";
            this.cboLoHang.Size = new System.Drawing.Size(286, 25);
            this.cboLoHang.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label8.Location = new System.Drawing.Point(298, 0);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Số lượng";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudSoLuong.Location = new System.Drawing.Point(298, 31);
            this.nudSoLuong.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(137, 25);
            this.nudSoLuong.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label9.Location = new System.Drawing.Point(447, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(33, 15);
            this.label9.TabIndex = 4;
            this.label9.Text = "Lý do";
            // 
            // cboLyDo
            // 
            this.cboLyDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLyDo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLyDo.FormattingEnabled = true;
            this.cboLyDo.Location = new System.Drawing.Point(447, 31);
            this.cboLyDo.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.cboLyDo.Name = "cboLyDo";
            this.cboLyDo.Size = new System.Drawing.Size(287, 25);
            this.cboLyDo.TabIndex = 5;
            // 
            // btnThemDong
            // 
            this.btnThemDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemDong.Kind = VPharma.GUI.ThemeManager.ButtonKind.Tonal;
            this.btnThemDong.Location = new System.Drawing.Point(746, 23);
            this.btnThemDong.Margin = new System.Windows.Forms.Padding(0, 1, 12, 1);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(128, 40);
            this.btnThemDong.TabIndex = 6;
            this.btnThemDong.Text = "+ Thêm dòng";
            // 
            // btnLayLoHetHan
            // 
            this.btnLayLoHetHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLayLoHetHan.Kind = VPharma.GUI.ThemeManager.ButtonKind.Warning;
            this.btnLayLoHetHan.Location = new System.Drawing.Point(886, 23);
            this.btnLayLoHetHan.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnLayLoHetHan.Name = "btnLayLoHetHan";
            this.btnLayLoHetHan.Size = new System.Drawing.Size(172, 40);
            this.btnLayLoHetHan.TabIndex = 7;
            this.btnLayLoHetHan.Text = "Lấy các lô hết hạn";
            // 
            // pnlKhoangCach2
            // 
            this.pnlKhoangCach2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach2.Location = new System.Drawing.Point(0, 276);
            this.pnlKhoangCach2.Name = "pnlKhoangCach2";
            this.pnlKhoangCach2.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach2.TabIndex = 3;
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.Controls.Add(this.dgvChiTiet);
            this.pnlDanhSach.Controls.Add(this.pnlBottom);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 288);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1090, 362);
            this.pnlDanhSach.TabIndex = 4;
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLo,
            this.colSanPham,
            this.colHanDung,
            this.colSoLuong,
            this.colGiaNhap,
            this.olGiaTri,
            this.colLyDo});
            this.dgvChiTiet.CotTien = "colGiaNhap,olGiaTri";
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(16, 16);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.Size = new System.Drawing.Size(1058, 274);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvChiTiet_CellPainting);
            // 
            // colLo
            // 
            this.colLo.DataPropertyName = "SoLo";
            this.colLo.FillWeight = 12F;
            this.colLo.HeaderText = "Lô";
            this.colLo.Name = "colLo";
            this.colLo.ReadOnly = true;
            // 
            // colSanPham
            // 
            this.colSanPham.DataPropertyName = "TenSanPham";
            this.colSanPham.FillWeight = 30F;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            // 
            // colHanDung
            // 
            this.colHanDung.DataPropertyName = "HanSuDung";
            this.colHanDung.FillWeight = 13F;
            this.colHanDung.HeaderText = "Hạn dùng";
            this.colHanDung.Name = "colHanDung";
            this.colHanDung.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 9F;
            this.colSoLuong.HeaderText = "SL hủy";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colGiaNhap
            // 
            this.colGiaNhap.DataPropertyName = "GiaNhap";
            this.colGiaNhap.FillWeight = 12F;
            this.colGiaNhap.HeaderText = "Giá nhập";
            this.colGiaNhap.Name = "colGiaNhap";
            this.colGiaNhap.ReadOnly = true;
            // 
            // olGiaTri
            // 
            this.olGiaTri.DataPropertyName = "GiaTri";
            this.olGiaTri.FillWeight = 13F;
            this.olGiaTri.HeaderText = "Giá trị";
            this.olGiaTri.Name = "olGiaTri";
            this.olGiaTri.ReadOnly = true;
            // 
            // colLyDo
            // 
            this.colLyDo.DataPropertyName = "LyDo";
            this.colLyDo.FillWeight = 18F;
            this.colLyDo.HeaderText = "Lý do";
            this.colLyDo.Name = "colLyDo";
            this.colLyDo.ReadOnly = true;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.label10);
            this.pnlBottom.Controls.Add(this.lblTongGiaTri);
            this.pnlBottom.Controls.Add(this.btnPhieuMoi);
            this.pnlBottom.Controls.Add(this.btnLuuPhieu);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(16, 290);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1058, 56);
            this.pnlBottom.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.label10.Location = new System.Drawing.Point(0, 26);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Tổng giá trị hủy";
            // 
            // lblTongGiaTri
            // 
            this.lblTongGiaTri.Location = new System.Drawing.Point(118, 16);
            this.lblTongGiaTri.Name = "lblTongGiaTri";
            this.lblTongGiaTri.Size = new System.Drawing.Size(260, 40);
            this.lblTongGiaTri.TabIndex = 1;
            this.lblTongGiaTri.Text = "0 đ";
            this.lblTongGiaTri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTongGiaTri.Click += new System.EventHandler(this.lblTongGiaTri_Click);
            // 
            // btnPhieuMoi
            // 
            this.btnPhieuMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPhieuMoi.Location = new System.Drawing.Point(800, 16);
            this.btnPhieuMoi.Name = "btnPhieuMoi";
            this.btnPhieuMoi.Size = new System.Drawing.Size(110, 40);
            this.btnPhieuMoi.TabIndex = 2;
            this.btnPhieuMoi.Text = "Phiếu mới";
            // 
            // btnLuuPhieu
            // 
            this.btnLuuPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuPhieu.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuPhieu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuPhieu.Location = new System.Drawing.Point(920, 16);
            this.btnLuuPhieu.Name = "btnLuuPhieu";
            this.btnLuuPhieu.Size = new System.Drawing.Size(138, 40);
            this.btnLuuPhieu.TabIndex = 3;
            this.btnLuuPhieu.Text = "Lưu phiếu";
            // 
            // FrmXuatHuy
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlKhoangCach2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.pnlKhoangCach1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmXuatHuy";
            this.Text = "Lập phiếu xuất hủy";
            this.Load += new System.EventHandler(this.FrmXuatHuy_Load);
            this.groupBox1.ResumeLayout(false);
            this.tlpPhieu.ResumeLayout(false);
            this.pnlSoPhieu.ResumeLayout(false);
            this.pnlSoPhieu.PerformLayout();
            this.pnlGhiChu.ResumeLayout(false);
            this.pnlGhiChu.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tlpDong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VCard groupBox1;
        private System.Windows.Forms.TableLayoutPanel tlpPhieu;
        private VPharma.GUI.VTitle label3;
        private VPharma.GUI.VInputPanel pnlSoPhieu;
        private System.Windows.Forms.TextBox txtSoPhieu;
        private VPharma.GUI.VTitle label4;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private VPharma.GUI.VTitle label5;
        private VPharma.GUI.VInputPanel pnlGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Panel pnlKhoangCach1;
        private VPharma.GUI.VCard groupBox2;
        private System.Windows.Forms.TableLayoutPanel tlpDong;
        private VPharma.GUI.VTitle label7;
        private System.Windows.Forms.ComboBox cboLoHang;
        private VPharma.GUI.VTitle label8;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private VPharma.GUI.VTitle label9;
        private System.Windows.Forms.ComboBox cboLyDo;
        private VPharma.GUI.VButton btnThemDong;
        private VPharma.GUI.VButton btnLayLoHetHan;
        private System.Windows.Forms.Panel pnlKhoangCach2;
        private VPharma.GUI.VCard pnlDanhSach;
        private VPharma.GUI.VGrid dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn olGiaTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLyDo;
        private System.Windows.Forms.Panel pnlBottom;
        private VPharma.GUI.VTitle label10;
        private System.Windows.Forms.Label lblTongGiaTri;
        private VPharma.GUI.VButton btnPhieuMoi;
        private VPharma.GUI.VButton btnLuuPhieu;
    }
}