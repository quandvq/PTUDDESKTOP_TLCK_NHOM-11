namespace VPharma.GUI.Kho
{
    partial class FrmTonKho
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
            this.pnlLoc = new VPharma.GUI.VCard();
            this.pnlTimKiem = new VPharma.GUI.VInputPanel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.btnTim = new VPharma.GUI.VButton();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.pnlNoiDung = new VPharma.GUI.VCard();
            this.tabMain = new VPharma.GUI.VPillTabs();
            this.tpTheoSanPham = new System.Windows.Forms.TabPage();
            this.dgvTheoSanPham = new VPharma.GUI.VGrid();
            this.tpTheoLo = new System.Windows.Forms.TabPage();
            this.dgvTheoLo = new VPharma.GUI.VGrid();
            this.pnlChuThich = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHetHan = new VPharma.GUI.VChip();
            this.lblHanGap = new VPharma.GUI.VChip();
            this.lblSapHetHan = new VPharma.GUI.VChip();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.tpCanhBao = new System.Windows.Forms.TabPage();
            this.dgvCanhBao = new VPharma.GUI.VGrid();
            this.tpLichSu = new System.Windows.Forms.TabPage();
            this.dgvLichSu = new VPharma.GUI.VGrid();
            this.pnlLoc.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tpTheoSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoSanPham)).BeginInit();
            this.tpTheoLo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLo)).BeginInit();
            this.pnlChuThich.SuspendLayout();
            this.tpCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBao)).BeginInit();
            this.tpLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLoc
            // 
            this.pnlLoc.Controls.Add(this.pnlTimKiem);
            this.pnlLoc.Controls.Add(this.cboNhom);
            this.pnlLoc.Controls.Add(this.btnTim);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(0, 0);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1090, 72);
            this.pnlLoc.TabIndex = 0;
            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Icon = VPharma.GUI.VIcon.TimKiem;
            this.pnlTimKiem.Location = new System.Drawing.Point(16, 16);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(762, 40);
            this.pnlTimKiem.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimKiem.Location = new System.Drawing.Point(40, 10);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(710, 18);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            // 
            // cboNhom
            // 
            this.cboNhom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.FormattingEnabled = true;
            this.cboNhom.Location = new System.Drawing.Point(790, 24);
            this.cboNhom.Name = "cboNhom";
            this.cboNhom.Size = new System.Drawing.Size(180, 25);
            this.cboNhom.TabIndex = 1;
            // 
            // btnTim
            // 
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnTim.Location = new System.Drawing.Point(982, 16);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(92, 40);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // pnlKhoangCach
            // 
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Location = new System.Drawing.Point(0, 72);
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach.TabIndex = 1;
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.Controls.Add(this.tabMain);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 84);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1090, 566);
            this.pnlNoiDung.TabIndex = 2;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tpTheoSanPham);
            this.tabMain.Controls.Add(this.tpTheoLo);
            this.tabMain.Controls.Add(this.tpCanhBao);
            this.tabMain.Controls.Add(this.tpLichSu);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(16, 16);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 1;
            this.tabMain.Size = new System.Drawing.Size(1058, 534);
            this.tabMain.TabIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tpTheoSanPham
            // 
            this.tpTheoSanPham.Controls.Add(this.dgvTheoSanPham);
            this.tpTheoSanPham.Location = new System.Drawing.Point(0, 48);
            this.tpTheoSanPham.Name = "tpTheoSanPham";
            this.tpTheoSanPham.Size = new System.Drawing.Size(1058, 486);
            this.tpTheoSanPham.TabIndex = 0;
            this.tpTheoSanPham.Text = "Theo sản phẩm";
            // 
            // dgvTheoSanPham
            // 
            this.dgvTheoSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoSanPham.Location = new System.Drawing.Point(0, 0);
            this.dgvTheoSanPham.Name = "dgvTheoSanPham";
            this.dgvTheoSanPham.Size = new System.Drawing.Size(1058, 486);
            this.dgvTheoSanPham.TabIndex = 0;
            // 
            // tpTheoLo
            // 
            this.tpTheoLo.Controls.Add(this.dgvTheoLo);
            this.tpTheoLo.Controls.Add(this.pnlChuThich);
            this.tpTheoLo.Location = new System.Drawing.Point(0, 48);
            this.tpTheoLo.Name = "tpTheoLo";
            this.tpTheoLo.Size = new System.Drawing.Size(1058, 486);
            this.tpTheoLo.TabIndex = 1;
            this.tpTheoLo.Text = "Theo lô";
            // 
            // dgvTheoLo
            // 
            this.dgvTheoLo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoLo.Location = new System.Drawing.Point(0, 0);
            this.dgvTheoLo.Name = "dgvTheoLo";
            this.dgvTheoLo.Size = new System.Drawing.Size(1058, 438);
            this.dgvTheoLo.TabIndex = 0;
            // 
            // pnlChuThich
            // 
            this.pnlChuThich.Controls.Add(this.lblHetHan);
            this.pnlChuThich.Controls.Add(this.lblHanGap);
            this.pnlChuThich.Controls.Add(this.lblSapHetHan);
            this.pnlChuThich.Controls.Add(this.lblGhiChu);
            this.pnlChuThich.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChuThich.Location = new System.Drawing.Point(0, 438);
            this.pnlChuThich.Name = "pnlChuThich";
            this.pnlChuThich.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlChuThich.Size = new System.Drawing.Size(1058, 48);
            this.pnlChuThich.TabIndex = 1;
            this.pnlChuThich.WrapContents = false;
            // 
            // lblHetHan
            // 
            this.lblHetHan.Location = new System.Drawing.Point(0, 14);
            this.lblHetHan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHetHan.Name = "lblHetHan";
            this.lblHetHan.Nen = VPharma.GUI.VNenChip.Loi;
            this.lblHetHan.Size = new System.Drawing.Size(100, 26);
            this.lblHetHan.TabIndex = 0;
            this.lblHetHan.Text = "0 lô hết hạn";
            // 
            // lblHanGap
            // 
            this.lblHanGap.Location = new System.Drawing.Point(108, 14);
            this.lblHanGap.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHanGap.Name = "lblHanGap";
            this.lblHanGap.Nen = VPharma.GUI.VNenChip.ChuY;
            this.lblHanGap.Size = new System.Drawing.Size(140, 26);
            this.lblHanGap.TabIndex = 1;
            this.lblHanGap.Text = "0 lô còn ≤ 30 ngày";
            // 
            // lblSapHetHan
            // 
            this.lblSapHetHan.Location = new System.Drawing.Point(256, 14);
            this.lblSapHetHan.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblSapHetHan.Name = "lblSapHetHan";
            this.lblSapHetHan.Nen = VPharma.GUI.VNenChip.ChuY;
            this.lblSapHetHan.Size = new System.Drawing.Size(150, 26);
            this.lblSapHetHan.TabIndex = 2;
            this.lblSapHetHan.Text = "0 lô còn 31–90 ngày";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(418, 18);
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(300, 19);
            this.lblGhiChu.TabIndex = 3;
            this.lblGhiChu.Text = "Lô hết hạn không được tính vào tồn bán được.";
            // 
            // tpCanhBao
            // 
            this.tpCanhBao.Controls.Add(this.dgvCanhBao);
            this.tpCanhBao.Location = new System.Drawing.Point(0, 48);
            this.tpCanhBao.Name = "tpCanhBao";
            this.tpCanhBao.Size = new System.Drawing.Size(1058, 486);
            this.tpCanhBao.TabIndex = 2;
            this.tpCanhBao.Text = "Cảnh báo";
            // 
            // dgvCanhBao
            // 
            this.dgvCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCanhBao.Location = new System.Drawing.Point(0, 0);
            this.dgvCanhBao.Name = "dgvCanhBao";
            this.dgvCanhBao.Size = new System.Drawing.Size(1058, 486);
            this.dgvCanhBao.TabIndex = 0;
            // 
            // tpLichSu
            // 
            this.tpLichSu.Controls.Add(this.dgvLichSu);
            this.tpLichSu.Location = new System.Drawing.Point(0, 48);
            this.tpLichSu.Name = "tpLichSu";
            this.tpLichSu.Size = new System.Drawing.Size(1058, 486);
            this.tpLichSu.TabIndex = 3;
            this.tpLichSu.Text = "Lịch sử nhập – xuất";
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.Location = new System.Drawing.Point(0, 0);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.Size = new System.Drawing.Size(1058, 486);
            this.dgvLichSu.TabIndex = 0;
            // 
            // FrmTonKho
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlKhoangCach);
            this.Controls.Add(this.pnlLoc);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tồn kho và cảnh báo";
            this.Load += new System.EventHandler(this.FrmTonKho_Load);
            this.pnlLoc.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tpTheoSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoSanPham)).EndInit();
            this.tpTheoLo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLo)).EndInit();
            this.pnlChuThich.ResumeLayout(false);
            this.pnlChuThich.PerformLayout();
            this.tpCanhBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBao)).EndInit();
            this.tpLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private VPharma.GUI.VCard pnlLoc;
        private VPharma.GUI.VInputPanel pnlTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboNhom;
        private VPharma.GUI.VButton btnTim;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private VPharma.GUI.VCard pnlNoiDung;
        private VPharma.GUI.VPillTabs tabMain;
        private System.Windows.Forms.TabPage tpTheoSanPham;
        private VPharma.GUI.VGrid dgvTheoSanPham;
        private System.Windows.Forms.TabPage tpTheoLo;
        private VPharma.GUI.VGrid dgvTheoLo;
        private System.Windows.Forms.FlowLayoutPanel pnlChuThich;
        private VPharma.GUI.VChip lblHetHan;
        private VPharma.GUI.VChip lblHanGap;
        private VPharma.GUI.VChip lblSapHetHan;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TabPage tpCanhBao;
        private VPharma.GUI.VGrid dgvCanhBao;
        private System.Windows.Forms.TabPage tpLichSu;
        private VPharma.GUI.VGrid dgvLichSu;
    }
}