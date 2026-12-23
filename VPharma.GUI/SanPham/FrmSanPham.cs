using System;
using System.Data;
using System.Windows.Forms;
using VPharma.BLL.SanPham;
using VPharma.DTO.SanPham;

namespace VPharma.GUI.SanPham
{
    public partial class FrmSanPham : ModuleFormBase
    {
        private readonly SanPhamBLL _bll = new SanPhamBLL();
        private int _selectedMaSP = 0;
        private string _selectedTrangThai = "";

        private void NapComboBox()
        {
            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả");
            cboLocTrangThai.Items.Add("Đang kinh doanh");
            cboLocTrangThai.Items.Add("Ngừng kinh doanh");
            cboLocTrangThai.SelectedIndex = 0;

            DataTable dtNhom = _bll.GetNhomSanPham();
            DataTable dtNhomLoc = dtNhom.Copy();
            DataRow drAll = dtNhomLoc.NewRow();
            drAll["MaNhom"] = 0;
            drAll["TenNhom"] = "-- Tất cả nhóm --";
            dtNhomLoc.Rows.InsertAt(drAll, 0);

            cboLocNhom.DataSource = dtNhomLoc;
            cboLocNhom.DisplayMember = "TenNhom";
            cboLocNhom.ValueMember = "MaNhom";

            cboNhom.DataSource = dtNhom;
            cboNhom.DisplayMember = "TenNhom";
            cboNhom.ValueMember = "MaNhom";

            cboNSX.DataSource = _bll.GetNhaSanXuat();
            cboNSX.DisplayMember = "TenNSX";
            cboNSX.ValueMember = "MaNSX";

            cboDVT.DataSource = _bll.GetDonViTinh();
            cboDVT.DisplayMember = "TenDVT";
            cboDVT.ValueMember = "MaDVT";
        }

        private void LoadDanhSach()
        {
            string tuKhoa = txtTim.Text.Trim();
            int maNhom = cboLocNhom.SelectedValue != null ? Convert.ToInt32(cboLocNhom.SelectedValue) : 0;
            string trangThai = cboLocTrangThai.SelectedItem?.ToString() ?? "";

            dgvSanPham.DataSource = _bll.GetAll(tuKhoa, maNhom, trangThai);
        }

        private void XoaTrangForm()
        {
            _selectedMaSP = 0;
            _selectedTrangThai = "";
            txtMaVach.Clear();
            txtTenSP.Clear();
            txtHoatChat.Clear();
            txtHamLuong.Clear();
            txtGiaBan.Clear();
            txtMucTon.Clear();
            chkKeDon.Checked = false;
            if (cboNhom.Items.Count > 0) cboNhom.SelectedIndex = 0;
            if (cboNSX.Items.Count > 0) cboNSX.SelectedIndex = 0;
            if (cboDVT.Items.Count > 0) cboDVT.SelectedIndex = 0;
            txtMaVach.Focus();
        }

        private bool KiemTraNhapLieu(out decimal giaBan, out int mucTon)
        {
            giaBan = 0;
            mucTon = 0;

            if (string.IsNullOrWhiteSpace(txtMaVach.Text) || string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã vạch và Tên sản phẩm!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out giaBan) || giaBan < 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                return false;
            }

            if (!int.TryParse(txtMucTon.Text.Trim(), out mucTon) || mucTon < 0)
            {
                MessageBox.Show("Mức tồn tối thiểu không hợp lệ!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucTon.Focus();
                return false;
            }

            return true;
        }
        public FrmSanPham()
        {
            InitializeComponent();
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            NapComboBox();
            LoadDanhSach();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            if (cboLocNhom.Items.Count > 0) cboLocNhom.SelectedIndex = 0;
            if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
            XoaTrangForm();
            LoadDanhSach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhapLieu(out decimal giaBan, out int mucTon)) return;

            var sp = new SanPhamDTO
            {
                MaVach = txtMaVach.Text.Trim(),
                TenSanPham = txtTenSP.Text.Trim(),
                HoatChat = txtHoatChat.Text.Trim(),
                HamLuong = txtHamLuong.Text.Trim(),
                MaNhom = Convert.ToInt32(cboNhom.SelectedValue),
                MaNSX = Convert.ToInt32(cboNSX.SelectedValue),
                MaDVT = Convert.ToInt32(cboDVT.SelectedValue),
                GiaBan = giaBan,
                MucTonToiThieu = mucTon,
                LaThuocKeDon = chkKeDon.Checked
            };

            bool ok;
            try { ok = _bll.Insert(sp); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ok)
            {
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaTrangForm();
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại (có thể trùng mã vạch).", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút "Lưu": chưa chọn sản phẩm (đang Thêm mới) thì thêm, đã chọn thì cập nhật.
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaSP == 0)
            {
                btnThem_Click(sender, e);
                return;
            }

            if (!KiemTraNhapLieu(out decimal giaBan, out int mucTon)) return;

