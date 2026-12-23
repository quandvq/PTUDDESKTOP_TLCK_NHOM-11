namespace VPharma.GUI.BanHang
{
    partial class FrmTraHang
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
            this.label3 = new VPharma.GUI.VTitle();
            this.pnlSoHoaDon = new VPharma.GUI.VInputPanel();
            this.txtSoHoaDon = new System.Windows.Forms.TextBox();
            this.btnTraCuu = new VPharma.GUI.VButton();
            this.btnTraTatCa = new VPharma.GUI.VButton();
            this.lblThongTinHoaDon = new VPharma.GUI.VChip();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.pnlChiTiet = new VPharma.GUI.VCard();
            this.dgvSanPham = new VPharma.GUI.VGrid();
            this.lblGoiYNhap = new System.Windows.Forms.Label();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaMua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSLTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTienHoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpDuoi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLyDo = new System.Windows.Forms.Panel();
            this.label4 = new VPharma.GUI.VTitle();
            this.pnlLyDoNhap = new VPharma.GUI.VInputPanel();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblGiaTriDiem = new System.Windows.Forms.Label();
            this.label6 = new VPharma.GUI.VTitle();
            this.lblGiaTriTien = new System.Windows.Forms.Label();
            this.btnLamLai = new VPharma.GUI.VButton();
            this.btnLuuPhieu = new VPharma.GUI.VButton();
            this.groupBox1.SuspendLayout();
            this.pnlSoHoaDon.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.tlpDuoi.SuspendLayout();
            this.pnlLyDo.SuspendLayout();
            this.pnlLyDoNhap.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.pnlSoHoaDon);
            this.groupBox1.Controls.Add(this.btnTraCuu);
            this.groupBox1.Controls.Add(this.btnTraTatCa);
            this.groupBox1.Controls.Add(this.lblThongTinHoaDon);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1090, 142);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TieuDe = "Hóa đơn gốc";
            //
            // label3
            //
            this.label3.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label3.Location = new System.Drawing.Point(16, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Số hóa đơn gốc";
            //
            // pnlSoHoaDon
            //
            this.pnlSoHoaDon.Controls.Add(this.txtSoHoaDon);
            this.pnlSoHoaDon.Location = new System.Drawing.Point(16, 72);
            this.pnlSoHoaDon.Name = "pnlSoHoaDon";
            this.pnlSoHoaDon.Size = new System.Drawing.Size(240, 40);
            this.pnlSoHoaDon.TabIndex = 1;
            //
            // txtSoHoaDon
            //
            this.txtSoHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoHoaDon.Location = new System.Drawing.Point(12, 10);
            this.txtSoHoaDon.Name = "txtSoHoaDon";
            this.txtSoHoaDon.Size = new System.Drawing.Size(216, 18);
            this.txtSoHoaDon.TabIndex = 0;
            //
            // btnTraCuu
            //
            this.btnTraCuu.Icon = VPharma.GUI.VIcon.TimKiem;
            this.btnTraCuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnTraCuu.Location = new System.Drawing.Point(268, 72);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(120, 40);
            this.btnTraCuu.TabIndex = 2;
            this.btnTraCuu.Text = "Tra cứu";
            //
            // btnTraTatCa
            //
            this.btnTraTatCa.Enabled = false;
            this.btnTraTatCa.Icon = VPharma.GUI.VIcon.TraHang;
            this.btnTraTatCa.Kind = VPharma.GUI.ThemeManager.ButtonKind.Tonal;
            this.btnTraTatCa.Location = new System.Drawing.Point(400, 72);
            this.btnTraTatCa.Name = "btnTraTatCa";
            this.btnTraTatCa.Size = new System.Drawing.Size(140, 40);
            this.btnTraTatCa.TabIndex = 3;
            this.btnTraTatCa.Text = "Trả tất cả";
            //
            // lblThongTinHoaDon
            //
            this.lblThongTinHoaDon.Icon = VPharma.GUI.VIcon.ThongTin;
            this.lblThongTinHoaDon.Location = new System.Drawing.Point(552, 76);
            this.lblThongTinHoaDon.Name = "lblThongTinHoaDon";
            this.lblThongTinHoaDon.Nen = VPharma.GUI.VNenChip.ThongTin;
            this.lblThongTinHoaDon.Size = new System.Drawing.Size(140, 32);
            this.lblThongTinHoaDon.TabIndex = 4;
            this.lblThongTinHoaDon.Text = "Thông tin hóa đơn";
            this.lblThongTinHoaDon.Visible = false;
            //
            // pnlKhoangCach
            //
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Location = new System.Drawing.Point(0, 142);
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(1090, 12);
            this.pnlKhoangCach.TabIndex = 1;
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.Controls.Add(this.dgvSanPham);
            this.pnlChiTiet.Controls.Add(this.lblGoiYNhap);
            this.pnlChiTiet.Controls.Add(this.tlpDuoi);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Location = new System.Drawing.Point(0, 154);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(1090, 496);
            this.pnlChiTiet.TabIndex = 2;
            //
            // dgvSanPham
            //
            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colDaMua,
            this.colDaTra,
            this.colSLTra,
            this.colTinhTrang,
            this.colTienHoan});
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(16, 16);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.Size = new System.Drawing.Size(1058, 356);
            this.dgvSanPham.TabIndex = 0;
            this.dgvSanPham.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvSanPham_CellPainting);
            //
            // colSanPham
            //
            this.colSanPham.FillWeight = 260F;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            //
            // colDaMua
            //
            this.colDaMua.HeaderText = "Đã mua";
            this.colDaMua.Name = "colDaMua";
            this.colDaMua.ReadOnly = true;
            //
            // colDaTra
            //
            this.colDaTra.HeaderText = "Đã trả";
            this.colDaTra.Name = "colDaTra";
            this.colDaTra.ReadOnly = true;
            //
            // colSLTra
            //
            this.colSLTra.HeaderText = "SL trả lần này";
            this.colSLTra.Name = "colSLTra";
            //
            // colTinhTrang
            //
            this.colTinhTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colTinhTrang.HeaderText = "Tình trạng hàng";
            this.colTinhTrang.Name = "colTinhTrang";
            //
            // colTienHoan
            //
            this.colTienHoan.HeaderText = "Tiền hoàn";
            this.colTienHoan.Name = "colTienHoan";
            this.colTienHoan.ReadOnly = true;
            //
            // lblGoiYNhap
            //
            this.lblGoiYNhap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGoiYNhap.Location = new System.Drawing.Point(16, 342);
            this.lblGoiYNhap.Name = "lblGoiYNhap";
            this.lblGoiYNhap.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblGoiYNhap.Size = new System.Drawing.Size(1058, 30);
            this.lblGoiYNhap.TabIndex = 2;
            this.lblGoiYNhap.Text = "Nhập số lượng vào cột SL trả lần này, hoặc bấm “Trả tất cả”.";
            //
            // tlpDuoi
            //
            this.tlpDuoi.ColumnCount = 2;
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDuoi.Controls.Add(this.pnlLyDo, 0, 0);
            this.tlpDuoi.Controls.Add(this.groupBox2, 1, 0);
            this.tlpDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpDuoi.Location = new System.Drawing.Point(16, 372);
            this.tlpDuoi.Name = "tlpDuoi";
            this.tlpDuoi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.tlpDuoi.RowCount = 1;
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDuoi.Size = new System.Drawing.Size(1058, 108);
            this.tlpDuoi.TabIndex = 1;
            //
            // pnlLyDo
            //
            this.pnlLyDo.Controls.Add(this.label4);
            this.pnlLyDo.Controls.Add(this.pnlLyDoNhap);
            this.pnlLyDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLyDo.Location = new System.Drawing.Point(0, 16);
            this.pnlLyDo.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlLyDo.Name = "pnlLyDo";
            this.pnlLyDo.Size = new System.Drawing.Size(513, 92);
            this.pnlLyDo.TabIndex = 0;
            //
            // label4
            //
            this.label4.Level = VPharma.GUI.VTitleLevel.Caption;
            this.label4.Location = new System.Drawing.Point(0, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Lý do trả";
            //
            // pnlLyDoNhap
            //
            this.pnlLyDoNhap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLyDoNhap.Controls.Add(this.txtLyDo);
            this.pnlLyDoNhap.Location = new System.Drawing.Point(0, 42);
            this.pnlLyDoNhap.Name = "pnlLyDoNhap";
            this.pnlLyDoNhap.Size = new System.Drawing.Size(513, 40);
            this.pnlLyDoNhap.TabIndex = 1;
            //
            // txtLyDo
            //
            this.txtLyDo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLyDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLyDo.Location = new System.Drawing.Point(12, 10);
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(489, 18);
            this.txtLyDo.TabIndex = 0;
            //
            // groupBox2
            //
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.lblGiaTriDiem);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.lblGiaTriTien);
            this.groupBox2.Controls.Add(this.btnLamLai);
            this.groupBox2.Controls.Add(this.btnLuuPhieu);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(529, 16);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(529, 92);
            this.groupBox2.TabIndex = 1;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "Điểm thu hồi";
            //
            // lblGiaTriDiem
            //
            this.lblGiaTriDiem.AutoSize = true;
            this.lblGiaTriDiem.Location = new System.Drawing.Point(120, 16);
            this.lblGiaTriDiem.Name = "lblGiaTriDiem";
            this.lblGiaTriDiem.Size = new System.Drawing.Size(51, 19);
            this.lblGiaTriDiem.TabIndex = 1;
            this.lblGiaTriDiem.Text = "0 điểm";
            //
            // label6
            //
            this.label6.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.label6.Location = new System.Drawing.Point(16, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Tổng tiền hoàn";
            //
            // lblGiaTriTien
            //
            this.lblGiaTriTien.AutoSize = true;
            this.lblGiaTriTien.Location = new System.Drawing.Point(130, 42);
            this.lblGiaTriTien.Name = "lblGiaTriTien";
            this.lblGiaTriTien.Size = new System.Drawing.Size(32, 30);
            this.lblGiaTriTien.TabIndex = 3;
            this.lblGiaTriTien.Text = "0 đ";
            //
            // btnLamLai
            //
            this.btnLamLai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamLai.Location = new System.Drawing.Point(255, 26);
            this.btnLamLai.Name = "btnLamLai";
            this.btnLamLai.Size = new System.Drawing.Size(100, 40);
            this.btnLamLai.TabIndex = 4;
            this.btnLamLai.Text = "Làm lại";
            //
            // btnLuuPhieu
            //
            this.btnLuuPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuPhieu.Icon = VPharma.GUI.VIcon.Luu;
            this.btnLuuPhieu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuPhieu.Location = new System.Drawing.Point(365, 26);
            this.btnLuuPhieu.Name = "btnLuuPhieu";
            this.btnLuuPhieu.Size = new System.Drawing.Size(148, 40);
            this.btnLuuPhieu.TabIndex = 5;
            this.btnLuuPhieu.Text = "Lưu phiếu trả";
            //
            // FrmTraHang
            //
            this.ClientSize = new System.Drawing.Size(1090, 650);
            this.Controls.Add(this.pnlChiTiet);
            this.Controls.Add(this.pnlKhoangCach);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmTraHang";
            this.Text = "Khách trả hàng";
            this.groupBox1.ResumeLayout(false);
            this.pnlSoHoaDon.ResumeLayout(false);
            this.pnlSoHoaDon.PerformLayout();
            this.pnlChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.tlpDuoi.ResumeLayout(false);
            this.pnlLyDo.ResumeLayout(false);
            this.pnlLyDoNhap.ResumeLayout(false);
            this.pnlLyDoNhap.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private VPharma.GUI.VCard groupBox1;
        private VPharma.GUI.VTitle label3;
        private VPharma.GUI.VInputPanel pnlSoHoaDon;
        private System.Windows.Forms.TextBox txtSoHoaDon;
        private VPharma.GUI.VChip lblThongTinHoaDon;
        private VPharma.GUI.VButton btnTraCuu;
        private VPharma.GUI.VButton btnTraTatCa;
        private System.Windows.Forms.Label lblGoiYNhap;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private VPharma.GUI.VCard pnlChiTiet;
        private VPharma.GUI.VGrid dgvSanPham;
        private System.Windows.Forms.TableLayoutPanel tlpDuoi;
        private System.Windows.Forms.Panel pnlLyDo;
        private VPharma.GUI.VTitle label4;
        private VPharma.GUI.VInputPanel pnlLyDoNhap;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Panel groupBox2;
        private System.Windows.Forms.Label lblGiaTriDiem;
        private VPharma.GUI.VTitle label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblGiaTriTien;
        private VPharma.GUI.VButton btnLamLai;
        private VPharma.GUI.VButton btnLuuPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaMua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSLTra;
        private System.Windows.Forms.DataGridViewComboBoxColumn colTinhTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTienHoan;
    }
}
