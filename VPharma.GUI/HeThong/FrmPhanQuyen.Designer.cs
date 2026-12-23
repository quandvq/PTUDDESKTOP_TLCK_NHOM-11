namespace VPharma.GUI.HeThong
{
    partial class FrmPhanQuyen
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
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlVaiTro = new VPharma.GUI.VCard();
            this.lblGhiChu = new VPharma.GUI.VInfoBox();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.lstVaiTro = new System.Windows.Forms.ListBox();
            this.pnlQuyen = new VPharma.GUI.VCard();
            this.dgvPhanQuyen = new VPharma.GUI.VGrid();
            this.colNhomChucNang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenChucNang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuocPhep = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.flpNutTacVu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLuuPhanQuyen = new VPharma.GUI.VButton();
            this.btnBoChonTatCa = new VPharma.GUI.VButton();
            this.btnChonTatCa = new VPharma.GUI.VButton();
            this.tlpChinh.SuspendLayout();
            this.pnlVaiTro.SuspendLayout();
            this.pnlQuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanQuyen)).BeginInit();
            this.flpNutTacVu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpChinh
            // 
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Controls.Add(this.pnlVaiTro, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlQuyen, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(0, 0);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1090, 650);
            this.tlpChinh.TabIndex = 0;
            // 
            // pnlVaiTro
            // 
            this.pnlVaiTro.Controls.Add(this.lblGhiChu);
            this.pnlVaiTro.Controls.Add(this.pnlKhoangCach);
            this.pnlVaiTro.Controls.Add(this.lstVaiTro);
            this.pnlVaiTro.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlVaiTro.Name = "pnlVaiTro";
            this.pnlVaiTro.Size = new System.Drawing.Size(324, 272);
            this.pnlVaiTro.TabIndex = 0;
            this.pnlVaiTro.TieuDe = "Vai trò";
            // 
            // lstVaiTro
            // 
            this.lstVaiTro.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstVaiTro.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstVaiTro.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstVaiTro.FormattingEnabled = true;
            this.lstVaiTro.IntegralHeight = false;
            this.lstVaiTro.ItemHeight = 58;
            this.lstVaiTro.Name = "lstVaiTro";
            this.lstVaiTro.Size = new System.Drawing.Size(292, 120);
            this.lstVaiTro.TabIndex = 0;
            this.lstVaiTro.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstVaiTro_DrawItem);
            // 
            // pnlKhoangCach
            // 
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(292, 12);
            this.pnlKhoangCach.TabIndex = 1;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGhiChu.Loai = VPharma.GUI.VLoaiInfo.ThongTin;
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.NoiDung = "Thay đổi có hiệu lực từ lần đăng nhập tiếp theo.";
            this.lblGhiChu.Size = new System.Drawing.Size(292, 56);
            this.lblGhiChu.TabIndex = 2;
            // 
            // pnlQuyen
            // 
            this.pnlQuyen.Controls.Add(this.dgvPhanQuyen);
            this.pnlQuyen.Controls.Add(this.flpNutTacVu);
            this.pnlQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuyen.Margin = new System.Windows.Forms.Padding(0);
            this.pnlQuyen.Name = "pnlQuyen";
            this.pnlQuyen.Size = new System.Drawing.Size(750, 650);
            this.pnlQuyen.TabIndex = 1;
            // 
            // dgvPhanQuyen
            // 
            this.dgvPhanQuyen.AllowUserToAddRows = false;
            this.dgvPhanQuyen.AllowUserToDeleteRows = false;
            this.dgvPhanQuyen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNhomChucNang,
            this.colTenChucNang,
            this.colDuocPhep});
            this.dgvPhanQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhanQuyen.Name = "dgvPhanQuyen";
            this.dgvPhanQuyen.TabIndex = 0;
            this.dgvPhanQuyen.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvPhanQuyen_CellPainting);
            // 
            // colNhomChucNang
            // 
            this.colNhomChucNang.DataPropertyName = "NhomChucNang";
            this.colNhomChucNang.FillWeight = 28F;
            this.colNhomChucNang.HeaderText = "Nhóm";
            this.colNhomChucNang.Name = "colNhomChucNang";
            this.colNhomChucNang.ReadOnly = true;
            // 
            // colTenChucNang
            // 
            this.colTenChucNang.DataPropertyName = "TenChucNang";
            this.colTenChucNang.FillWeight = 52F;
            this.colTenChucNang.HeaderText = "Chức năng";
            this.colTenChucNang.Name = "colTenChucNang";
            this.colTenChucNang.ReadOnly = true;
            // 
            // colDuocPhep
            // 
            this.colDuocPhep.DataPropertyName = "DuocPhep";
            this.colDuocPhep.FillWeight = 20F;
            this.colDuocPhep.HeaderText = "Được phép";
            this.colDuocPhep.Name = "colDuocPhep";
            // 
            // flpNutTacVu
            // 
            this.flpNutTacVu.Controls.Add(this.btnLuuPhanQuyen);
            this.flpNutTacVu.Controls.Add(this.btnBoChonTatCa);
            this.flpNutTacVu.Controls.Add(this.btnChonTatCa);
            this.flpNutTacVu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNutTacVu.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutTacVu.Name = "flpNutTacVu";
            this.flpNutTacVu.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutTacVu.Size = new System.Drawing.Size(718, 52);
            this.flpNutTacVu.TabIndex = 1;
            // 
            // btnLuuPhanQuyen
            // 
            this.btnLuuPhanQuyen.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuPhanQuyen.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuPhanQuyen.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuPhanQuyen.Name = "btnLuuPhanQuyen";
            this.btnLuuPhanQuyen.Size = new System.Drawing.Size(170, 40);
            this.btnLuuPhanQuyen.TabIndex = 2;
            this.btnLuuPhanQuyen.Text = "Lưu phân quyền";
            // 
            // btnBoChonTatCa
            // 
            this.btnBoChonTatCa.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnBoChonTatCa.Name = "btnBoChonTatCa";
            this.btnBoChonTatCa.Size = new System.Drawing.Size(140, 40);
            this.btnBoChonTatCa.TabIndex = 1;
            this.btnBoChonTatCa.Text = "Bỏ chọn tất cả";
            // 
            // btnChonTatCa
            // 
            this.btnChonTatCa.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnChonTatCa.Name = "btnChonTatCa";
            this.btnChonTatCa.Size = new System.Drawing.Size(120, 40);
            this.btnChonTatCa.TabIndex = 0;
            this.btnChonTatCa.Text = "Chọn tất cả";
            // 
            // FrmPhanQuyen
            // 
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmPhanQuyen";
            this.Text = "Phân quyền chức năng";
            this.tlpChinh.ResumeLayout(false);
            this.pnlVaiTro.ResumeLayout(false);
            this.pnlQuyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanQuyen)).EndInit();
            this.flpNutTacVu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private VPharma.GUI.VCard pnlVaiTro;
        private VPharma.GUI.VInfoBox lblGhiChu;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private System.Windows.Forms.ListBox lstVaiTro;
        private VPharma.GUI.VCard pnlQuyen;
        private VPharma.GUI.VGrid dgvPhanQuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhomChucNang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenChucNang;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDuocPhep;
        private System.Windows.Forms.FlowLayoutPanel flpNutTacVu;
        private VPharma.GUI.VButton btnLuuPhanQuyen;
        private VPharma.GUI.VButton btnBoChonTatCa;
        private VPharma.GUI.VButton btnChonTatCa;
    }
}