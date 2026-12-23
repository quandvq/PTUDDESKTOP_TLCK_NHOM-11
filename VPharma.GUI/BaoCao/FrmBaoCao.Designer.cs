namespace VPharma.GUI.BaoCao
{
    partial class FrmBaoCao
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
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.groupBox2 = new VPharma.GUI.VCard();
            this.tlpThamSo = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new VPharma.GUI.VTitle();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label5 = new VPharma.GUI.VTitle();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label6 = new VPharma.GUI.VTitle();
            this.cboGomTheo = new System.Windows.Forms.ComboBox();
            this.btnXemBaoCao = new VPharma.GUI.VButton();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.groupBox1 = new VPharma.GUI.VCard();
            this.lstLoaiBaoCao = new System.Windows.Forms.ListBox();
            this.pnlBaoCao = new VPharma.GUI.VCard();
            this.rpvBaoCao = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.flpTrang = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTrangTruoc = new VPharma.GUI.VButton();
            this.lblTrang = new VPharma.GUI.VTitle();
            this.btnTrangSau = new VPharma.GUI.VButton();
            this.flpXuat = new System.Windows.Forms.FlowLayoutPanel();
            this.btnIn = new VPharma.GUI.VButton();
            this.btnXuat = new VPharma.GUI.VButton();
            this.tlpChinh.SuspendLayout();
            this.pnlTrai.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tlpThamSo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlBaoCao.SuspendLayout();
            this.pnlCongCu.SuspendLayout();
            this.flpTrang.SuspendLayout();
            this.flpXuat.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpChinh
            // 
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 316F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Controls.Add(this.pnlTrai, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlBaoCao, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(0, 0);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1090, 650);
            this.tlpChinh.TabIndex = 0;
            // 
            // pnlTrai
            // 
            this.pnlTrai.AutoScroll = true;
            this.pnlTrai.Controls.Add(this.groupBox2);
            this.pnlTrai.Controls.Add(this.pnlKhoangCach);
            this.pnlTrai.Controls.Add(this.groupBox1);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Size = new System.Drawing.Size(300, 650);
            this.pnlTrai.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstLoaiBaoCao);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 300);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TieuDe = "Loại báo cáo";
            // 
            // lstLoaiBaoCao
            // 
            this.lstLoaiBaoCao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstLoaiBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLoaiBaoCao.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstLoaiBaoCao.FormattingEnabled = true;
            this.lstLoaiBaoCao.IntegralHeight = false;
            this.lstLoaiBaoCao.ItemHeight = 46;
            this.lstLoaiBaoCao.Items.AddRange(new object[] {
            "Doanh thu theo ngày / tháng",
            "Doanh số theo nhân viên",
            "Sản phẩm bán chạy",
            "Tồn kho và hàng sắp hết hạn",
            "Nhập hàng theo nhà cung cấp"});
            this.lstLoaiBaoCao.Name = "lstLoaiBaoCao";
            this.lstLoaiBaoCao.TabIndex = 0;
            this.lstLoaiBaoCao.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstLoaiBaoCao_DrawItem);
            this.lstLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.lstLoaiBaoCao_SelectedIndexChanged);
            // 
            // pnlKhoangCach
            // 
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(300, 12);
            this.pnlKhoangCach.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tlpThamSo);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(300, 300);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TieuDe = "Tham số";
            // 
            // tlpThamSo
            // 
            this.tlpThamSo.ColumnCount = 1;
            this.tlpThamSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThamSo.Controls.Add(this.label4, 0, 0);
            this.tlpThamSo.Controls.Add(this.dtpTuNgay, 0, 1);
            this.tlpThamSo.Controls.Add(this.label5, 0, 2);
            this.tlpThamSo.Controls.Add(this.dtpDenNgay, 0, 3);
            this.tlpThamSo.Controls.Add(this.label6, 0, 4);
            this.tlpThamSo.Controls.Add(this.cboGomTheo, 0, 5);
            this.tlpThamSo.Controls.Add(this.btnXemBaoCao, 0, 6);
            this.tlpThamSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThamSo.Name = "tlpThamSo";
            this.tlpThamSo.RowCount = 7;
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpThamSo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpThamSo.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label4.Name = "label4";
            this.label4.TabIndex = 0;
            this.label4.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label5.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label5.Name = "label5";
            this.label5.TabIndex = 2;
            this.label5.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label6.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label6.Name = "label6";
            this.label6.TabIndex = 4;
            this.label6.Text = "Gom theo";
            // 
            // cboGomTheo
            // 
            this.cboGomTheo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboGomTheo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGomTheo.Items.AddRange(new object[] {
            "Ngày",
            "Tháng"});
            this.cboGomTheo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cboGomTheo.Name = "cboGomTheo";
            this.cboGomTheo.TabIndex = 5;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXemBaoCao.Icon = VPharma.GUI.VIcon.BaoCao;
            this.btnXemBaoCao.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnXemBaoCao.Margin = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.TabIndex = 6;
            this.btnXemBaoCao.Text = "Xem báo cáo";
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // pnlBaoCao
            // 
            this.pnlBaoCao.Controls.Add(this.rpvBaoCao);
            this.pnlBaoCao.Controls.Add(this.pnlCongCu);
            this.pnlBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBaoCao.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBaoCao.Name = "pnlBaoCao";
            this.pnlBaoCao.Size = new System.Drawing.Size(774, 650);
            this.pnlBaoCao.TabIndex = 1;
            // 
            // pnlCongCu
            // 
            this.pnlCongCu.Controls.Add(this.flpXuat);
            this.pnlCongCu.Controls.Add(this.flpTrang);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(742, 52);
            this.pnlCongCu.TabIndex = 0;
            this.pnlCongCu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCongCu_Paint);
            // 
            // flpTrang
            // 
            this.flpTrang.AutoSize = true;
            this.flpTrang.Controls.Add(this.btnTrangTruoc);
            this.flpTrang.Controls.Add(this.lblTrang);
            this.flpTrang.Controls.Add(this.btnTrangSau);
            this.flpTrang.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpTrang.Name = "flpTrang";
            this.flpTrang.TabIndex = 0;
            this.flpTrang.WrapContents = false;
            // 
            // btnTrangTruoc
            // 
            this.btnTrangTruoc.Icon = VPharma.GUI.VIcon.Truoc;
            this.btnTrangTruoc.Margin = new System.Windows.Forms.Padding(0);
            this.btnTrangTruoc.Name = "btnTrangTruoc";
            this.btnTrangTruoc.Size = new System.Drawing.Size(40, 36);
            this.btnTrangTruoc.TabIndex = 0;
            this.btnTrangTruoc.Click += new System.EventHandler(this.btnTrangTruoc_Click);
            // 
            // lblTrang
            // 
            this.lblTrang.AutoSize = false;
            this.lblTrang.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTrang.Margin = new System.Windows.Forms.Padding(0);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new System.Drawing.Size(64, 36);
            this.lblTrang.TabIndex = 1;
            this.lblTrang.Text = "0 / 0";
            this.lblTrang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTrangSau
            // 
            this.btnTrangSau.Icon = VPharma.GUI.VIcon.Sau;
            this.btnTrangSau.Margin = new System.Windows.Forms.Padding(0);
            this.btnTrangSau.Name = "btnTrangSau";
            this.btnTrangSau.Size = new System.Drawing.Size(40, 36);
            this.btnTrangSau.TabIndex = 2;
            this.btnTrangSau.Click += new System.EventHandler(this.btnTrangSau_Click);
            // 
            // flpXuat
            // 
            this.flpXuat.AutoSize = true;
            this.flpXuat.Controls.Add(this.btnIn);
            this.flpXuat.Controls.Add(this.btnXuat);
            this.flpXuat.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpXuat.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpXuat.Name = "flpXuat";
            this.flpXuat.TabIndex = 1;
            this.flpXuat.WrapContents = false;
            // 
            // btnIn
            // 
            this.btnIn.Icon = VPharma.GUI.VIcon.In;
            this.btnIn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(80, 36);
            this.btnIn.TabIndex = 1;
            this.btnIn.Text = "In";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.Icon = VPharma.GUI.VIcon.Xuat;
            this.btnXuat.Margin = new System.Windows.Forms.Padding(0);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(160, 36);
            this.btnXuat.TabIndex = 0;
            this.btnXuat.Text = "Xuất PDF / Excel";
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // rpvBaoCao
            // 
            this.rpvBaoCao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rpvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpvBaoCao.Name = "rpvBaoCao";
            this.rpvBaoCao.ServerReport.BearerToken = null;
            this.rpvBaoCao.ShowToolBar = false;
            this.rpvBaoCao.TabIndex = 1;
            this.rpvBaoCao.RenderingComplete += new Microsoft.Reporting.WinForms.RenderingCompleteEventHandler(this.rpvBaoCao_RenderingComplete);
            this.rpvBaoCao.PageNavigation += new Microsoft.Reporting.WinForms.PageNavigationEventHandler(this.rpvBaoCao_PageNavigation);
            // 
            // FrmBaoCao
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmBaoCao";
            this.Text = "Báo cáo";
            this.tlpChinh.ResumeLayout(false);
            this.pnlTrai.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tlpThamSo.ResumeLayout(false);
            this.tlpThamSo.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.pnlBaoCao.ResumeLayout(false);
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.flpTrang.ResumeLayout(false);
            this.flpXuat.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.Panel pnlTrai;
        private VPharma.GUI.VCard groupBox1;
        private System.Windows.Forms.ListBox lstLoaiBaoCao;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private VPharma.GUI.VCard groupBox2;
        private System.Windows.Forms.TableLayoutPanel tlpThamSo;
        private VPharma.GUI.VTitle label4;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private VPharma.GUI.VTitle label5;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private VPharma.GUI.VTitle label6;
        private System.Windows.Forms.ComboBox cboGomTheo;
        private VPharma.GUI.VButton btnXemBaoCao;
        private VPharma.GUI.VCard pnlBaoCao;
        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.FlowLayoutPanel flpTrang;
        private VPharma.GUI.VButton btnTrangTruoc;
        private VPharma.GUI.VTitle lblTrang;
        private VPharma.GUI.VButton btnTrangSau;
        private System.Windows.Forms.FlowLayoutPanel flpXuat;
        private VPharma.GUI.VButton btnIn;
        private VPharma.GUI.VButton btnXuat;
        private Microsoft.Reporting.WinForms.ReportViewer rpvBaoCao;
    }
}