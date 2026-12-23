using System;
using System.Windows.Forms;
using VPharma.BLL.KhuyenMai;
using VPharma.DTO.KhuyenMai;

namespace VPharma.GUI.KhuyenMai
{
    public partial class FrmKhuyenMai : ModuleFormBase
    {
        private readonly KhuyenMaiBLL _bll = new KhuyenMaiBLL();
        private readonly bool _laChuNhaThuoc;
        private int _maKMChon = 0;

        public FrmKhuyenMai(bool laChuNhaThuoc)
        {
            InitializeComponent();
            _laChuNhaThuoc = laChuNhaThuoc;
            btnThem.Enabled = btnLuu.Enabled = btnBatTat.Enabled = _laChuNhaThuoc;
        }

        private void FrmKhuyenMai_Load(object sender, EventArgs e)
        {
            cboLoai.Items.AddRange(new object[] { "Sản phẩm", "Đơn hàng" });
            cboHinhThuc.Items.AddRange(new object[] { "Phần trăm", "Số tiền" });
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dgvKhuyenMai.DataSource = _bll.LayTatCaKhuyenMai();

            string[] cotAn = { "MaKhuyenMai", "LoaiApDung", "HinhThucGiam", "GiaTriGiam", "GiamToiDa", "TuNgay", "DenNgay", "DangBat" };
            foreach (string col in cotAn)
            {
                if (dgvKhuyenMai.Columns.Contains(col))
                    dgvKhuyenMai.Columns[col].Visible = false;
            }

            if (dgvKhuyenMai.Columns.Contains("Tên chương trình"))
                dgvKhuyenMai.Columns["Tên chương trình"].FillWeight = 200;
            if (dgvKhuyenMai.Columns.Contains("Loại")) dgvKhuyenMai.Columns["Loại"].FillWeight = 70;
            if (dgvKhuyenMai.Columns.Contains("Giảm")) dgvKhuyenMai.Columns["Giảm"].FillWeight = 60;
            if (dgvKhuyenMai.Columns.Contains("Thời gian")) dgvKhuyenMai.Columns["Thời gian"].FillWeight = 100;
            if (dgvKhuyenMai.Columns.Contains("TT")) dgvKhuyenMai.Columns["TT"].FillWeight = 95;

            dgvVoucher.DataSource = _bll.LayTatCaVoucher();
        }

        // Cột TT vẽ badge qua VGrid.CotTrangThai (Đang chạy = Tốt, Sắp diễn ra = Thông tin,
        // Đã kết thúc = Trung tính, Đã tắt = Lỗi theo AppConstants).
        protected override void ApplyTheme()
        {
            lstSanPhamApDung.BackColor = ThemeManager.HeaderBackground;
            lstSanPhamApDung.ForeColor = ThemeManager.TextMain;
            lstSanPhamApDung.Font = ThemeManager.NoteFont;
        }

        // Đường kẻ mảnh phía trên tiêu đề "Sản phẩm áp dụng", tách khỏi các ô nhập.
        private void lblSanPhamApDung_Paint(object sender, PaintEventArgs e)
        {
            using (var but = new System.Drawing.Pen(ThemeManager.Border))
                e.Graphics.DrawLine(but, 0, 0, lblSanPhamApDung.Width, 0);
        }

        private void dgvVoucher_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[,] cot =
            {
                { "MaCode", "Mã voucher" }, { "HinhThucGiam", "Hình thức" }, { "GiaTriGiam", "Giá trị" },
                { "GiamToiDa", "Giảm tối đa" }, { "DonToiThieu", "Đơn tối thiểu" }, { "SoLuotToiDa", "Lượt tối đa" },
                { "SoLuotDaDung", "Đã dùng" }, { "TuNgay", "Từ ngày" }, { "DenNgay", "Đến ngày" }, { "DangBat", "Đang bật" }
            };
            for (int i = 0; i < cot.GetLength(0); i++)
                if (dgvVoucher.Columns.Contains(cot[i, 0])) dgvVoucher.Columns[cot[i, 0]].HeaderText = cot[i, 1];
            if (dgvVoucher.Columns.Contains("MaVoucher")) dgvVoucher.Columns["MaVoucher"].Visible = false;
            if (dgvVoucher.Columns.Contains("MaCode")) dgvVoucher.Columns["MaCode"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (dgvVoucher.Columns.Contains("TuNgay")) dgvVoucher.Columns["TuNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvVoucher.Columns.Contains("DenNgay")) dgvVoucher.Columns["DenNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvVoucher.Columns.Contains("GiaTriGiam")) dgvVoucher.Columns["GiaTriGiam"].DefaultCellStyle.Format = "#,##0.##";
        }

