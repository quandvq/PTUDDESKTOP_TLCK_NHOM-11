namespace VPharma.GUI
{
    partial class FrmChinh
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new VPharma.GUI.VSidebar();
            this.flpMenu = new VPharma.GUI.VSidebarMenu();
            this.lblNhomTongQuan = new VPharma.GUI.VSidebarLabel();
            this.btnMenuDashboard = new VPharma.GUI.VMenuButton();
            this.lblNhomBanHang = new VPharma.GUI.VSidebarLabel();
            this.btnMenuBanHang = new VPharma.GUI.VMenuButton();
            this.btnMenuHoaDon = new VPharma.GUI.VMenuButton();
            this.btnMenuTraHang = new VPharma.GUI.VMenuButton();
            this.btnMenuKhachHang = new VPharma.GUI.VMenuButton();
            this.lblNhomKho = new VPharma.GUI.VSidebarLabel();
            this.btnMenuNhapKho = new VPharma.GUI.VMenuButton();
            this.btnMenuTonKho = new VPharma.GUI.VMenuButton();
            this.btnMenuXuatHuy = new VPharma.GUI.VMenuButton();
            this.btnMenuNhaCungCap = new VPharma.GUI.VMenuButton();
            this.lblNhomDanhMuc = new VPharma.GUI.VSidebarLabel();
            this.btnMenuSanPham = new VPharma.GUI.VMenuButton();
            this.btnMenuDanhMuc = new VPharma.GUI.VMenuButton();
            this.btnMenuKhuyenMai = new VPharma.GUI.VMenuButton();
            this.lblNhomQuanTri = new VPharma.GUI.VSidebarLabel();
            this.btnMenuNhanVien = new VPharma.GUI.VMenuButton();
            this.btnMenuPhanQuyen = new VPharma.GUI.VMenuButton();
            this.btnMenuBaoCao = new VPharma.GUI.VMenuButton();
            this.pnlLogo = new VPharma.GUI.VSidebarPanel();
            this.lblLogoBox = new VPharma.GUI.VLogo();
            this.lblBrand = new VPharma.GUI.VSidebarLabel();
            this.lblSubBrand = new VPharma.GUI.VSidebarLabel();
            this.btnDangXuat = new VPharma.GUI.VMenuButton();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDeTrang = new VPharma.GUI.VTitle();
            this.lblNguoiDung = new VPharma.GUI.VChip();
            this.btnDoiMatKhau = new VPharma.GUI.VButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tsslKetNoi = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslMayChu = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslKhoangTrong = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslThoiGian = new System.Windows.Forms.ToolStripStatusLabel();
            this.tmrDongHo = new System.Windows.Forms.Timer(this.components);
            this.pnlDesktop = new System.Windows.Forms.Panel();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChartCard = new VPharma.GUI.VCard();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.lblChartNote = new System.Windows.Forms.Label();
            this.pnlCanhBaoCard = new VPharma.GUI.VCard();
            this.dgvCanhBaoKho = new VPharma.GUI.VGrid();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanhBao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.cardDoanhThu = new VPharma.GUI.VStatCard();
            this.cardHoaDon = new VPharma.GUI.VStatCard();
            this.cardSapHetHang = new VPharma.GUI.VStatCard();
            this.cardSapHetHan = new VPharma.GUI.VStatCard();
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlDesktop.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            this.pnlCanhBaoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).BeginInit();
            this.tlpKpi.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 0, 12, 8);
            this.pnlSidebar.Size = new System.Drawing.Size(228, 681);
            this.pnlSidebar.TabIndex = 0;
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Controls.Add(this.lblNhomTongQuan);
            this.flpMenu.Controls.Add(this.btnMenuDashboard);
            this.flpMenu.Controls.Add(this.lblNhomBanHang);
            this.flpMenu.Controls.Add(this.btnMenuBanHang);
            this.flpMenu.Controls.Add(this.btnMenuHoaDon);
            this.flpMenu.Controls.Add(this.btnMenuTraHang);
            this.flpMenu.Controls.Add(this.btnMenuKhachHang);
            this.flpMenu.Controls.Add(this.lblNhomKho);
            this.flpMenu.Controls.Add(this.btnMenuNhapKho);
            this.flpMenu.Controls.Add(this.btnMenuTonKho);
            this.flpMenu.Controls.Add(this.btnMenuXuatHuy);
            this.flpMenu.Controls.Add(this.btnMenuNhaCungCap);
            this.flpMenu.Controls.Add(this.lblNhomDanhMuc);
            this.flpMenu.Controls.Add(this.btnMenuSanPham);
            this.flpMenu.Controls.Add(this.btnMenuDanhMuc);
            this.flpMenu.Controls.Add(this.btnMenuKhuyenMai);
            this.flpMenu.Controls.Add(this.lblNhomQuanTri);
            this.flpMenu.Controls.Add(this.btnMenuNhanVien);
            this.flpMenu.Controls.Add(this.btnMenuPhanQuyen);
            this.flpMenu.Controls.Add(this.btnMenuBaoCao);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(12, 64);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flpMenu.Size = new System.Drawing.Size(204, 573);
            this.flpMenu.TabIndex = 1;
            this.flpMenu.WrapContents = false;
            this.flpMenu.ClientSizeChanged += new System.EventHandler(this.FlpMenu_ClientSizeChanged);
            //
            // lblNhomTongQuan
            //
            this.lblNhomTongQuan.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblNhomTongQuan.Location = new System.Drawing.Point(0, 0);
            this.lblNhomTongQuan.Margin = new System.Windows.Forms.Padding(0);
            this.lblNhomTongQuan.Name = "lblNhomTongQuan";
            this.lblNhomTongQuan.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);
            this.lblNhomTongQuan.Size = new System.Drawing.Size(204, 28);
            this.lblNhomTongQuan.TabIndex = 0;
            this.lblNhomTongQuan.Text = "TỔNG QUAN";
            //
            // btnMenuDashboard
            //
            this.btnMenuDashboard.Icon = VPharma.GUI.VIcon.TongQuan;
            this.btnMenuDashboard.Location = new System.Drawing.Point(0, 31);
            this.btnMenuDashboard.MaChucNang = "DASHBOARD";
            this.btnMenuDashboard.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuDashboard.Name = "btnMenuDashboard";
            this.btnMenuDashboard.Size = new System.Drawing.Size(204, 36);
            this.btnMenuDashboard.TabIndex = 1;
            this.btnMenuDashboard.Text = "Dashboard";
            this.btnMenuDashboard.Click += new System.EventHandler(this.BtnMenuDashboard_Click);
            //
            // lblNhomBanHang
            //
            this.lblNhomBanHang.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblNhomBanHang.Location = new System.Drawing.Point(0, 70);
            this.lblNhomBanHang.Margin = new System.Windows.Forms.Padding(0);
            this.lblNhomBanHang.Name = "lblNhomBanHang";
            this.lblNhomBanHang.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);
            this.lblNhomBanHang.Size = new System.Drawing.Size(204, 28);
            this.lblNhomBanHang.TabIndex = 2;
            this.lblNhomBanHang.Text = "BÁN HÀNG";
            //
            // btnMenuBanHang
            //
            this.btnMenuBanHang.Icon = VPharma.GUI.VIcon.BanHang;
            this.btnMenuBanHang.Location = new System.Drawing.Point(0, 101);
            this.btnMenuBanHang.MaChucNang = "BAN_HANG";
            this.btnMenuBanHang.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuBanHang.Name = "btnMenuBanHang";
            this.btnMenuBanHang.Size = new System.Drawing.Size(204, 36);
            this.btnMenuBanHang.TabIndex = 3;
            this.btnMenuBanHang.Text = "Bán hàng";
            this.btnMenuBanHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuHoaDon
            //
            this.btnMenuHoaDon.Icon = VPharma.GUI.VIcon.HoaDon;
            this.btnMenuHoaDon.Location = new System.Drawing.Point(0, 141);
            this.btnMenuHoaDon.MaChucNang = "HOA_DON";
            this.btnMenuHoaDon.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuHoaDon.Name = "btnMenuHoaDon";
            this.btnMenuHoaDon.Size = new System.Drawing.Size(204, 36);
            this.btnMenuHoaDon.TabIndex = 4;
            this.btnMenuHoaDon.Text = "Hóa đơn";
            this.btnMenuHoaDon.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuTraHang
            //
            this.btnMenuTraHang.Icon = VPharma.GUI.VIcon.TraHang;
            this.btnMenuTraHang.Location = new System.Drawing.Point(0, 181);
            this.btnMenuTraHang.MaChucNang = "TRA_HANG";
            this.btnMenuTraHang.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuTraHang.Name = "btnMenuTraHang";
            this.btnMenuTraHang.Size = new System.Drawing.Size(204, 36);
            this.btnMenuTraHang.TabIndex = 5;
            this.btnMenuTraHang.Text = "Trả hàng";
            this.btnMenuTraHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuKhachHang
            //
            this.btnMenuKhachHang.Icon = VPharma.GUI.VIcon.NhomNguoi;
            this.btnMenuKhachHang.Location = new System.Drawing.Point(0, 221);
            this.btnMenuKhachHang.MaChucNang = "KHACH_HANG";
            this.btnMenuKhachHang.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuKhachHang.Name = "btnMenuKhachHang";
            this.btnMenuKhachHang.Size = new System.Drawing.Size(204, 36);
            this.btnMenuKhachHang.TabIndex = 6;
            this.btnMenuKhachHang.Text = "Khách hàng";
            this.btnMenuKhachHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomKho
            //
            this.lblNhomKho.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblNhomKho.Location = new System.Drawing.Point(0, 260);
            this.lblNhomKho.Margin = new System.Windows.Forms.Padding(0);
            this.lblNhomKho.Name = "lblNhomKho";
            this.lblNhomKho.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);
            this.lblNhomKho.Size = new System.Drawing.Size(204, 28);
            this.lblNhomKho.TabIndex = 7;
            this.lblNhomKho.Text = "KHO";
            //
            // btnMenuNhapKho
            //
            this.btnMenuNhapKho.Icon = VPharma.GUI.VIcon.NhapKho;
            this.btnMenuNhapKho.Location = new System.Drawing.Point(0, 291);
            this.btnMenuNhapKho.MaChucNang = "NHAP_KHO";
            this.btnMenuNhapKho.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuNhapKho.Name = "btnMenuNhapKho";
            this.btnMenuNhapKho.Size = new System.Drawing.Size(204, 36);
            this.btnMenuNhapKho.TabIndex = 8;
            this.btnMenuNhapKho.Text = "Nhập kho";
            this.btnMenuNhapKho.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuTonKho
            //
            this.btnMenuTonKho.Icon = VPharma.GUI.VIcon.TonKho;
            this.btnMenuTonKho.Location = new System.Drawing.Point(0, 331);
            this.btnMenuTonKho.MaChucNang = "TON_KHO";
            this.btnMenuTonKho.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuTonKho.Name = "btnMenuTonKho";
            this.btnMenuTonKho.Size = new System.Drawing.Size(204, 36);
            this.btnMenuTonKho.TabIndex = 9;
            this.btnMenuTonKho.Text = "Tồn kho";
            this.btnMenuTonKho.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuXuatHuy
            //
            this.btnMenuXuatHuy.Icon = VPharma.GUI.VIcon.XuatHuy;
            this.btnMenuXuatHuy.Location = new System.Drawing.Point(0, 371);
            this.btnMenuXuatHuy.MaChucNang = "XUAT_HUY";
            this.btnMenuXuatHuy.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuXuatHuy.Name = "btnMenuXuatHuy";
            this.btnMenuXuatHuy.Size = new System.Drawing.Size(204, 36);
            this.btnMenuXuatHuy.TabIndex = 10;
            this.btnMenuXuatHuy.Text = "Xuất hủy";
            this.btnMenuXuatHuy.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuNhaCungCap
            //
            this.btnMenuNhaCungCap.Icon = VPharma.GUI.VIcon.NhaCungCap;
            this.btnMenuNhaCungCap.Location = new System.Drawing.Point(0, 411);
            this.btnMenuNhaCungCap.MaChucNang = "NHA_CUNG_CAP";
            this.btnMenuNhaCungCap.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuNhaCungCap.Name = "btnMenuNhaCungCap";
            this.btnMenuNhaCungCap.Size = new System.Drawing.Size(204, 36);
            this.btnMenuNhaCungCap.TabIndex = 11;
            this.btnMenuNhaCungCap.Text = "Nhà cung cấp";
            this.btnMenuNhaCungCap.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomDanhMuc
            //
            this.lblNhomDanhMuc.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblNhomDanhMuc.Location = new System.Drawing.Point(0, 450);
            this.lblNhomDanhMuc.Margin = new System.Windows.Forms.Padding(0);
            this.lblNhomDanhMuc.Name = "lblNhomDanhMuc";
            this.lblNhomDanhMuc.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);
            this.lblNhomDanhMuc.Size = new System.Drawing.Size(204, 28);
            this.lblNhomDanhMuc.TabIndex = 12;
            this.lblNhomDanhMuc.Text = "DANH MỤC";
            //
            // btnMenuSanPham
            //
            this.btnMenuSanPham.Icon = VPharma.GUI.VIcon.SanPham;
            this.btnMenuSanPham.Location = new System.Drawing.Point(0, 481);
            this.btnMenuSanPham.MaChucNang = "SP_TRA_CUU";
            this.btnMenuSanPham.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuSanPham.Name = "btnMenuSanPham";
            this.btnMenuSanPham.Size = new System.Drawing.Size(204, 36);
            this.btnMenuSanPham.TabIndex = 13;
            this.btnMenuSanPham.Text = "Sản phẩm";
            this.btnMenuSanPham.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuDanhMuc
            //
            this.btnMenuDanhMuc.Icon = VPharma.GUI.VIcon.DanhMuc;
            this.btnMenuDanhMuc.Location = new System.Drawing.Point(0, 521);
            this.btnMenuDanhMuc.MaChucNang = "DANH_MUC";
            this.btnMenuDanhMuc.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuDanhMuc.Name = "btnMenuDanhMuc";
            this.btnMenuDanhMuc.Size = new System.Drawing.Size(204, 36);
            this.btnMenuDanhMuc.TabIndex = 14;
            this.btnMenuDanhMuc.Text = "Danh mục";
            this.btnMenuDanhMuc.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuKhuyenMai
            //
            this.btnMenuKhuyenMai.Icon = VPharma.GUI.VIcon.KhuyenMai;
            this.btnMenuKhuyenMai.Location = new System.Drawing.Point(0, 561);
            this.btnMenuKhuyenMai.MaChucNang = "KM_XEM";
            this.btnMenuKhuyenMai.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuKhuyenMai.Name = "btnMenuKhuyenMai";
            this.btnMenuKhuyenMai.Size = new System.Drawing.Size(204, 36);
            this.btnMenuKhuyenMai.TabIndex = 15;
            this.btnMenuKhuyenMai.Text = "Khuyến mãi";
            this.btnMenuKhuyenMai.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomQuanTri
            //
            this.lblNhomQuanTri.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblNhomQuanTri.Location = new System.Drawing.Point(0, 600);
            this.lblNhomQuanTri.Margin = new System.Windows.Forms.Padding(0);
            this.lblNhomQuanTri.Name = "lblNhomQuanTri";
            this.lblNhomQuanTri.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);
            this.lblNhomQuanTri.Size = new System.Drawing.Size(204, 28);
            this.lblNhomQuanTri.TabIndex = 16;
            this.lblNhomQuanTri.Text = "QUẢN TRỊ";
            //
            // btnMenuNhanVien
            //
            this.btnMenuNhanVien.Icon = VPharma.GUI.VIcon.NguoiDung;
            this.btnMenuNhanVien.Location = new System.Drawing.Point(0, 631);
            this.btnMenuNhanVien.MaChucNang = "NHAN_VIEN";
            this.btnMenuNhanVien.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuNhanVien.Name = "btnMenuNhanVien";
            this.btnMenuNhanVien.Size = new System.Drawing.Size(204, 36);
            this.btnMenuNhanVien.TabIndex = 17;
            this.btnMenuNhanVien.Text = "Nhân viên";
            this.btnMenuNhanVien.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuPhanQuyen
            //
            this.btnMenuPhanQuyen.Icon = VPharma.GUI.VIcon.PhanQuyen;
            this.btnMenuPhanQuyen.Location = new System.Drawing.Point(0, 671);
            this.btnMenuPhanQuyen.MaChucNang = "PHAN_QUYEN";
            this.btnMenuPhanQuyen.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuPhanQuyen.Name = "btnMenuPhanQuyen";
            this.btnMenuPhanQuyen.Size = new System.Drawing.Size(204, 36);
            this.btnMenuPhanQuyen.TabIndex = 18;
            this.btnMenuPhanQuyen.Text = "Phân quyền";
            this.btnMenuPhanQuyen.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuBaoCao
            //
            this.btnMenuBaoCao.Icon = VPharma.GUI.VIcon.BaoCao;
            this.btnMenuBaoCao.Location = new System.Drawing.Point(0, 711);
            this.btnMenuBaoCao.MaChucNang = "BAO_CAO";
            this.btnMenuBaoCao.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnMenuBaoCao.Name = "btnMenuBaoCao";
            this.btnMenuBaoCao.Size = new System.Drawing.Size(204, 36);
            this.btnMenuBaoCao.TabIndex = 19;
            this.btnMenuBaoCao.Text = "Báo cáo";
            this.btnMenuBaoCao.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.lblLogoBox);
            this.pnlLogo.Controls.Add(this.lblBrand);
            this.pnlLogo.Controls.Add(this.lblSubBrand);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(12, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(204, 64);
            this.pnlLogo.TabIndex = 0;
            //
            // lblLogoBox
            //
            this.lblLogoBox.Location = new System.Drawing.Point(4, 12);
            this.lblLogoBox.Name = "lblLogoBox";
            this.lblLogoBox.TabIndex = 0;
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.Location = new System.Drawing.Point(52, 12);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(85, 21);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "V-PHARMA";
            //
            // lblSubBrand
            //
            this.lblSubBrand.AutoSize = true;
            this.lblSubBrand.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubBrand.Location = new System.Drawing.Point(53, 34);
            this.lblSubBrand.Name = "lblSubBrand";
            this.lblSubBrand.Size = new System.Drawing.Size(115, 15);
            this.lblSubBrand.TabIndex = 2;
            this.lblSubBrand.Text = "Nhà thuốc V-Pharma";
            //
            // btnDangXuat
            //
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.Icon = VPharma.GUI.VIcon.DangXuat;
            this.btnDangXuat.Location = new System.Drawing.Point(12, 637);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(204, 36);
            this.btnDangXuat.TabIndex = 2;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.BtnDangXuat_Click);
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblTieuDeTrang);
            this.pnlHeader.Controls.Add(this.lblNguoiDung);
            this.pnlHeader.Controls.Add(this.btnDoiMatKhau);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(228, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 10, 24, 10);
            this.pnlHeader.Size = new System.Drawing.Size(956, 56);
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlHeader_Paint);
            //
            // lblTieuDeTrang
            //
            this.lblTieuDeTrang.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTieuDeTrang.Location = new System.Drawing.Point(24, 10);
            this.lblTieuDeTrang.Name = "lblTieuDeTrang";
            this.lblTieuDeTrang.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblTieuDeTrang.Size = new System.Drawing.Size(99, 30);
            this.lblTieuDeTrang.TabIndex = 0;
            this.lblTieuDeTrang.Text = "Tổng quan";
            //
            // lblNguoiDung
            //
            this.lblNguoiDung.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblNguoiDung.Icon = VPharma.GUI.VIcon.NguoiDung;
            this.lblNguoiDung.Location = new System.Drawing.Point(560, 10);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Padding = new System.Windows.Forms.Padding(0, 8, 16, 8);
            this.lblNguoiDung.Size = new System.Drawing.Size(240, 36);
            this.lblNguoiDung.TabIndex = 1;
            this.lblNguoiDung.Text = "Họ tên · Vai trò";
            //
            // btnDoiMatKhau
            //
            this.btnDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(800, 10);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(132, 36);
            this.btnDoiMatKhau.TabIndex = 2;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.Click += new System.EventHandler(this.BtnDoiMatKhau_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslKetNoi,
            this.tsslMayChu,
            this.tsslKhoangTrong,
            this.tsslThoiGian});
            this.statusStrip.Location = new System.Drawing.Point(228, 659);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.statusStrip.Size = new System.Drawing.Size(956, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;
            //
            // tsslKetNoi
            //
            this.tsslKetNoi.Name = "tsslKetNoi";
            this.tsslKetNoi.Size = new System.Drawing.Size(14, 17);
            this.tsslKetNoi.Text = "●";
            //
            // tsslMayChu
            //
            this.tsslMayChu.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.tsslMayChu.Name = "tsslMayChu";
            this.tsslMayChu.Size = new System.Drawing.Size(180, 17);
            this.tsslMayChu.Text = "Máy chủ: · ";
            //
            // tsslKhoangTrong
            //
            this.tsslKhoangTrong.Name = "tsslKhoangTrong";
            this.tsslKhoangTrong.Size = new System.Drawing.Size(600, 17);
            this.tsslKhoangTrong.Spring = true;
            //
            // tsslThoiGian
            //
            this.tsslThoiGian.Name = "tsslThoiGian";
            this.tsslThoiGian.Size = new System.Drawing.Size(110, 17);
            this.tsslThoiGian.Text = "dd/MM/yyyy HH:mm";
            //
            // tmrDongHo
            //
            this.tmrDongHo.Enabled = true;
            this.tmrDongHo.Interval = 30000;
            this.tmrDongHo.Tick += new System.EventHandler(this.TmrDongHo_Tick);
            //
            // pnlDesktop
            //
            this.pnlDesktop.Controls.Add(this.pnlDashboard);
            this.pnlDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesktop.Location = new System.Drawing.Point(228, 56);
            this.pnlDesktop.Name = "pnlDesktop";
            this.pnlDesktop.Padding = new System.Windows.Forms.Padding(24);
            this.pnlDesktop.Size = new System.Drawing.Size(956, 603);
            this.pnlDesktop.TabIndex = 2;
            //
            // pnlDashboard
            //
            this.pnlDashboard.Controls.Add(this.tlpBottom);
            this.pnlDashboard.Controls.Add(this.tlpKpi);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(24, 24);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(908, 555);
            this.pnlDashboard.TabIndex = 0;
            //
            // tlpBottom
            //
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpBottom.Controls.Add(this.pnlChartCard, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlCanhBaoCard, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(0, 140);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(908, 415);
            this.tlpBottom.TabIndex = 1;
            //
            // pnlChartCard
            //
            this.pnlChartCard.Controls.Add(this.pnlBieuDo);
            this.pnlChartCard.Controls.Add(this.lblChartNote);
            this.pnlChartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCard.Icon = VPharma.GUI.VIcon.BieuDo;
            this.pnlChartCard.Location = new System.Drawing.Point(0, 16);
            this.pnlChartCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlChartCard.Name = "pnlChartCard";
            this.pnlChartCard.Size = new System.Drawing.Size(391, 399);
            this.pnlChartCard.TabIndex = 0;
            this.pnlChartCard.TieuDe = "Doanh thu 7 ngày gần nhất";
            //
            // pnlBieuDo
            //
            this.pnlBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDo.Location = new System.Drawing.Point(16, 52);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Size = new System.Drawing.Size(359, 309);
            this.pnlBieuDo.TabIndex = 0;
            this.pnlBieuDo.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBieuDo_Paint);
            this.pnlBieuDo.Resize += new System.EventHandler(this.PnlBieuDo_Resize);
            //
            // lblChartNote
            //
            this.lblChartNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblChartNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChartNote.Location = new System.Drawing.Point(16, 361);
            this.lblChartNote.Name = "lblChartNote";
            this.lblChartNote.Size = new System.Drawing.Size(359, 22);
            this.lblChartNote.TabIndex = 1;
            this.lblChartNote.Text = "Dữ liệu từ CSDL VPharmaDB (hóa đơn đã thanh toán).";
            this.lblChartNote.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // pnlCanhBaoCard
            //
            this.pnlCanhBaoCard.Controls.Add(this.dgvCanhBaoKho);
            this.pnlCanhBaoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCanhBaoCard.Icon = VPharma.GUI.VIcon.CanhBao;
            this.pnlCanhBaoCard.Location = new System.Drawing.Point(407, 16);
            this.pnlCanhBaoCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlCanhBaoCard.MauIcon = VPharma.GUI.VMauIcon.Loi;
            this.pnlCanhBaoCard.Name = "pnlCanhBaoCard";
            this.pnlCanhBaoCard.Size = new System.Drawing.Size(501, 399);
            this.pnlCanhBaoCard.TabIndex = 1;
            this.pnlCanhBaoCard.TieuDe = "Cảnh báo kho";
            //
            // dgvCanhBaoKho
            //
            this.dgvCanhBaoKho.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colLo,
            this.colHanDung,
            this.colTon,
            this.colCanhBao});
            this.dgvCanhBaoKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvCanhBaoKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCanhBaoKho.Location = new System.Drawing.Point(16, 52);
            this.dgvCanhBaoKho.Name = "dgvCanhBaoKho";
            this.dgvCanhBaoKho.ReadOnly = true;
            this.dgvCanhBaoKho.Size = new System.Drawing.Size(469, 331);
            this.dgvCanhBaoKho.TabIndex = 0;
            this.dgvCanhBaoKho.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCanhBaoKho_CellClick);
            this.dgvCanhBaoKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCanhBaoKho_CellFormatting);
            this.dgvCanhBaoKho.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.DgvCanhBaoKho_CellPainting);
            //
            // colSanPham
            //
            this.colSanPham.DataPropertyName = "TenSanPham";
            this.colSanPham.FillWeight = 34F;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            //
            // colLo
            //
            this.colLo.DataPropertyName = "SoLo";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.colLo.DefaultCellStyle = dataGridViewCellStyle1;
            this.colLo.FillWeight = 15F;
            this.colLo.HeaderText = "Lô";
            this.colLo.Name = "colLo";
            this.colLo.ReadOnly = true;
            //
            // colHanDung
            //
            this.colHanDung.DataPropertyName = "HanSuDung";
            this.colHanDung.FillWeight = 18F;
            this.colHanDung.HeaderText = "Hạn dùng";
            this.colHanDung.Name = "colHanDung";
            this.colHanDung.ReadOnly = true;
            //
            // colTon
            //
            this.colTon.DataPropertyName = "SoLuongTon";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTon.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTon.FillWeight = 10F;
            this.colTon.HeaderText = "Tồn";
            this.colTon.Name = "colTon";
            this.colTon.ReadOnly = true;
            //
            // colCanhBao
            //
            this.colCanhBao.DataPropertyName = "TrangThaiCanhBao";
            this.colCanhBao.FillWeight = 23F;
            this.colCanhBao.HeaderText = "Cảnh báo";
            this.colCanhBao.Name = "colCanhBao";
            this.colCanhBao.ReadOnly = true;
            //
            // tlpKpi
            //
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.cardDoanhThu, 0, 0);
            this.tlpKpi.Controls.Add(this.cardHoaDon, 1, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHang, 2, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHan, 3, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(0, 0);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(908, 140);
            this.tlpKpi.TabIndex = 0;
            //
            // cardDoanhThu
            //
            this.cardDoanhThu.ChuThich = "Đang tải...";
            this.cardDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDoanhThu.GiaTri = "0 đ";
            this.cardDoanhThu.Icon = VPharma.GUI.VIcon.Tien;
            this.cardDoanhThu.Location = new System.Drawing.Point(0, 0);
            this.cardDoanhThu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardDoanhThu.MauIcon = VPharma.GUI.VMauIcon.Tot;
            this.cardDoanhThu.Name = "cardDoanhThu";
            this.cardDoanhThu.Size = new System.Drawing.Size(215, 140);
            this.cardDoanhThu.TabIndex = 0;
            this.cardDoanhThu.TieuDe = "Doanh thu hôm nay";
            //
            // cardHoaDon
            //
            this.cardHoaDon.ChuThich = "0 khách mới";
            this.cardHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHoaDon.GiaTri = "0";
            this.cardHoaDon.Icon = VPharma.GUI.VIcon.HoaDon;
            this.cardHoaDon.Location = new System.Drawing.Point(227, 0);
            this.cardHoaDon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardHoaDon.MauIcon = VPharma.GUI.VMauIcon.ThongTin;
            this.cardHoaDon.MucChuThich = VPharma.GUI.MucTrangThai.ThongTin;
            this.cardHoaDon.Name = "cardHoaDon";
            this.cardHoaDon.Size = new System.Drawing.Size(215, 140);
            this.cardHoaDon.TabIndex = 1;
            this.cardHoaDon.TieuDe = "Hóa đơn hôm nay";
            //
            // cardSapHetHang
            //
            this.cardSapHetHang.ChuThich = "Dưới mức tối thiểu";
            this.cardSapHetHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSapHetHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSapHetHang.GiaTri = "0 sản phẩm";
            this.cardSapHetHang.Icon = VPharma.GUI.VIcon.TonKho;
            this.cardSapHetHang.Location = new System.Drawing.Point(454, 0);
            this.cardSapHetHang.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardSapHetHang.MauIcon = VPharma.GUI.VMauIcon.ChuY;
            this.cardSapHetHang.MucChuThich = VPharma.GUI.MucTrangThai.ChuY;
            this.cardSapHetHang.Name = "cardSapHetHang";
            this.cardSapHetHang.Size = new System.Drawing.Size(215, 140);
            this.cardSapHetHang.TabIndex = 2;
            this.cardSapHetHang.TieuDe = "Sắp hết hàng";
            this.cardSapHetHang.Click += new System.EventHandler(this.CardSapHetHang_Click);
            //
            // cardSapHetHan
            //
            this.cardSapHetHan.ChuThich = "≤ 90 ngày";
            this.cardSapHetHan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSapHetHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSapHetHan.GiaTri = "0 lô";
            this.cardSapHetHan.Icon = VPharma.GUI.VIcon.Lich;
            this.cardSapHetHan.Location = new System.Drawing.Point(681, 0);
            this.cardSapHetHan.Margin = new System.Windows.Forms.Padding(0);
            this.cardSapHetHan.MauIcon = VPharma.GUI.VMauIcon.Loi;
            this.cardSapHetHan.MucChuThich = VPharma.GUI.MucTrangThai.Loi;
            this.cardSapHetHan.Name = "cardSapHetHan";
            this.cardSapHetHan.Size = new System.Drawing.Size(227, 140);
            this.cardSapHetHan.TabIndex = 3;
            this.cardSapHetHan.TieuDe = "Sắp hết hạn";
            this.cardSapHetHan.Click += new System.EventHandler(this.CardSapHetHan_Click);
            //
            // FrmChinh
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.pnlDesktop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 560);
            this.Name = "FrmChinh";
            this.Text = "V-PHARMA - Hệ thống quản lý nhà thuốc";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmChinh_FormClosing);
            this.Load += new System.EventHandler(this.FrmChinh_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlDesktop.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.tlpBottom.ResumeLayout(false);
            this.pnlChartCard.ResumeLayout(false);
            this.pnlCanhBaoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).EndInit();
            this.tlpKpi.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private VPharma.GUI.VSidebar pnlSidebar;
        private VPharma.GUI.VSidebarMenu flpMenu;
        private VPharma.GUI.VSidebarLabel lblNhomTongQuan;
        private VPharma.GUI.VMenuButton btnMenuDashboard;
        private VPharma.GUI.VSidebarLabel lblNhomBanHang;
        private VPharma.GUI.VMenuButton btnMenuBanHang;
        private VPharma.GUI.VMenuButton btnMenuHoaDon;
        private VPharma.GUI.VMenuButton btnMenuTraHang;
        private VPharma.GUI.VMenuButton btnMenuKhachHang;
        private VPharma.GUI.VSidebarLabel lblNhomKho;
        private VPharma.GUI.VMenuButton btnMenuNhapKho;
        private VPharma.GUI.VMenuButton btnMenuTonKho;
        private VPharma.GUI.VMenuButton btnMenuXuatHuy;
        private VPharma.GUI.VMenuButton btnMenuNhaCungCap;
        private VPharma.GUI.VSidebarLabel lblNhomDanhMuc;
        private VPharma.GUI.VMenuButton btnMenuSanPham;
        private VPharma.GUI.VMenuButton btnMenuDanhMuc;
        private VPharma.GUI.VMenuButton btnMenuKhuyenMai;
        private VPharma.GUI.VSidebarLabel lblNhomQuanTri;
        private VPharma.GUI.VMenuButton btnMenuNhanVien;
        private VPharma.GUI.VMenuButton btnMenuPhanQuyen;
        private VPharma.GUI.VMenuButton btnMenuBaoCao;
        private VPharma.GUI.VSidebarPanel pnlLogo;
        private VPharma.GUI.VLogo lblLogoBox;
        private VPharma.GUI.VSidebarLabel lblBrand;
        private VPharma.GUI.VSidebarLabel lblSubBrand;
        private VPharma.GUI.VMenuButton btnDangXuat;
        private System.Windows.Forms.Panel pnlHeader;
        private VPharma.GUI.VTitle lblTieuDeTrang;
        private VPharma.GUI.VChip lblNguoiDung;
        private VPharma.GUI.VButton btnDoiMatKhau;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslKetNoi;
        private System.Windows.Forms.ToolStripStatusLabel tsslMayChu;
        private System.Windows.Forms.ToolStripStatusLabel tsslKhoangTrong;
        private System.Windows.Forms.ToolStripStatusLabel tsslThoiGian;
        private System.Windows.Forms.Timer tmrDongHo;
        private System.Windows.Forms.Panel pnlDesktop;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private VPharma.GUI.VCard pnlChartCard;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.Label lblChartNote;
        private VPharma.GUI.VCard pnlCanhBaoCard;
        private VPharma.GUI.VGrid dgvCanhBaoKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanhBao;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private VPharma.GUI.VStatCard cardDoanhThu;
        private VPharma.GUI.VStatCard cardHoaDon;
        private VPharma.GUI.VStatCard cardSapHetHang;
        private VPharma.GUI.VStatCard cardSapHetHan;
    }
}
