namespace VPharma.GUI.SanPham
{
    partial class FrmDanhMuc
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabDanhMuc = new VPharma.GUI.VPillTabs();
            this.tabNhom = new System.Windows.Forms.TabPage();
            this.tlpNhom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCayNhom = new VPharma.GUI.VCard();
            this.tvNhom = new System.Windows.Forms.TreeView();
            this.pnlTTNhom = new VPharma.GUI.VCard();
            this.tlpTTNhom = new System.Windows.Forms.TableLayoutPanel();
            this.lblTenNhom = new VPharma.GUI.VTitle();
            this.pnlTenNhom = new VPharma.GUI.VInputPanel();
            this.txtTenNhom = new System.Windows.Forms.TextBox();
            this.lblNhomCha = new VPharma.GUI.VTitle();
            this.cboNhomCha = new System.Windows.Forms.ComboBox();
            this.lblSoSanPham = new VPharma.GUI.VInfoBox();
            this.flpNutNhom = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXoaNhom = new VPharma.GUI.VButton();
            this.btnLuuNhom = new VPharma.GUI.VButton();
            this.btnThemNhom = new VPharma.GUI.VButton();
            this.tabNSX = new System.Windows.Forms.TabPage();
            this.tlpNSX = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDsNSX = new VPharma.GUI.VCard();
            this.dgvNSX = new VPharma.GUI.VGrid();
            this.colTenNSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTTNSX = new VPharma.GUI.VCard();
            this.tlpTTNSX = new System.Windows.Forms.TableLayoutPanel();
            this.lblTenNSX = new VPharma.GUI.VTitle();
            this.pnlTenNSX = new VPharma.GUI.VInputPanel();
            this.txtTenNSX = new System.Windows.Forms.TextBox();
            this.lblQuocGia = new VPharma.GUI.VTitle();
            this.pnlQuocGia = new VPharma.GUI.VInputPanel();
            this.txtQuocGia = new System.Windows.Forms.TextBox();
            this.lblSoSanPhamNSX = new VPharma.GUI.VInfoBox();
            this.flpNutNSX = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXoaNSX = new VPharma.GUI.VButton();
            this.btnLuuNSX = new VPharma.GUI.VButton();
            this.btnThemNSX = new VPharma.GUI.VButton();
            this.tabDVT = new System.Windows.Forms.TabPage();
            this.tlpDVT = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDsDVT = new VPharma.GUI.VCard();
            this.dgvDVT = new VPharma.GUI.VGrid();
            this.colTenDVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTTDVT = new VPharma.GUI.VCard();
            this.tlpTTDVT = new System.Windows.Forms.TableLayoutPanel();
            this.lblTenDVT = new VPharma.GUI.VTitle();
            this.pnlTenDVT = new VPharma.GUI.VInputPanel();
            this.txtTenDVT = new System.Windows.Forms.TextBox();
            this.lblSoSanPhamDVT = new VPharma.GUI.VInfoBox();
            this.flpNutDVT = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXoaDVT = new VPharma.GUI.VButton();
            this.btnLuuDVT = new VPharma.GUI.VButton();
            this.btnThemDVT = new VPharma.GUI.VButton();
            this.tabDanhMuc.SuspendLayout();
            this.tabNhom.SuspendLayout();
            this.tlpNhom.SuspendLayout();
            this.pnlCayNhom.SuspendLayout();
            this.pnlTTNhom.SuspendLayout();
            this.tlpTTNhom.SuspendLayout();
            this.pnlTenNhom.SuspendLayout();
            this.flpNutNhom.SuspendLayout();
            this.tabNSX.SuspendLayout();
            this.tlpNSX.SuspendLayout();
            this.pnlDsNSX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNSX)).BeginInit();
            this.pnlTTNSX.SuspendLayout();
            this.tlpTTNSX.SuspendLayout();
            this.pnlTenNSX.SuspendLayout();
            this.pnlQuocGia.SuspendLayout();
            this.flpNutNSX.SuspendLayout();
            this.tabDVT.SuspendLayout();
            this.tlpDVT.SuspendLayout();
            this.pnlDsDVT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDVT)).BeginInit();
            this.pnlTTDVT.SuspendLayout();
            this.tlpTTDVT.SuspendLayout();
            this.pnlTenDVT.SuspendLayout();
            this.flpNutDVT.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabDanhMuc
            // 
            this.tabDanhMuc.Controls.Add(this.tabNhom);
            this.tabDanhMuc.Controls.Add(this.tabNSX);
            this.tabDanhMuc.Controls.Add(this.tabDVT);
            this.tabDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new System.Drawing.Size(1090, 650);
            this.tabDanhMuc.TabIndex = 0;
            // 
            // tabNhom
            // 
            this.tabNhom.Controls.Add(this.tlpNhom);
            this.tabNhom.Location = new System.Drawing.Point(0, 48);
            this.tabNhom.Name = "tabNhom";
            this.tabNhom.Size = new System.Drawing.Size(1090, 602);
            this.tabNhom.TabIndex = 0;
            this.tabNhom.Text = "Nhóm sản phẩm";
            // 
            // tlpNhom
            // 
            this.tlpNhom.ColumnCount = 2;
            this.tlpNhom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNhom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNhom.Controls.Add(this.pnlCayNhom, 0, 0);
            this.tlpNhom.Controls.Add(this.pnlTTNhom, 1, 0);
            this.tlpNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNhom.Name = "tlpNhom";
            this.tlpNhom.RowCount = 1;
            this.tlpNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNhom.Size = new System.Drawing.Size(1090, 602);
            this.tlpNhom.TabIndex = 0;
            // 
            // pnlCayNhom
            // 
            this.pnlCayNhom.Controls.Add(this.tvNhom);
            this.pnlCayNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCayNhom.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCayNhom.Name = "pnlCayNhom";
            this.pnlCayNhom.Size = new System.Drawing.Size(533, 602);
            this.pnlCayNhom.TabIndex = 0;
            this.pnlCayNhom.TieuDe = "Cây nhóm sản phẩm";
            // 
            // pnlTTNhom
            // 
            this.pnlTTNhom.Controls.Add(this.flpNutNhom);
            this.pnlTTNhom.Controls.Add(this.lblSoSanPham);
            this.pnlTTNhom.Controls.Add(this.tlpTTNhom);
            this.pnlTTNhom.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTTNhom.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTTNhom.Name = "pnlTTNhom";
            this.pnlTTNhom.Size = new System.Drawing.Size(545, 332);
            this.pnlTTNhom.TabIndex = 1;
            this.pnlTTNhom.TieuDe = "Thông tin nhóm";
            // 
            // tlpTTNhom
            // 
            this.tlpTTNhom.ColumnCount = 1;
            this.tlpTTNhom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTTNhom.Controls.Add(this.lblTenNhom, 0, 0);
            this.tlpTTNhom.Controls.Add(this.pnlTenNhom, 0, 1);
            this.tlpTTNhom.Controls.Add(this.lblNhomCha, 0, 2);
            this.tlpTTNhom.Controls.Add(this.cboNhomCha, 0, 3);
            this.tlpTTNhom.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTTNhom.Name = "tlpTTNhom";
            this.tlpTTNhom.RowCount = 5;
            this.tlpTTNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpTTNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTTNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpTTNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTTNhom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpTTNhom.Size = new System.Drawing.Size(513, 152);
            this.tlpTTNhom.TabIndex = 0;
            // 
            // lblSoSanPham
            // 
            this.lblSoSanPham.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSoSanPham.Loai = VPharma.GUI.VLoaiInfo.ChuY;
            this.lblSoSanPham.Name = "lblSoSanPham";
            this.lblSoSanPham.Size = new System.Drawing.Size(513, 56);
            this.lblSoSanPham.TabIndex = 1;
            this.lblSoSanPham.Visible = false;
            // 
            // flpNutNhom
            // 
            this.flpNutNhom.Controls.Add(this.btnXoaNhom);
            this.flpNutNhom.Controls.Add(this.btnLuuNhom);
            this.flpNutNhom.Controls.Add(this.btnThemNhom);
            this.flpNutNhom.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpNutNhom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutNhom.Name = "flpNutNhom";
            this.flpNutNhom.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutNhom.Size = new System.Drawing.Size(513, 56);
            this.flpNutNhom.TabIndex = 2;
            // 
            // btnXoaNhom
            // 
            this.btnXoaNhom.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaNhom.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoaNhom.Name = "btnXoaNhom";
            this.btnXoaNhom.Size = new System.Drawing.Size(80, 40);
            this.btnXoaNhom.TabIndex = 2;
            this.btnXoaNhom.Text = "Xóa";
            // 
            // btnLuuNhom
            // 
            this.btnLuuNhom.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuNhom.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuNhom.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuNhom.Name = "btnLuuNhom";
            this.btnLuuNhom.Size = new System.Drawing.Size(90, 40);
            this.btnLuuNhom.TabIndex = 1;
            this.btnLuuNhom.Text = "Lưu";
            // 
            // btnThemNhom
            // 
            this.btnThemNhom.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnThemNhom.Name = "btnThemNhom";
            this.btnThemNhom.Size = new System.Drawing.Size(120, 40);
            this.btnThemNhom.TabIndex = 0;
            this.btnThemNhom.Text = "Thêm nhóm";
            // 
            // tvNhom
            // 
            this.tvNhom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvNhom.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawAll;
            this.tvNhom.FullRowSelect = true;
            this.tvNhom.HideSelection = false;
            this.tvNhom.Indent = 24;
            this.tvNhom.ItemHeight = 34;
            this.tvNhom.Name = "tvNhom";
            this.tvNhom.ShowLines = false;
            this.tvNhom.Size = new System.Drawing.Size(489, 534);
            this.tvNhom.TabIndex = 0;
            this.tvNhom.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.tvNhom_DrawNode);
            // 
            // lblTenNhom
            // 
            this.lblTenNhom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenNhom.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenNhom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTenNhom.Name = "lblTenNhom";
            this.lblTenNhom.TabIndex = 0;
            this.lblTenNhom.Text = "Tên nhóm";
            // 
            // pnlTenNhom
            // 
            this.pnlTenNhom.Controls.Add(this.txtTenNhom);
            this.pnlTenNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTenNhom.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTenNhom.Name = "pnlTenNhom";
            this.pnlTenNhom.Size = new System.Drawing.Size(200, 42);
            this.pnlTenNhom.TabIndex = 1;
            // 
            // txtTenNhom
            // 
            this.txtTenNhom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenNhom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenNhom.MaxLength = 100;
            this.txtTenNhom.Name = "txtTenNhom";
            this.txtTenNhom.TabIndex = 0;
            // 
            // lblNhomCha
            // 
            this.lblNhomCha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNhomCha.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNhomCha.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhomCha.Name = "lblNhomCha";
            this.lblNhomCha.TabIndex = 2;
            this.lblNhomCha.Text = "Nhóm cha";
            // 
            // cboNhomCha
            // 
            this.cboNhomCha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhomCha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhomCha.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.cboNhomCha.Name = "cboNhomCha";
            this.cboNhomCha.TabIndex = 3;
            // 
            // tabNSX
            // 
            this.tabNSX.Controls.Add(this.tlpNSX);
            this.tabNSX.Location = new System.Drawing.Point(0, 48);
            this.tabNSX.Name = "tabNSX";
            this.tabNSX.Size = new System.Drawing.Size(1090, 602);
            this.tabNSX.TabIndex = 1;
            this.tabNSX.Text = "Nhà sản xuất";
            // 
            // tlpNSX
            // 
            this.tlpNSX.ColumnCount = 2;
            this.tlpNSX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNSX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNSX.Controls.Add(this.pnlDsNSX, 0, 0);
            this.tlpNSX.Controls.Add(this.pnlTTNSX, 1, 0);
            this.tlpNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNSX.Name = "tlpNSX";
            this.tlpNSX.RowCount = 1;
            this.tlpNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNSX.Size = new System.Drawing.Size(1090, 602);
            this.tlpNSX.TabIndex = 0;
            // 
            // pnlDsNSX
            // 
            this.pnlDsNSX.Controls.Add(this.dgvNSX);
            this.pnlDsNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDsNSX.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlDsNSX.Name = "pnlDsNSX";
            this.pnlDsNSX.Size = new System.Drawing.Size(533, 602);
            this.pnlDsNSX.TabIndex = 0;
            this.pnlDsNSX.TieuDe = "Danh sách nhà sản xuất";
            // 
            // pnlTTNSX
            // 
            this.pnlTTNSX.Controls.Add(this.flpNutNSX);
            this.pnlTTNSX.Controls.Add(this.lblSoSanPhamNSX);
            this.pnlTTNSX.Controls.Add(this.tlpTTNSX);
            this.pnlTTNSX.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTTNSX.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTTNSX.Name = "pnlTTNSX";
            this.pnlTTNSX.Size = new System.Drawing.Size(545, 332);
            this.pnlTTNSX.TabIndex = 1;
            this.pnlTTNSX.TieuDe = "Thông tin nhà sản xuất";
            // 
            // tlpTTNSX
            // 
            this.tlpTTNSX.ColumnCount = 1;
            this.tlpTTNSX.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTTNSX.Controls.Add(this.lblTenNSX, 0, 0);
            this.tlpTTNSX.Controls.Add(this.pnlTenNSX, 0, 1);
            this.tlpTTNSX.Controls.Add(this.lblQuocGia, 0, 2);
            this.tlpTTNSX.Controls.Add(this.pnlQuocGia, 0, 3);
            this.tlpTTNSX.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTTNSX.Name = "tlpTTNSX";
            this.tlpTTNSX.RowCount = 5;
            this.tlpTTNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpTTNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTTNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpTTNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTTNSX.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpTTNSX.Size = new System.Drawing.Size(513, 152);
            this.tlpTTNSX.TabIndex = 0;
            // 
            // lblSoSanPhamNSX
            // 
            this.lblSoSanPhamNSX.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSoSanPhamNSX.Loai = VPharma.GUI.VLoaiInfo.ChuY;
            this.lblSoSanPhamNSX.Name = "lblSoSanPhamNSX";
            this.lblSoSanPhamNSX.Size = new System.Drawing.Size(513, 56);
            this.lblSoSanPhamNSX.TabIndex = 1;
            this.lblSoSanPhamNSX.Visible = false;
            // 
            // flpNutNSX
            // 
            this.flpNutNSX.Controls.Add(this.btnXoaNSX);
            this.flpNutNSX.Controls.Add(this.btnLuuNSX);
            this.flpNutNSX.Controls.Add(this.btnThemNSX);
            this.flpNutNSX.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpNutNSX.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutNSX.Name = "flpNutNSX";
            this.flpNutNSX.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutNSX.Size = new System.Drawing.Size(513, 56);
            this.flpNutNSX.TabIndex = 2;
            // 
            // btnXoaNSX
            // 
            this.btnXoaNSX.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaNSX.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoaNSX.Name = "btnXoaNSX";
            this.btnXoaNSX.Size = new System.Drawing.Size(80, 40);
            this.btnXoaNSX.TabIndex = 2;
            this.btnXoaNSX.Text = "Xóa";
            // 
            // btnLuuNSX
            // 
            this.btnLuuNSX.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuNSX.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuNSX.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuNSX.Name = "btnLuuNSX";
            this.btnLuuNSX.Size = new System.Drawing.Size(90, 40);
            this.btnLuuNSX.TabIndex = 1;
            this.btnLuuNSX.Text = "Lưu";
            // 
            // btnThemNSX
            // 
            this.btnThemNSX.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnThemNSX.Name = "btnThemNSX";
            this.btnThemNSX.Size = new System.Drawing.Size(120, 40);
            this.btnThemNSX.TabIndex = 0;
            this.btnThemNSX.Text = "Thêm mới";
            // 
            // dgvNSX
            // 
            this.dgvNSX.AllowUserToAddRows = false;
            this.dgvNSX.AllowUserToDeleteRows = false;
            this.dgvNSX.AutoGenerateColumns = false;
            this.dgvNSX.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenNSX,
            this.colQuocGia});
            this.dgvNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNSX.Name = "dgvNSX";
            this.dgvNSX.ReadOnly = true;
            this.dgvNSX.TabIndex = 0;
            // 
            // colTenNSX
            // 
            this.colTenNSX.DataPropertyName = "TenNSX";
            this.colTenNSX.FillWeight = 65F;
            this.colTenNSX.HeaderText = "Tên nhà sản xuất";
            this.colTenNSX.Name = "colTenNSX";
            this.colTenNSX.ReadOnly = true;
            // 
            // colQuocGia
            // 
            this.colQuocGia.DataPropertyName = "QuocGia";
            this.colQuocGia.FillWeight = 35F;
            this.colQuocGia.HeaderText = "Quốc gia";
            this.colQuocGia.Name = "colQuocGia";
            this.colQuocGia.ReadOnly = true;
            // 
            // lblTenNSX
            // 
            this.lblTenNSX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenNSX.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenNSX.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTenNSX.Name = "lblTenNSX";
            this.lblTenNSX.TabIndex = 0;
            this.lblTenNSX.Text = "Tên nhà sản xuất";
            // 
            // pnlTenNSX
            // 
            this.pnlTenNSX.Controls.Add(this.txtTenNSX);
            this.pnlTenNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTenNSX.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTenNSX.Name = "pnlTenNSX";
            this.pnlTenNSX.Size = new System.Drawing.Size(200, 42);
            this.pnlTenNSX.TabIndex = 1;
            // 
            // txtTenNSX
            // 
            this.txtTenNSX.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenNSX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenNSX.MaxLength = 150;
            this.txtTenNSX.Name = "txtTenNSX";
            this.txtTenNSX.TabIndex = 0;
            // 
            // lblQuocGia
            // 
            this.lblQuocGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblQuocGia.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblQuocGia.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblQuocGia.Name = "lblQuocGia";
            this.lblQuocGia.TabIndex = 2;
            this.lblQuocGia.Text = "Quốc gia";
            // 
            // pnlQuocGia
            // 
            this.pnlQuocGia.Controls.Add(this.txtQuocGia);
            this.pnlQuocGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuocGia.Margin = new System.Windows.Forms.Padding(0);
            this.pnlQuocGia.Name = "pnlQuocGia";
            this.pnlQuocGia.Size = new System.Drawing.Size(200, 42);
            this.pnlQuocGia.TabIndex = 3;
            // 
            // txtQuocGia
            // 
            this.txtQuocGia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQuocGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtQuocGia.MaxLength = 50;
            this.txtQuocGia.Name = "txtQuocGia";
            this.txtQuocGia.TabIndex = 0;
            // 
            // tabDVT
            // 
            this.tabDVT.Controls.Add(this.tlpDVT);
            this.tabDVT.Location = new System.Drawing.Point(0, 48);
            this.tabDVT.Name = "tabDVT";
            this.tabDVT.Size = new System.Drawing.Size(1090, 602);
            this.tabDVT.TabIndex = 2;
            this.tabDVT.Text = "Đơn vị tính";
            // 
            // tlpDVT
            // 
            this.tlpDVT.ColumnCount = 2;
            this.tlpDVT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDVT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDVT.Controls.Add(this.pnlDsDVT, 0, 0);
            this.tlpDVT.Controls.Add(this.pnlTTDVT, 1, 0);
            this.tlpDVT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDVT.Name = "tlpDVT";
            this.tlpDVT.RowCount = 1;
            this.tlpDVT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDVT.Size = new System.Drawing.Size(1090, 602);
            this.tlpDVT.TabIndex = 0;
            // 
            // pnlDsDVT
            // 
            this.pnlDsDVT.Controls.Add(this.dgvDVT);
            this.pnlDsDVT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDsDVT.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlDsDVT.Name = "pnlDsDVT";
            this.pnlDsDVT.Size = new System.Drawing.Size(533, 602);
            this.pnlDsDVT.TabIndex = 0;
            this.pnlDsDVT.TieuDe = "Danh sách đơn vị tính";
            // 
            // pnlTTDVT
            // 
            this.pnlTTDVT.Controls.Add(this.flpNutDVT);
            this.pnlTTDVT.Controls.Add(this.lblSoSanPhamDVT);
            this.pnlTTDVT.Controls.Add(this.tlpTTDVT);
            this.pnlTTDVT.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTTDVT.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTTDVT.Name = "pnlTTDVT";
            this.pnlTTDVT.Size = new System.Drawing.Size(545, 256);
            this.pnlTTDVT.TabIndex = 1;
            this.pnlTTDVT.TieuDe = "Thông tin đơn vị tính";
            // 
            // tlpTTDVT
            // 
            this.tlpTTDVT.ColumnCount = 1;
            this.tlpTTDVT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTTDVT.Controls.Add(this.lblTenDVT, 0, 0);
            this.tlpTTDVT.Controls.Add(this.pnlTenDVT, 0, 1);
            this.tlpTTDVT.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTTDVT.Name = "tlpTTDVT";
            this.tlpTTDVT.RowCount = 3;
            this.tlpTTDVT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpTTDVT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTTDVT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpTTDVT.Size = new System.Drawing.Size(513, 76);
            this.tlpTTDVT.TabIndex = 0;
            // 
            // lblSoSanPhamDVT
            // 
            this.lblSoSanPhamDVT.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSoSanPhamDVT.Loai = VPharma.GUI.VLoaiInfo.ChuY;
            this.lblSoSanPhamDVT.Name = "lblSoSanPhamDVT";
            this.lblSoSanPhamDVT.Size = new System.Drawing.Size(513, 56);
            this.lblSoSanPhamDVT.TabIndex = 1;
            this.lblSoSanPhamDVT.Visible = false;
            // 
            // flpNutDVT
            // 
            this.flpNutDVT.Controls.Add(this.btnXoaDVT);
            this.flpNutDVT.Controls.Add(this.btnLuuDVT);
            this.flpNutDVT.Controls.Add(this.btnThemDVT);
            this.flpNutDVT.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpNutDVT.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutDVT.Name = "flpNutDVT";
            this.flpNutDVT.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutDVT.Size = new System.Drawing.Size(513, 56);
            this.flpNutDVT.TabIndex = 2;
            // 
            // btnXoaDVT
            // 
            this.btnXoaDVT.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaDVT.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoaDVT.Name = "btnXoaDVT";
            this.btnXoaDVT.Size = new System.Drawing.Size(80, 40);
            this.btnXoaDVT.TabIndex = 2;
            this.btnXoaDVT.Text = "Xóa";
            // 
            // btnLuuDVT
            // 
            this.btnLuuDVT.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuDVT.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuDVT.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuDVT.Name = "btnLuuDVT";
            this.btnLuuDVT.Size = new System.Drawing.Size(90, 40);
            this.btnLuuDVT.TabIndex = 1;
            this.btnLuuDVT.Text = "Lưu";
            // 
            // btnThemDVT
            // 
            this.btnThemDVT.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnThemDVT.Name = "btnThemDVT";
            this.btnThemDVT.Size = new System.Drawing.Size(120, 40);
            this.btnThemDVT.TabIndex = 0;
            this.btnThemDVT.Text = "Thêm mới";
            // 
            // dgvDVT
            // 
            this.dgvDVT.AllowUserToAddRows = false;
            this.dgvDVT.AllowUserToDeleteRows = false;
            this.dgvDVT.AutoGenerateColumns = false;
            this.dgvDVT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDVT});
            this.dgvDVT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDVT.Name = "dgvDVT";
            this.dgvDVT.ReadOnly = true;
            this.dgvDVT.TabIndex = 0;
            // 
            // colTenDVT
            // 
            this.colTenDVT.DataPropertyName = "TenDVT";
            this.colTenDVT.HeaderText = "Tên đơn vị tính";
            this.colTenDVT.Name = "colTenDVT";
            this.colTenDVT.ReadOnly = true;
            // 
            // lblTenDVT
            // 
            this.lblTenDVT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenDVT.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenDVT.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTenDVT.Name = "lblTenDVT";
            this.lblTenDVT.TabIndex = 0;
            this.lblTenDVT.Text = "Tên đơn vị tính";
            // 
            // pnlTenDVT
            // 
            this.pnlTenDVT.Controls.Add(this.txtTenDVT);
            this.pnlTenDVT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTenDVT.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTenDVT.Name = "pnlTenDVT";
            this.pnlTenDVT.Size = new System.Drawing.Size(200, 42);
            this.pnlTenDVT.TabIndex = 1;
            // 
            // txtTenDVT
            // 
            this.txtTenDVT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenDVT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenDVT.MaxLength = 30;
            this.txtTenDVT.Name = "txtTenDVT";
            this.txtTenDVT.TabIndex = 0;
            // 
            // FrmDanhMuc
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tabDanhMuc);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmDanhMuc";
            this.Text = "Quản lý danh mục";
            this.tabDanhMuc.ResumeLayout(false);
            this.tabNhom.ResumeLayout(false);
            this.tlpNhom.ResumeLayout(false);
            this.pnlCayNhom.ResumeLayout(false);
            this.pnlTTNhom.ResumeLayout(false);
            this.tlpTTNhom.ResumeLayout(false);
            this.tlpTTNhom.PerformLayout();
            this.pnlTenNhom.ResumeLayout(false);
            this.pnlTenNhom.PerformLayout();
            this.flpNutNhom.ResumeLayout(false);
            this.tabNSX.ResumeLayout(false);
            this.tlpNSX.ResumeLayout(false);
            this.pnlDsNSX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNSX)).EndInit();
            this.pnlTTNSX.ResumeLayout(false);
            this.tlpTTNSX.ResumeLayout(false);
            this.tlpTTNSX.PerformLayout();
            this.pnlTenNSX.ResumeLayout(false);
            this.pnlTenNSX.PerformLayout();
            this.pnlQuocGia.ResumeLayout(false);
            this.pnlQuocGia.PerformLayout();
            this.flpNutNSX.ResumeLayout(false);
            this.tabDVT.ResumeLayout(false);
            this.tlpDVT.ResumeLayout(false);
            this.pnlDsDVT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDVT)).EndInit();
            this.pnlTTDVT.ResumeLayout(false);
            this.tlpTTDVT.ResumeLayout(false);
            this.tlpTTDVT.PerformLayout();
            this.pnlTenDVT.ResumeLayout(false);
            this.pnlTenDVT.PerformLayout();
            this.flpNutDVT.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VPillTabs tabDanhMuc;
        private System.Windows.Forms.TabPage tabNhom;
        private System.Windows.Forms.TableLayoutPanel tlpNhom;
        private VPharma.GUI.VCard pnlCayNhom;
        private System.Windows.Forms.TreeView tvNhom;
        private VPharma.GUI.VCard pnlTTNhom;
        private System.Windows.Forms.TableLayoutPanel tlpTTNhom;
        private VPharma.GUI.VTitle lblTenNhom;
        private VPharma.GUI.VInputPanel pnlTenNhom;
        private System.Windows.Forms.TextBox txtTenNhom;
        private VPharma.GUI.VTitle lblNhomCha;
        private System.Windows.Forms.ComboBox cboNhomCha;
        private VPharma.GUI.VInfoBox lblSoSanPham;
        private System.Windows.Forms.FlowLayoutPanel flpNutNhom;
        private VPharma.GUI.VButton btnXoaNhom;
        private VPharma.GUI.VButton btnLuuNhom;
        private VPharma.GUI.VButton btnThemNhom;
        private System.Windows.Forms.TabPage tabNSX;
        private System.Windows.Forms.TableLayoutPanel tlpNSX;
        private VPharma.GUI.VCard pnlDsNSX;
        private VPharma.GUI.VGrid dgvNSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuocGia;
        private VPharma.GUI.VCard pnlTTNSX;
        private System.Windows.Forms.TableLayoutPanel tlpTTNSX;
        private VPharma.GUI.VTitle lblTenNSX;
        private VPharma.GUI.VInputPanel pnlTenNSX;
        private System.Windows.Forms.TextBox txtTenNSX;
        private VPharma.GUI.VTitle lblQuocGia;
        private VPharma.GUI.VInputPanel pnlQuocGia;
        private System.Windows.Forms.TextBox txtQuocGia;
        private VPharma.GUI.VInfoBox lblSoSanPhamNSX;
        private System.Windows.Forms.FlowLayoutPanel flpNutNSX;
        private VPharma.GUI.VButton btnXoaNSX;
        private VPharma.GUI.VButton btnLuuNSX;
        private VPharma.GUI.VButton btnThemNSX;
        private System.Windows.Forms.TabPage tabDVT;
        private System.Windows.Forms.TableLayoutPanel tlpDVT;
        private VPharma.GUI.VCard pnlDsDVT;
        private VPharma.GUI.VGrid dgvDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDVT;
        private VPharma.GUI.VCard pnlTTDVT;
        private System.Windows.Forms.TableLayoutPanel tlpTTDVT;
        private VPharma.GUI.VTitle lblTenDVT;
        private VPharma.GUI.VInputPanel pnlTenDVT;
        private System.Windows.Forms.TextBox txtTenDVT;
        private VPharma.GUI.VInfoBox lblSoSanPhamDVT;
        private System.Windows.Forms.FlowLayoutPanel flpNutDVT;
        private VPharma.GUI.VButton btnXoaDVT;
        private VPharma.GUI.VButton btnLuuDVT;
        private VPharma.GUI.VButton btnThemDVT;
    }
}
