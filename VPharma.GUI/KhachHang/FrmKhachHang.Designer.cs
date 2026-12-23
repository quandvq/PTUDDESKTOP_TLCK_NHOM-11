namespace VPharma.GUI.KhachHang
{
    partial class FrmKhachHang
    {
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle styleDiem = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleLanMua = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleNgay = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleTien = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDanhSach = new VPharma.GUI.VCard();
            this.dgvKhachHang = new VPharma.GUI.VGrid();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLanMua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.pnlTimKiemNhap = new VPharma.GUI.VInputPanel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new VPharma.GUI.VButton();
            this.pnlPhanTrang = new System.Windows.Forms.Panel();
            this.btnTrangTruoc = new VPharma.GUI.VButton();
            this.lblTrang = new System.Windows.Forms.Label();
            this.btnTrangSau = new VPharma.GUI.VButton();
            this.pnlHoSo = new VPharma.GUI.VCard();
            this.lblDiem = new VPharma.GUI.VChip();
            this.pnlLichSu = new System.Windows.Forms.Panel();
            this.dgvLichSu = new VPharma.GUI.VGrid();
            this.colSoHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLichSu = new VPharma.GUI.VTitle();
            this.tlpHoSo = new System.Windows.Forms.TableLayoutPanel();
            this.lblHoTen = new VPharma.GUI.VTitle();
            this.pnlHoTen = new VPharma.GUI.VInputPanel();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new VPharma.GUI.VTitle();
            this.pnlSDT = new VPharma.GUI.VInputPanel();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new VPharma.GUI.VTitle();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new VPharma.GUI.VTitle();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblDiaChi = new VPharma.GUI.VTitle();
            this.pnlDiaChi = new VPharma.GUI.VInputPanel();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXoa = new VPharma.GUI.VButton();
            this.btnLuu = new VPharma.GUI.VButton();
            this.btnThem = new VPharma.GUI.VButton();
            this.tlpChinh.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).BeginInit();
            this.pnlTimKiem.SuspendLayout();
            this.pnlTimKiemNhap.SuspendLayout();
            this.pnlPhanTrang.SuspendLayout();
            this.pnlHoSo.SuspendLayout();
            this.pnlLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.tlpHoSo.SuspendLayout();
            this.pnlHoTen.SuspendLayout();
            this.pnlSDT.SuspendLayout();
            this.pnlDiaChi.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpChinh
            //
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpChinh.Controls.Add(this.pnlDanhSach, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlHoSo, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(0, 0);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1090, 650);
            this.tlpChinh.TabIndex = 0;
            //
            // pnlDanhSach
            //
            this.pnlDanhSach.Controls.Add(this.dgvKhachHang);
            this.pnlDanhSach.Controls.Add(this.pnlTimKiem);
            this.pnlDanhSach.Controls.Add(this.pnlPhanTrang);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 0);
            this.pnlDanhSach.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(609, 650);
            this.pnlDanhSach.TabIndex = 0;
            //
            // dgvKhachHang
            //
            this.dgvKhachHang.AllowUserToDeleteRows = false;
            this.dgvKhachHang.AutoGenerateColumns = false;
            this.dgvKhachHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHoTen,
            this.colSDT,
            this.colDiem,
            this.colLanMua});
            this.dgvKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhachHang.Location = new System.Drawing.Point(16, 68);
            this.dgvKhachHang.Name = "dgvKhachHang";
            this.dgvKhachHang.ReadOnly = true;
            this.dgvKhachHang.Size = new System.Drawing.Size(577, 510);
            this.dgvKhachHang.TabIndex = 1;
            //
            // colHoTen
            //
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 120F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            //
            // colSDT
            //
            this.colSDT.DataPropertyName = "SoDienThoai";
            this.colSDT.FillWeight = 90F;
            this.colSDT.HeaderText = "Số điện thoại";
            this.colSDT.Name = "colSDT";
            this.colSDT.ReadOnly = true;
            //
            // colDiem
            //
            styleDiem.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiem.DataPropertyName = "DiemTichLuy";
            this.colDiem.DefaultCellStyle = styleDiem;
            this.colDiem.FillWeight = 50F;
            this.colDiem.HeaderText = "Điểm";
            this.colDiem.Name = "colDiem";
            this.colDiem.ReadOnly = true;
            //
            // colLanMua
            //
            styleLanMua.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleLanMua.Format = "dd/MM/yyyy";
            styleLanMua.NullValue = "—";
            this.colLanMua.DataPropertyName = "LanMuaGanNhat";
            this.colLanMua.DefaultCellStyle = styleLanMua;
            this.colLanMua.FillWeight = 90F;
            this.colLanMua.HeaderText = "Lần mua gần nhất";
            this.colLanMua.Name = "colLanMua";
            this.colLanMua.ReadOnly = true;
            //
            // pnlTimKiem
            //
            this.pnlTimKiem.Controls.Add(this.pnlTimKiemNhap);
            this.pnlTimKiem.Controls.Add(this.btnTim);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(16, 16);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(577, 52);
            this.pnlTimKiem.TabIndex = 0;
            //
            // pnlTimKiemNhap
            //
            this.pnlTimKiemNhap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTimKiemNhap.Controls.Add(this.txtTimKiem);
            this.pnlTimKiemNhap.Icon = VPharma.GUI.VIcon.TimKiem;
            this.pnlTimKiemNhap.Location = new System.Drawing.Point(0, 0);
            this.pnlTimKiemNhap.Name = "pnlTimKiemNhap";
            this.pnlTimKiemNhap.Size = new System.Drawing.Size(485, 40);
            this.pnlTimKiemNhap.TabIndex = 0;
            //
            // txtTimKiem
            //
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimKiem.Location = new System.Drawing.Point(40, 10);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(433, 18);
            this.txtTimKiem.TabIndex = 0;
            //
            // btnTim
            //
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnTim.Location = new System.Drawing.Point(497, 0);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 40);
            this.btnTim.TabIndex = 1;
            this.btnTim.Text = "Tìm";
            //
            // pnlPhanTrang
            //
            this.pnlPhanTrang.Controls.Add(this.btnTrangTruoc);
            this.pnlPhanTrang.Controls.Add(this.lblTrang);
            this.pnlPhanTrang.Controls.Add(this.btnTrangSau);
            this.pnlPhanTrang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPhanTrang.Location = new System.Drawing.Point(16, 578);
            this.pnlPhanTrang.Name = "pnlPhanTrang";
            this.pnlPhanTrang.Size = new System.Drawing.Size(577, 56);
            this.pnlPhanTrang.TabIndex = 2;
            //
            // btnTrangTruoc
            //
            this.btnTrangTruoc.Location = new System.Drawing.Point(0, 16);
            this.btnTrangTruoc.Name = "btnTrangTruoc";
            this.btnTrangTruoc.Size = new System.Drawing.Size(120, 40);
            this.btnTrangTruoc.TabIndex = 0;
            this.btnTrangTruoc.Text = "‹ Trang trước";
            //
            // lblTrang
            //
            this.lblTrang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrang.Location = new System.Drawing.Point(126, 16);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new System.Drawing.Size(325, 40);
            this.lblTrang.TabIndex = 1;
            this.lblTrang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnTrangSau
            //
            this.btnTrangSau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTrangSau.Location = new System.Drawing.Point(457, 16);
            this.btnTrangSau.Name = "btnTrangSau";
            this.btnTrangSau.Size = new System.Drawing.Size(120, 40);
            this.btnTrangSau.TabIndex = 2;
            this.btnTrangSau.Text = "Trang sau ›";
            //
            // pnlHoSo
            //
            this.pnlHoSo.Controls.Add(this.lblDiem);
            this.pnlHoSo.Controls.Add(this.pnlLichSu);
            this.pnlHoSo.Controls.Add(this.tlpHoSo);
            this.pnlHoSo.Controls.Add(this.flpNut);
            this.pnlHoSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoSo.Location = new System.Drawing.Point(621, 0);
            this.pnlHoSo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHoSo.Name = "pnlHoSo";
            this.pnlHoSo.Size = new System.Drawing.Size(469, 650);
            this.pnlHoSo.TabIndex = 1;
            this.pnlHoSo.TieuDe = "Hồ sơ khách hàng";
            //
            // lblDiem
            //
            this.lblDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiem.Location = new System.Drawing.Point(323, 14);
            this.lblDiem.Name = "lblDiem";
            this.lblDiem.Nen = VPharma.GUI.VNenChip.Tot;
            this.lblDiem.Size = new System.Drawing.Size(130, 26);
            this.lblDiem.TabIndex = 3;
            this.lblDiem.Text = "Điểm tích lũy 0";
            //
            // pnlLichSu
            //
            this.pnlLichSu.Controls.Add(this.dgvLichSu);
            this.pnlLichSu.Controls.Add(this.lblLichSu);
            this.pnlLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLichSu.Location = new System.Drawing.Point(16, 266);
            this.pnlLichSu.Name = "pnlLichSu";
            this.pnlLichSu.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlLichSu.Size = new System.Drawing.Size(437, 312);
            this.pnlLichSu.TabIndex = 1;
            this.pnlLichSu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLichSu_Paint);
            //
            // dgvLichSu
            //
            this.dgvLichSu.AllowUserToDeleteRows = false;
            this.dgvLichSu.AutoGenerateColumns = false;
            this.dgvLichSu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSoHD,
            this.colNgay,
            this.colTongTien});
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.Location = new System.Drawing.Point(0, 44);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.Size = new System.Drawing.Size(437, 268);
            this.dgvLichSu.TabIndex = 1;
            //
            // colSoHD
            //
            this.colSoHD.DataPropertyName = "SoHoaDon";
            this.colSoHD.FillWeight = 40F;
            this.colSoHD.HeaderText = "Số HĐ";
            this.colSoHD.Name = "colSoHD";
            this.colSoHD.ReadOnly = true;
            //
            // colNgay
            //
            styleNgay.Format = "dd/MM/yyyy";
            this.colNgay.DataPropertyName = "NgayLap";
            this.colNgay.DefaultCellStyle = styleNgay;
            this.colNgay.FillWeight = 32F;
            this.colNgay.HeaderText = "Ngày";
            this.colNgay.Name = "colNgay";
            this.colNgay.ReadOnly = true;
            //
            // colTongTien
            //
            styleTien.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleTien.Format = "N0";
            this.colTongTien.DataPropertyName = "TongThanhToan";
            this.colTongTien.DefaultCellStyle = styleTien;
            this.colTongTien.FillWeight = 36F;
            this.colTongTien.HeaderText = "Tổng tiền";
            this.colTongTien.Name = "colTongTien";
            this.colTongTien.ReadOnly = true;
            //
            // lblLichSu
            //
            this.lblLichSu.AutoSize = false;
            this.lblLichSu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLichSu.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblLichSu.Location = new System.Drawing.Point(0, 8);
            this.lblLichSu.Name = "lblLichSu";
            this.lblLichSu.Size = new System.Drawing.Size(437, 36);
            this.lblLichSu.TabIndex = 0;
            this.lblLichSu.Text = "Lịch sử mua";
            this.lblLichSu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tlpHoSo
            //
            this.tlpHoSo.ColumnCount = 2;
            this.tlpHoSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHoSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHoSo.Controls.Add(this.lblHoTen, 0, 0);
            this.tlpHoSo.Controls.Add(this.pnlHoTen, 0, 1);
            this.tlpHoSo.Controls.Add(this.lblSDT, 0, 2);
            this.tlpHoSo.Controls.Add(this.pnlSDT, 0, 3);
            this.tlpHoSo.Controls.Add(this.lblNgaySinh, 1, 2);
            this.tlpHoSo.Controls.Add(this.dtpNgaySinh, 1, 3);
            this.tlpHoSo.Controls.Add(this.lblGioiTinh, 0, 4);
            this.tlpHoSo.Controls.Add(this.cboGioiTinh, 0, 5);
            this.tlpHoSo.Controls.Add(this.lblDiaChi, 1, 4);
            this.tlpHoSo.Controls.Add(this.pnlDiaChi, 1, 5);
            this.tlpHoSo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpHoSo.Location = new System.Drawing.Point(16, 52);
            this.tlpHoSo.Name = "tlpHoSo";
            this.tlpHoSo.RowCount = 6;
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpHoSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpHoSo.Size = new System.Drawing.Size(437, 216);
            this.tlpHoSo.TabIndex = 0;
            //
            // lblHoTen
            //
            this.lblHoTen.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblHoTen.Location = new System.Drawing.Point(0, 4);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(41, 15);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên";
            //
            // pnlHoTen
            //
            this.tlpHoSo.SetColumnSpan(this.pnlHoTen, 2);
            this.pnlHoTen.Controls.Add(this.txtHoTen);
            this.pnlHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoTen.Location = new System.Drawing.Point(0, 22);
            this.pnlHoTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlHoTen.Name = "pnlHoTen";
            this.pnlHoTen.Size = new System.Drawing.Size(437, 40);
            this.pnlHoTen.TabIndex = 1;
            //
            // txtHoTen
            //
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHoTen.Location = new System.Drawing.Point(12, 10);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(413, 18);
            this.txtHoTen.TabIndex = 0;
            //
            // lblSDT
            //
            this.lblSDT.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSDT.Location = new System.Drawing.Point(0, 76);
            this.lblSDT.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(77, 15);
            this.lblSDT.TabIndex = 2;
            this.lblSDT.Text = "Số điện thoại";
            //
            // pnlSDT
            //
            this.pnlSDT.Controls.Add(this.txtSDT);
            this.pnlSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSDT.Location = new System.Drawing.Point(0, 94);
            this.pnlSDT.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.pnlSDT.Name = "pnlSDT";
            this.pnlSDT.Size = new System.Drawing.Size(210, 40);
            this.pnlSDT.TabIndex = 3;
            //
            // txtSDT
            //
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDT.Location = new System.Drawing.Point(12, 10);
            this.txtSDT.MaxLength = 10;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(186, 18);
            this.txtSDT.TabIndex = 0;
            //
            // lblNgaySinh
            //
            this.lblNgaySinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgaySinh.Location = new System.Drawing.Point(226, 76);
            this.lblNgaySinh.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(58, 15);
            this.lblNgaySinh.TabIndex = 4;
            this.lblNgaySinh.Text = "Ngày sinh";
            //
            // dtpNgaySinh
            //
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(226, 102);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(8, 8, 0, 10);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(211, 25);
            this.dtpNgaySinh.TabIndex = 5;
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblGioiTinh.Location = new System.Drawing.Point(0, 148);
            this.lblGioiTinh.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(52, 15);
            this.lblGioiTinh.TabIndex = 6;
            this.lblGioiTinh.Text = "Giới tính";
            //
            // cboGioiTinh
            //
            this.cboGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "(Không chọn)",
            "Nam",
            "Nữ"});
            this.cboGioiTinh.Location = new System.Drawing.Point(0, 174);
            this.cboGioiTinh.Margin = new System.Windows.Forms.Padding(0, 8, 8, 10);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(210, 25);
            this.cboGioiTinh.TabIndex = 7;
            //
            // lblDiaChi
            //
            this.lblDiaChi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDiaChi.Location = new System.Drawing.Point(226, 148);
            this.lblDiaChi.Margin = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(44, 15);
            this.lblDiaChi.TabIndex = 8;
            this.lblDiaChi.Text = "Địa chỉ";
            //
            // pnlDiaChi
            //
            this.pnlDiaChi.Controls.Add(this.txtDiaChi);
            this.pnlDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiaChi.Location = new System.Drawing.Point(226, 166);
            this.pnlDiaChi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            this.pnlDiaChi.Name = "pnlDiaChi";
            this.pnlDiaChi.Size = new System.Drawing.Size(211, 40);
            this.pnlDiaChi.TabIndex = 9;
            //
            // txtDiaChi
            //
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiaChi.Location = new System.Drawing.Point(12, 10);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(187, 18);
            this.txtDiaChi.TabIndex = 0;
            //
            // flpNut
            //
            this.flpNut.Controls.Add(this.btnXoa);
            this.flpNut.Controls.Add(this.btnLuu);
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Location = new System.Drawing.Point(16, 578);
            this.flpNut.Name = "flpNut";
            this.flpNut.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpNut.Size = new System.Drawing.Size(437, 56);
            this.flpNut.TabIndex = 2;
            this.flpNut.WrapContents = false;
            //
            // btnXoa
            //
            this.btnXoa.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoa.Location = new System.Drawing.Point(357, 16);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(80, 40);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            //
            // btnLuu
            //
            this.btnLuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuu.Location = new System.Drawing.Point(267, 16);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(80, 40);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu";
            //
            // btnThem
            //
            this.btnThem.Location = new System.Drawing.Point(147, 16);
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 40);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm mới";
            //
            // FrmKhachHang
            //
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmKhachHang";
            this.Text = "Quản lý khách hàng";
            this.tlpChinh.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).EndInit();
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiemNhap.ResumeLayout(false);
            this.pnlTimKiemNhap.PerformLayout();
            this.pnlPhanTrang.ResumeLayout(false);
            this.pnlHoSo.ResumeLayout(false);
            this.pnlLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.tlpHoSo.ResumeLayout(false);
            this.pnlHoTen.ResumeLayout(false);
            this.pnlHoTen.PerformLayout();
            this.pnlSDT.ResumeLayout(false);
            this.pnlSDT.PerformLayout();
            this.pnlDiaChi.ResumeLayout(false);
            this.pnlDiaChi.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private VPharma.GUI.VCard pnlDanhSach;
        private System.Windows.Forms.Panel pnlTimKiem;
        private VPharma.GUI.VInputPanel pnlTimKiemNhap;
        private System.Windows.Forms.TextBox txtTimKiem;
        private VPharma.GUI.VButton btnTim;
        private VPharma.GUI.VGrid dgvKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLanMua;
        private System.Windows.Forms.Panel pnlPhanTrang;
        private VPharma.GUI.VButton btnTrangTruoc;
        private System.Windows.Forms.Label lblTrang;
        private VPharma.GUI.VButton btnTrangSau;
        private VPharma.GUI.VCard pnlHoSo;
        private VPharma.GUI.VChip lblDiem;
        private System.Windows.Forms.TableLayoutPanel tlpHoSo;
        private VPharma.GUI.VTitle lblHoTen;
        private VPharma.GUI.VInputPanel pnlHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private VPharma.GUI.VTitle lblSDT;
        private VPharma.GUI.VInputPanel pnlSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private VPharma.GUI.VTitle lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private VPharma.GUI.VTitle lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private VPharma.GUI.VTitle lblDiaChi;
        private VPharma.GUI.VInputPanel pnlDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Panel pnlLichSu;
        private VPharma.GUI.VTitle lblLichSu;
        private VPharma.GUI.VGrid dgvLichSu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private VPharma.GUI.VButton btnThem;
        private VPharma.GUI.VButton btnLuu;
        private VPharma.GUI.VButton btnXoa;
    }
}
