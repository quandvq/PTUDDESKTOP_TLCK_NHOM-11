namespace VPharma.GUI.BanHang
{
    partial class FrmBanHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGioHang = new VPharma.GUI.VCard();
            this.dgvGioHang = new VPharma.GUI.VGrid();
            this.pnlTopSearch = new System.Windows.Forms.Panel();
            this.btnScan = new VPharma.GUI.VButton();
            this.pnlTimSP = new VPharma.GUI.VInputPanel();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.btnThemSP = new VPharma.GUI.VButton();
            this.pnlKeDon = new System.Windows.Forms.Panel();
            this.chkXacNhanKeDon = new System.Windows.Forms.CheckBox();
            this.pnlKeDonInfo = new VPharma.GUI.VInfoBox();
            this.flpNutDon = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDonMoi = new VPharma.GUI.VButton();
            this.btnHuyDon = new VPharma.GUI.VButton();
            this.tlpPhai = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKhachHang = new VPharma.GUI.VCard();
            this.pnlSDTKH = new VPharma.GUI.VInputPanel();
            this.txtSDTKH = new System.Windows.Forms.TextBox();
            this.btnTimKH = new VPharma.GUI.VButton();
            this.btnKhachMoi = new VPharma.GUI.VButton();
            this.lblTenKH = new VPharma.GUI.VChip();
            this.pnlKhuyenMai = new VPharma.GUI.VCard();
            this.lblKMInfo = new VPharma.GUI.VInfoBox();
            this.pnlMaVoucher = new VPharma.GUI.VInputPanel();
            this.txtMaVoucher = new System.Windows.Forms.TextBox();
            this.btnApDungVoucher = new VPharma.GUI.VButton();
            this.pnlThanhToan = new VPharma.GUI.VCard();
            this.lblTongTienHangTitle = new System.Windows.Forms.Label();
            this.lblTongTienHang = new System.Windows.Forms.Label();
            this.lblTienGiamTitle = new System.Windows.Forms.Label();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblKhachPhaiTraTitle = new VPharma.GUI.VTitle();
            this.lblKhachPhaiTra = new System.Windows.Forms.Label();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.lblKhachDuaTitle = new VPharma.GUI.VTitle();
            this.pnlKhachDua = new VPharma.GUI.VInputPanel();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblTienThoiTitle = new VPharma.GUI.VTitle();
            this.lblTienThoi = new System.Windows.Forms.Label();
            this.btnInHoaDon = new VPharma.GUI.VButton();
            this.btnThanhToan = new VPharma.GUI.VButton();
            this.goiYSanPham = new VPharma.GUI.VGoiYTimKiem(this.components);
            this.tlpChinh.SuspendLayout();
            this.pnlGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlTopSearch.SuspendLayout();
            this.pnlTimSP.SuspendLayout();
            this.pnlKeDon.SuspendLayout();
            this.flpNutDon.SuspendLayout();
            this.tlpPhai.SuspendLayout();
            this.pnlKhachHang.SuspendLayout();
            this.pnlSDTKH.SuspendLayout();
            this.pnlKhuyenMai.SuspendLayout();
            this.pnlMaVoucher.SuspendLayout();
            this.pnlThanhToan.SuspendLayout();
            this.pnlKhachDua.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpChinh
            // 
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 352F));
            this.tlpChinh.Controls.Add(this.pnlGioHang, 0, 0);
            this.tlpChinh.Controls.Add(this.tlpPhai, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(0, 0);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1090, 650);
            this.tlpChinh.TabIndex = 0;
            // 
            // pnlGioHang
            // 
            this.pnlGioHang.Controls.Add(this.dgvGioHang);
            this.pnlGioHang.Controls.Add(this.pnlTopSearch);
            this.pnlGioHang.Controls.Add(this.pnlKeDon);
            this.pnlGioHang.Controls.Add(this.flpNutDon);
            this.pnlGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGioHang.Location = new System.Drawing.Point(0, 0);
            this.pnlGioHang.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlGioHang.Name = "pnlGioHang";
            this.pnlGioHang.Size = new System.Drawing.Size(726, 650);
            this.pnlGioHang.TabIndex = 0;
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.CotTien = "DonGia,Giam,ThanhTien";
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.Location = new System.Drawing.Point(16, 68);
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersWidth = 82;
            this.dgvGioHang.Size = new System.Drawing.Size(694, 418);
            this.dgvGioHang.TabIndex = 1;
            this.dgvGioHang.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvGioHang_CellPainting);
            // 
            // pnlTopSearch
            // 
            this.pnlTopSearch.Controls.Add(this.btnScan);
            this.pnlTopSearch.Controls.Add(this.pnlTimSP);
            this.pnlTopSearch.Controls.Add(this.btnThemSP);
            this.pnlTopSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopSearch.Location = new System.Drawing.Point(16, 16);
            this.pnlTopSearch.Name = "pnlTopSearch";
            this.pnlTopSearch.Size = new System.Drawing.Size(694, 52);
            this.pnlTopSearch.TabIndex = 0;
            // 
            // btnScan
            // 
            this.btnScan.Icon = VPharma.GUI.VIcon.QuetMa;
            this.btnScan.Location = new System.Drawing.Point(0, 0);
            this.btnScan.Name = "btnScan";
            this.btnScan.Padding = new System.Windows.Forms.Padding(0);
            this.btnScan.Size = new System.Drawing.Size(40, 40);
            this.btnScan.TabIndex = 0;
            this.btnScan.TabStop = false;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // pnlTimSP
            // 
            this.pnlTimSP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTimSP.Controls.Add(this.txtTimSP);
            this.pnlTimSP.Icon = VPharma.GUI.VIcon.TimKiem;
            this.pnlTimSP.Location = new System.Drawing.Point(48, 0);
            this.pnlTimSP.Name = "pnlTimSP";
            this.pnlTimSP.Size = new System.Drawing.Size(528, 40);
            this.pnlTimSP.TabIndex = 1;
            // 
            // txtTimSP
            // 
            this.txtTimSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtTimSP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimSP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimSP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTimSP.Location = new System.Drawing.Point(40, 1);
            this.txtTimSP.Name = "txtTimSP";
            this.txtTimSP.Size = new System.Drawing.Size(476, 36);
            this.txtTimSP.TabIndex = 0;
            this.txtTimSP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimSP_KeyDown);
            // 
            // btnThemSP
            // 
            this.btnThemSP.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemSP.Icon = VPharma.GUI.VIcon.Them;
            this.btnThemSP.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnThemSP.Location = new System.Drawing.Point(584, 0);
            this.btnThemSP.Name = "btnThemSP";
            this.btnThemSP.Size = new System.Drawing.Size(110, 40);
            this.btnThemSP.TabIndex = 2;
            this.btnThemSP.Text = "Thêm";
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);
            // 
            // pnlKeDon
            // 
            this.pnlKeDon.Controls.Add(this.chkXacNhanKeDon);
            this.pnlKeDon.Controls.Add(this.pnlKeDonInfo);
            this.pnlKeDon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKeDon.Location = new System.Drawing.Point(16, 486);
            this.pnlKeDon.Name = "pnlKeDon";
            this.pnlKeDon.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlKeDon.Size = new System.Drawing.Size(694, 92);
            this.pnlKeDon.TabIndex = 2;
            this.pnlKeDon.Visible = false;
            // 
            // chkXacNhanKeDon
            // 
            this.chkXacNhanKeDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkXacNhanKeDon.Location = new System.Drawing.Point(0, 60);
            this.chkXacNhanKeDon.Name = "chkXacNhanKeDon";
            this.chkXacNhanKeDon.Padding = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.chkXacNhanKeDon.Size = new System.Drawing.Size(694, 30);
            this.chkXacNhanKeDon.TabIndex = 1;
            this.chkXacNhanKeDon.Text = "Đã kiểm tra đơn thuốc của bác sĩ";
            this.chkXacNhanKeDon.CheckedChanged += new System.EventHandler(this.chkXacNhanKeDon_CheckedChanged);
            // 
            // pnlKeDonInfo
            // 
            this.pnlKeDonInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKeDonInfo.Loai = VPharma.GUI.VLoaiInfo.ChuY;
            this.pnlKeDonInfo.Location = new System.Drawing.Point(0, 12);
            this.pnlKeDonInfo.Name = "pnlKeDonInfo";
            this.pnlKeDonInfo.NoiDung = "Đơn có thuốc kê đơn. Cần xác nhận đã kiểm tra đơn thuốc trước khi thanh toán.";
            this.pnlKeDonInfo.Size = new System.Drawing.Size(694, 48);
            this.pnlKeDonInfo.TabIndex = 0;
            // 
            // flpNutDon
            // 
            this.flpNutDon.Controls.Add(this.btnDonMoi);
            this.flpNutDon.Controls.Add(this.btnHuyDon);
            this.flpNutDon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNutDon.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutDon.Location = new System.Drawing.Point(16, 578);
            this.flpNutDon.Name = "flpNutDon";
            this.flpNutDon.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutDon.Size = new System.Drawing.Size(694, 56);
            this.flpNutDon.TabIndex = 3;
            this.flpNutDon.WrapContents = false;
            // 
            // btnDonMoi
            // 
            this.btnDonMoi.Location = new System.Drawing.Point(584, 12);
            this.btnDonMoi.Margin = new System.Windows.Forms.Padding(0);
            this.btnDonMoi.Name = "btnDonMoi";
            this.btnDonMoi.Size = new System.Drawing.Size(110, 40);
            this.btnDonMoi.TabIndex = 1;
            this.btnDonMoi.Text = "Đơn mới";
            this.btnDonMoi.Click += new System.EventHandler(this.btnDonMoi_Click);
            // 
            // btnHuyDon
            // 
            this.btnHuyDon.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnHuyDon.Location = new System.Drawing.Point(462, 12);
            this.btnHuyDon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(110, 40);
            this.btnHuyDon.TabIndex = 0;
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Click += new System.EventHandler(this.btnDonMoi_Click);
            // 
            // tlpPhai
            // 
            this.tlpPhai.AutoScroll = true;
            this.tlpPhai.ColumnCount = 1;
            this.tlpPhai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhai.Controls.Add(this.pnlKhachHang, 0, 0);
            this.tlpPhai.Controls.Add(this.pnlKhuyenMai, 0, 1);
            this.tlpPhai.Controls.Add(this.pnlThanhToan, 0, 2);
            this.tlpPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPhai.Location = new System.Drawing.Point(738, 0);
            this.tlpPhai.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPhai.Name = "tlpPhai";
            this.tlpPhai.RowCount = 4;
            this.tlpPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tlpPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tlpPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tlpPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhai.Size = new System.Drawing.Size(352, 650);
            this.tlpPhai.TabIndex = 1;
            // 
            // pnlKhachHang
            // 
            this.pnlKhachHang.Controls.Add(this.pnlSDTKH);
            this.pnlKhachHang.Controls.Add(this.btnTimKH);
            this.pnlKhachHang.Controls.Add(this.btnKhachMoi);
            this.pnlKhachHang.Controls.Add(this.lblTenKH);
            this.pnlKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhachHang.Location = new System.Drawing.Point(0, 0);
            this.pnlKhachHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlKhachHang.Name = "pnlKhachHang";
            this.pnlKhachHang.Size = new System.Drawing.Size(352, 136);
            this.pnlKhachHang.TabIndex = 0;
            this.pnlKhachHang.TieuDe = "Khách hàng";
            // 
            // pnlSDTKH
            // 
            this.pnlSDTKH.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSDTKH.Controls.Add(this.txtSDTKH);
            this.pnlSDTKH.Icon = VPharma.GUI.VIcon.DienThoai;
            this.pnlSDTKH.Location = new System.Drawing.Point(16, 52);
            this.pnlSDTKH.Name = "pnlSDTKH";
            this.pnlSDTKH.Size = new System.Drawing.Size(148, 36);
            this.pnlSDTKH.TabIndex = 0;
            // 
            // txtSDTKH
            // 
            this.txtSDTKH.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtSDTKH.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSDTKH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDTKH.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSDTKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtSDTKH.Location = new System.Drawing.Point(40, 0);
            this.txtSDTKH.Name = "txtSDTKH";
            this.txtSDTKH.Size = new System.Drawing.Size(96, 36);
            this.txtSDTKH.TabIndex = 0;
            // 
            // btnTimKH
            // 
            this.btnTimKH.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKH.Location = new System.Drawing.Point(170, 52);
            this.btnTimKH.Name = "btnTimKH";
            this.btnTimKH.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnTimKH.Size = new System.Drawing.Size(58, 36);
            this.btnTimKH.TabIndex = 1;
            this.btnTimKH.Text = "Tìm";
            this.btnTimKH.Click += new System.EventHandler(this.btnTimKH_Click);
            // 
            // btnKhachMoi
            // 
            this.btnKhachMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKhachMoi.Kind = VPharma.GUI.ThemeManager.ButtonKind.Tonal;
            this.btnKhachMoi.Location = new System.Drawing.Point(234, 52);
            this.btnKhachMoi.Name = "btnKhachMoi";
            this.btnKhachMoi.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnKhachMoi.Size = new System.Drawing.Size(102, 36);
            this.btnKhachMoi.TabIndex = 2;
            this.btnKhachMoi.Text = "+ Khách mới";
            this.btnKhachMoi.Click += new System.EventHandler(this.btnKhachMoi_Click);
            // 
            // lblTenKH
            // 
            this.lblTenKH.Icon = VPharma.GUI.VIcon.The;
            this.lblTenKH.Location = new System.Drawing.Point(16, 96);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Nen = VPharma.GUI.VNenChip.TrungTinh;
            this.lblTenKH.Size = new System.Drawing.Size(157, 40);
            this.lblTenKH.TabIndex = 3;
            this.lblTenKH.Text = "Khách lẻ";
            // 
            // pnlKhuyenMai
            // 
            this.pnlKhuyenMai.Controls.Add(this.lblKMInfo);
            this.pnlKhuyenMai.Controls.Add(this.pnlMaVoucher);
            this.pnlKhuyenMai.Controls.Add(this.btnApDungVoucher);
            this.pnlKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhuyenMai.Location = new System.Drawing.Point(0, 148);
            this.pnlKhuyenMai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlKhuyenMai.Name = "pnlKhuyenMai";
            this.pnlKhuyenMai.Size = new System.Drawing.Size(352, 156);
            this.pnlKhuyenMai.TabIndex = 1;
            this.pnlKhuyenMai.TieuDe = "Khuyến mãi";
            // 
            // lblKMInfo
            // 
            this.lblKMInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKMInfo.Location = new System.Drawing.Point(16, 52);
            this.lblKMInfo.Name = "lblKMInfo";
            this.lblKMInfo.NoiDung = "Không có KM đơn hàng";
            this.lblKMInfo.Size = new System.Drawing.Size(320, 44);
            this.lblKMInfo.TabIndex = 0;
            // 
            // pnlMaVoucher
            // 
            this.pnlMaVoucher.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMaVoucher.Controls.Add(this.txtMaVoucher);
            this.pnlMaVoucher.Location = new System.Drawing.Point(16, 104);
            this.pnlMaVoucher.Name = "pnlMaVoucher";
            this.pnlMaVoucher.Size = new System.Drawing.Size(216, 36);
            this.pnlMaVoucher.TabIndex = 1;
            // 
            // txtMaVoucher
            // 
            this.txtMaVoucher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtMaVoucher.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaVoucher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaVoucher.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaVoucher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMaVoucher.Location = new System.Drawing.Point(12, 0);
            this.txtMaVoucher.Name = "txtMaVoucher";
            this.txtMaVoucher.Size = new System.Drawing.Size(192, 36);
            this.txtMaVoucher.TabIndex = 0;
            // 
            // btnApDungVoucher
            // 
            this.btnApDungVoucher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApDungVoucher.Kind = VPharma.GUI.ThemeManager.ButtonKind.Tonal;
            this.btnApDungVoucher.Location = new System.Drawing.Point(238, 104);
            this.btnApDungVoucher.Name = "btnApDungVoucher";
            this.btnApDungVoucher.Size = new System.Drawing.Size(98, 36);
            this.btnApDungVoucher.TabIndex = 2;
            this.btnApDungVoucher.Text = "Áp dụng";
            this.btnApDungVoucher.Click += new System.EventHandler(this.btnApDungVoucher_Click);
            // 
            // pnlThanhToan
            // 
            this.pnlThanhToan.Controls.Add(this.lblTongTienHangTitle);
            this.pnlThanhToan.Controls.Add(this.lblTongTienHang);
            this.pnlThanhToan.Controls.Add(this.lblTienGiamTitle);
            this.pnlThanhToan.Controls.Add(this.lblTienGiam);
            this.pnlThanhToan.Controls.Add(this.lblKhachPhaiTraTitle);
            this.pnlThanhToan.Controls.Add(this.lblKhachPhaiTra);
            this.pnlThanhToan.Controls.Add(this.rdoTienMat);
            this.pnlThanhToan.Controls.Add(this.rdoChuyenKhoan);
            this.pnlThanhToan.Controls.Add(this.lblKhachDuaTitle);
            this.pnlThanhToan.Controls.Add(this.pnlKhachDua);
            this.pnlThanhToan.Controls.Add(this.lblTienThoiTitle);
            this.pnlThanhToan.Controls.Add(this.lblTienThoi);
            this.pnlThanhToan.Controls.Add(this.btnInHoaDon);
            this.pnlThanhToan.Controls.Add(this.btnThanhToan);
            this.pnlThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThanhToan.Location = new System.Drawing.Point(0, 316);
            this.pnlThanhToan.Margin = new System.Windows.Forms.Padding(0);
            this.pnlThanhToan.Name = "pnlThanhToan";
            this.pnlThanhToan.Size = new System.Drawing.Size(352, 310);
            this.pnlThanhToan.TabIndex = 2;
            this.pnlThanhToan.TieuDe = "Thanh toán";
            // 
            // lblTongTienHangTitle
            // 
            this.lblTongTienHangTitle.AutoSize = true;
            this.lblTongTienHangTitle.Location = new System.Drawing.Point(16, 52);
            this.lblTongTienHangTitle.Name = "lblTongTienHangTitle";
            this.lblTongTienHangTitle.Size = new System.Drawing.Size(197, 37);
            this.lblTongTienHangTitle.TabIndex = 0;
            this.lblTongTienHangTitle.Text = "Tổng tiền hàng";
            // 
            // lblTongTienHang
            // 
            this.lblTongTienHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongTienHang.Location = new System.Drawing.Point(160, 52);
            this.lblTongTienHang.Name = "lblTongTienHang";
            this.lblTongTienHang.Size = new System.Drawing.Size(176, 20);
            this.lblTongTienHang.TabIndex = 1;
            this.lblTongTienHang.Text = "0";
            this.lblTongTienHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTienGiamTitle
            // 
            this.lblTienGiamTitle.AutoSize = true;
            this.lblTienGiamTitle.Location = new System.Drawing.Point(16, 76);
            this.lblTienGiamTitle.Name = "lblTienGiamTitle";
            this.lblTienGiamTitle.Size = new System.Drawing.Size(156, 37);
            this.lblTienGiamTitle.TabIndex = 2;
            this.lblTienGiamTitle.Text = "Khuyến mãi";
            // 
            // lblTienGiam
            // 
            this.lblTienGiam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTienGiam.Location = new System.Drawing.Point(160, 76);
            this.lblTienGiam.Name = "lblTienGiam";
            this.lblTienGiam.Size = new System.Drawing.Size(176, 20);
            this.lblTienGiam.TabIndex = 3;
            this.lblTienGiam.Text = "0";
            this.lblTienGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKhachPhaiTraTitle
            // 
            this.lblKhachPhaiTraTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblKhachPhaiTraTitle.Location = new System.Drawing.Point(16, 108);
            this.lblKhachPhaiTraTitle.Name = "lblKhachPhaiTraTitle";
            this.lblKhachPhaiTraTitle.Size = new System.Drawing.Size(213, 41);
            this.lblKhachPhaiTraTitle.TabIndex = 4;
            this.lblKhachPhaiTraTitle.Text = "Khách phải trả";
            // 
            // lblKhachPhaiTra
            // 
            this.lblKhachPhaiTra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKhachPhaiTra.Location = new System.Drawing.Point(136, 100);
            this.lblKhachPhaiTra.Name = "lblKhachPhaiTra";
            this.lblKhachPhaiTra.Size = new System.Drawing.Size(200, 34);
            this.lblKhachPhaiTra.TabIndex = 5;
            this.lblKhachPhaiTra.Text = "0 ₫";
            this.lblKhachPhaiTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdoTienMat
            // 
            this.rdoTienMat.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTienMat.Location = new System.Drawing.Point(16, 144);
            this.rdoTienMat.Name = "rdoTienMat";
            this.rdoTienMat.Size = new System.Drawing.Size(156, 36);
            this.rdoTienMat.TabIndex = 6;
            this.rdoTienMat.TabStop = true;
            this.rdoTienMat.Text = "Tiền mặt";
            this.rdoTienMat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoTienMat.CheckedChanged += new System.EventHandler(this.rdoPhuongThuc_CheckedChanged);
            // 
            // rdoChuyenKhoan
            // 
            this.rdoChuyenKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoChuyenKhoan.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoChuyenKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(180, 144);
            this.rdoChuyenKhoan.Name = "rdoChuyenKhoan";
            this.rdoChuyenKhoan.Size = new System.Drawing.Size(156, 36);
            this.rdoChuyenKhoan.TabIndex = 7;
            this.rdoChuyenKhoan.Text = "Chuyển khoản";
            this.rdoChuyenKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoChuyenKhoan.CheckedChanged += new System.EventHandler(this.rdoPhuongThuc_CheckedChanged);
            // 
            // lblKhachDuaTitle
            // 
            this.lblKhachDuaTitle.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblKhachDuaTitle.Location = new System.Drawing.Point(16, 188);
            this.lblKhachDuaTitle.Name = "lblKhachDuaTitle";
            this.lblKhachDuaTitle.Size = new System.Drawing.Size(122, 31);
            this.lblKhachDuaTitle.TabIndex = 8;
            this.lblKhachDuaTitle.Text = "Khách đưa";
            // 
            // pnlKhachDua
            // 
            this.pnlKhachDua.Controls.Add(this.txtKhachDua);
            this.pnlKhachDua.Location = new System.Drawing.Point(16, 206);
            this.pnlKhachDua.Name = "pnlKhachDua";
            this.pnlKhachDua.Size = new System.Drawing.Size(156, 36);
            this.pnlKhachDua.TabIndex = 9;
            // 
            // txtKhachDua
            // 
            this.txtKhachDua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtKhachDua.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtKhachDua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtKhachDua.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKhachDua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtKhachDua.Location = new System.Drawing.Point(12, 0);
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.Size = new System.Drawing.Size(132, 36);
            this.txtKhachDua.TabIndex = 0;
            this.txtKhachDua.Text = "0";
            this.txtKhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);
            // 
            // lblTienThoiTitle
            // 
            this.lblTienThoiTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTienThoiTitle.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTienThoiTitle.Location = new System.Drawing.Point(180, 188);
            this.lblTienThoiTitle.Name = "lblTienThoiTitle";
            this.lblTienThoiTitle.Size = new System.Drawing.Size(103, 31);
            this.lblTienThoiTitle.TabIndex = 10;
            this.lblTienThoiTitle.Text = "Tiền thối";
            // 
            // lblTienThoi
            // 
            this.lblTienThoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTienThoi.Location = new System.Drawing.Point(180, 206);
            this.lblTienThoi.Name = "lblTienThoi";
            this.lblTienThoi.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblTienThoi.Size = new System.Drawing.Size(156, 36);
            this.lblTienThoi.TabIndex = 11;
            this.lblTienThoi.Text = "0";
            this.lblTienThoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.Icon = VPharma.GUI.VIcon.In;
            this.btnInHoaDon.Location = new System.Drawing.Point(16, 254);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(124, 40);
            this.btnInHoaDon.TabIndex = 12;
            this.btnInHoaDon.Text = "In hóa đơn";
            this.btnInHoaDon.Click += new System.EventHandler(this.btnInHoaDon_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnThanhToan.Location = new System.Drawing.Point(148, 254);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(188, 40);
            this.btnThanhToan.TabIndex = 13;
            this.btnThanhToan.Text = "Thanh toán (F9)";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // goiYSanPham
            // 
            this.goiYSanPham.HopNhap = this.txtTimSP;
            this.goiYSanPham.TimGoiY += new System.EventHandler<VPharma.GUI.VGoiYTimEventArgs>(this.goiYSanPham_TimGoiY);
            this.goiYSanPham.DaChon += new System.EventHandler<VPharma.GUI.VGoiYChonEventArgs>(this.goiYSanPham_DaChon);
            // 
            // FrmBanHang
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tlpChinh);
            this.Name = "FrmBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bán hàng - V-Pharma";
            this.tlpChinh.ResumeLayout(false);
            this.pnlGioHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlTopSearch.ResumeLayout(false);
            this.pnlTimSP.ResumeLayout(false);
            this.pnlTimSP.PerformLayout();
            this.pnlKeDon.ResumeLayout(false);
            this.flpNutDon.ResumeLayout(false);
            this.tlpPhai.ResumeLayout(false);
            this.pnlKhachHang.ResumeLayout(false);
            this.pnlKhachHang.PerformLayout();
            this.pnlSDTKH.ResumeLayout(false);
            this.pnlSDTKH.PerformLayout();
            this.pnlKhuyenMai.ResumeLayout(false);
            this.pnlMaVoucher.ResumeLayout(false);
            this.pnlMaVoucher.PerformLayout();
            this.pnlThanhToan.ResumeLayout(false);
            this.pnlThanhToan.PerformLayout();
            this.pnlKhachDua.ResumeLayout(false);
            this.pnlKhachDua.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private VPharma.GUI.VCard pnlGioHang;
        private System.Windows.Forms.Panel pnlTopSearch;
        private VPharma.GUI.VButton btnScan;
        private VPharma.GUI.VInputPanel pnlTimSP;
        private System.Windows.Forms.TextBox txtTimSP;
        private VPharma.GUI.VButton btnThemSP;
        private VPharma.GUI.VGoiYTimKiem goiYSanPham;
        private VPharma.GUI.VGrid dgvGioHang;
        private System.Windows.Forms.Panel pnlKeDon;
        private VPharma.GUI.VInfoBox pnlKeDonInfo;
        private System.Windows.Forms.CheckBox chkXacNhanKeDon;
        private System.Windows.Forms.FlowLayoutPanel flpNutDon;
        private VPharma.GUI.VButton btnHuyDon;
        private VPharma.GUI.VButton btnDonMoi;
        private System.Windows.Forms.TableLayoutPanel tlpPhai;
        private VPharma.GUI.VCard pnlKhachHang;
        private VPharma.GUI.VInputPanel pnlSDTKH;
        private System.Windows.Forms.TextBox txtSDTKH;
        private VPharma.GUI.VButton btnTimKH;
        private VPharma.GUI.VButton btnKhachMoi;
        private VPharma.GUI.VChip lblTenKH;
        private VPharma.GUI.VCard pnlKhuyenMai;
        private VPharma.GUI.VInfoBox lblKMInfo;
        private VPharma.GUI.VInputPanel pnlMaVoucher;
        private System.Windows.Forms.TextBox txtMaVoucher;
        private VPharma.GUI.VButton btnApDungVoucher;
        private VPharma.GUI.VCard pnlThanhToan;
        private System.Windows.Forms.Label lblTongTienHangTitle;
        private System.Windows.Forms.Label lblTongTienHang;
        private System.Windows.Forms.Label lblTienGiamTitle;
        private System.Windows.Forms.Label lblTienGiam;
        private VPharma.GUI.VTitle lblKhachPhaiTraTitle;
        private System.Windows.Forms.Label lblKhachPhaiTra;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private VPharma.GUI.VTitle lblKhachDuaTitle;
        private VPharma.GUI.VInputPanel pnlKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private VPharma.GUI.VTitle lblTienThoiTitle;
        private System.Windows.Forms.Label lblTienThoi;
        private VPharma.GUI.VButton btnInHoaDon;
        private VPharma.GUI.VButton btnThanhToan;
    }
}