        private void dgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvKhuyenMai, e.RowIndex)) return;
            var r = dgvKhuyenMai.Rows[e.RowIndex];
            _maKMChon = Convert.ToInt32(r.Cells["MaKhuyenMai"].Value);
            txtTenKM.Text = r.Cells["Tên chương trình"].Value.ToString();
            cboLoai.Text = r.Cells["LoaiApDung"].Value.ToString();
            cboHinhThuc.Text = r.Cells["HinhThucGiam"].Value.ToString();
            txtGiaTri.Text = r.Cells["GiaTriGiam"].Value.ToString();
            txtGiamToiDa.Text = r.Cells["GiamToiDa"].Value?.ToString() ?? "";
            dtpTuNgay.Value = Convert.ToDateTime(r.Cells["TuNgay"].Value);
            dtpDenNgay.Value = Convert.ToDateTime(r.Cells["DenNgay"].Value);
            chkDangBat.Checked = Convert.ToBoolean(r.Cells["DangBat"].Value);

            lstSanPhamApDung.Items.Clear();
            if (cboLoai.Text == "Sản phẩm")
            {
                var dtSP = _bll.LaySanPhamTheoKhuyenMai(_maKMChon);
                foreach (System.Data.DataRow rowSP in dtSP.Rows)
                {
                    lstSanPhamApDung.Items.Add(rowSP["TenSanPham"].ToString());
                }
                lblSanPhamApDung.Text = $"Sản phẩm áp dụng ({dtSP.Rows.Count} sản phẩm)";
            }
            else
            {
                lblSanPhamApDung.Text = "Sản phẩm áp dụng (Áp dụng toàn đơn hàng)";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            decimal giaTri;
            if (!decimal.TryParse(txtGiaTri.Text.Trim(), out giaTri))
            {
                UiHelpers.ShowWarning("Giá trị giảm phải là số.");
                txtGiaTri.Focus();
                return;
            }
            decimal? giamToiDa = null;
            if (!string.IsNullOrWhiteSpace(txtGiamToiDa.Text))
            {
                decimal toiDa;
                if (!decimal.TryParse(txtGiamToiDa.Text.Trim(), out toiDa))
                {
                    UiHelpers.ShowWarning("Mức giảm tối đa phải là số hoặc để trống.");
                    txtGiamToiDa.Focus();
                    return;
                }
                giamToiDa = toiDa;
            }

            var km = new KhuyenMaiDTO
            {
                MaKhuyenMai = _maKMChon,
                TenKhuyenMai = txtTenKM.Text.Trim(),
                LoaiApDung = cboLoai.Text,
                HinhThucGiam = cboHinhThuc.Text,
                GiaTriGiam = giaTri,
                GiamToiDa = giamToiDa,
                TuNgay = dtpTuNgay.Value,
                DenNgay = dtpDenNgay.Value,
                DangBat = chkDangBat.Checked
            };
            var ketQua = _bll.LuuKhuyenMai(km);
            UiHelpers.ShowResult(ketQua);
            if (ketQua.Success) TaiDuLieu();
        }

        private void btnBatTat_Click(object sender, EventArgs e)
        {
            if (_maKMChon == 0)
            {
                UiHelpers.WarnSelect("chương trình khuyến mãi");
                return;
            }
            var ketQua = _bll.BatTatKhuyenMai(_maKMChon, !chkDangBat.Checked);
            UiHelpers.ShowResult(ketQua);
            if (ketQua.Success)
            {
                chkDangBat.Checked = !chkDangBat.Checked;
                TaiDuLieu();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _maKMChon = 0;
            txtTenKM.Clear();
            txtGiaTri.Clear();
            txtGiamToiDa.Clear();
            chkDangBat.Checked = true;
            lstSanPhamApDung.Items.Clear();
            lblSanPhamApDung.Text = "Sản phẩm áp dụng (0 sản phẩm)";
        }
    }
}