            var sp = new SanPhamDTO
            {
                MaSanPham = _selectedMaSP,
                MaVach = txtMaVach.Text.Trim(),
                TenSanPham = txtTenSP.Text.Trim(),
                HoatChat = txtHoatChat.Text.Trim(),
                HamLuong = txtHamLuong.Text.Trim(),
                MaNhom = Convert.ToInt32(cboNhom.SelectedValue),
                MaNSX = Convert.ToInt32(cboNSX.SelectedValue),
                MaDVT = Convert.ToInt32(cboDVT.SelectedValue),
                GiaBan = giaBan,
                MucTonToiThieu = mucTon,
                LaThuocKeDon = chkKeDon.Checked,
                TrangThai = _selectedTrangThai
            };

            bool ok;
            try { ok = _bll.Update(sp); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ok)
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaTrangForm();
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNgungKinhDoanh_Click(object sender, EventArgs e)
        {
            if (_selectedMaSP == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần đổi trạng thái!", "Chưa chọn dòng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn đổi trạng thái kinh doanh của sản phẩm này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_bll.ToggleTrangThai(_selectedMaSP, _selectedTrangThai))
                {
                    MessageBox.Show("Đổi trạng thái thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrangForm();
                    LoadDanhSach();
                }
            }
        }

        // "Thêm mới": xóa trắng form để nhập sản phẩm mới, bấm Lưu để thêm.
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            XoaTrangForm();
            CapNhatNutTrangThai();
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            LoadDanhSach();
        }

        private void CapNhatNutTrangThai()
        {
            btnNgungKinhDoanh.Text = _selectedTrangThai == "Ngừng kinh doanh" ? "Mở bán lại" : "Ngừng kinh doanh";
        }

        protected override void ApplyTheme()
        {
            UiHelpers.DatGoiY(txtTim, "Mã vạch hoặc tên");
            txtMaVach.Font = ThemeManager.MonoFont;
        }

        private void dgvSanPham_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn cot in dgvSanPham.Columns)
                cot.Visible = false;
            DatCot("MaVach", "Mã vạch", 22);
            DatCot("TenSanPham", "Tên sản phẩm", 36);
            DatCot("TenNhom", "Nhóm", 18);
            DatCot("GiaBan", "Giá bán", 16);
            DatCot("TrangThai", "TT", 14);
            if (dgvSanPham.Columns.Contains("MaVach"))
                dgvSanPham.Columns["MaVach"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (dgvSanPham.Columns.Contains("TenNhom"))
                dgvSanPham.Columns["TenNhom"].DefaultCellStyle.Font = ThemeManager.NoteFont;
        }

        private void DatCot(string ten, string tieuDe, float doRong)
        {
            if (!dgvSanPham.Columns.Contains(ten)) return;
            var cot = dgvSanPham.Columns[ten];
            cot.Visible = true;
            cot.HeaderText = tieuDe;
            cot.FillWeight = doRong;
        }

        // Cột TT hiện chữ ngắn: Ngừng KD / Kê đơn / Đang KD (giá trị thật trong ô không đổi).
        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSanPham.Columns[e.ColumnIndex].Name != "TrangThai") return;
            e.Value = LayNhanTT(e.RowIndex);
            e.FormattingApplied = true;
        }

        private void dgvSanPham_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvSanPham.Columns[e.ColumnIndex].Name != "TrangThai") return;
            string nhan = LayNhanTT(e.RowIndex);
            MucTrangThai muc = nhan == "Ngừng KD" ? MucTrangThai.Loi : nhan == "Kê đơn" ? MucTrangThai.ChuY : MucTrangThai.Tot;
            ThemeManager.VeBadgeTrongO(e, muc);
        }

        private string LayNhanTT(int dong)
        {
            var row = dgvSanPham.Rows[dong];
            if (Convert.ToString(row.Cells["TrangThai"].Value) == "Ngừng kinh doanh") return "Ngừng KD";
            object keDon = row.Cells["LaThuocKeDon"].Value;
            if (keDon != null && keDon != DBNull.Value && Convert.ToBoolean(keDon)) return "Kê đơn";
            return "Đang KD";
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvSanPham, e.RowIndex)) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            _selectedMaSP = Convert.ToInt32(row.Cells["MaSanPham"].Value);
            _selectedTrangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
            txtMaVach.Text = row.Cells["MaVach"].Value?.ToString();
            txtTenSP.Text = row.Cells["TenSanPham"].Value?.ToString();
            txtHoatChat.Text = row.Cells["HoatChat"].Value?.ToString();
            txtHamLuong.Text = row.Cells["HamLuong"].Value?.ToString();
            txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString();
            txtMucTon.Text = row.Cells["MucTonToiThieu"].Value?.ToString();
            chkKeDon.Checked = row.Cells["LaThuocKeDon"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["LaThuocKeDon"].Value);

            if (row.Cells["MaNhom"].Value != DBNull.Value)
                cboNhom.SelectedValue = Convert.ToInt32(row.Cells["MaNhom"].Value);
            if (row.Cells["MaNSX"].Value != DBNull.Value)
                cboNSX.SelectedValue = Convert.ToInt32(row.Cells["MaNSX"].Value);
            if (row.Cells["MaDVT"].Value != DBNull.Value)
                cboDVT.SelectedValue = Convert.ToInt32(row.Cells["MaDVT"].Value);
            CapNhatNutTrangThai();
        }
    }
}