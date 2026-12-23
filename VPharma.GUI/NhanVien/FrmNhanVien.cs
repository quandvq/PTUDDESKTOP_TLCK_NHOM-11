using System;
using System.Data;
using System.Windows.Forms;
using VPharma.BLL.NhanVien;
using VPharma.DTO;


namespace VPharma.GUI.NhanVien
{
    public partial class FrmNhanVien : ModuleFormBase
    {
        private readonly NhanVienBLL _bll = new NhanVienBLL();
        private int _maNhanVienDangChon = 0;

        // Mã nhân viên đang đăng nhập (FrmChinh truyền vào qua SetRuntimeContext)
        private int MaNhanVienDangDangNhap
        {
            get { return CurrentUser != null ? CurrentUser.MaNhanVien : 0; }
        }

        public FrmNhanVien()
        {
            InitializeComponent();
        }

        // Nạp dữ liệu khi form mở lúc chạy (không chạy trong Designer)
        protected override void OnRuntimeLoad()
        {
            _cboLocTrangThai.SelectedIndex = 0;
            _cboGioiTinh.SelectedIndex = 0;
            _cboTrangThai.SelectedIndex = 0;
            _dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            _dtpDenNgay.Value = DateTime.Today;

            LoadDanhMuc();
            LoadDanhSachNhanVien();
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachNhanVien();
        }

        private void TxtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            LoadDanhSachNhanVien();
        }

        protected override void ApplyTheme()
        {
            UiHelpers.DatGoiY(_txtTuKhoa, "Tìm theo tên hoặc SĐT");
            _txtSDT.Font = ThemeManager.MonoFont;
            _txtTenDN.Font = ThemeManager.MonoFont;
        }

        // Đường kẻ mảnh phía trên mục "Tài khoản".
        private void LblTaiKhoan_Paint(object sender, PaintEventArgs e)
        {
            using (var but = new System.Drawing.Pen(ThemeManager.Border))
                e.Graphics.DrawLine(but, 0, 6, lblTaiKhoan.Width, 6);
        }

        // Danh sách: Mã / Họ tên / SĐT / Vai trò / Trạng thái như wireframe; cột khác ẩn nhưng vẫn đọc được khi chọn dòng.
        private void DgvNhanVien_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn cot in _dgvNhanVien.Columns) cot.Visible = false;
            DatCot(_dgvNhanVien, "MaNhanVien", "Mã", 8);
            DatCot(_dgvNhanVien, "HoTen", "Họ tên", 32);
            DatCot(_dgvNhanVien, "SoDienThoai", "SĐT", 20);
            DatCot(_dgvNhanVien, "TenVaiTro", "Vai trò", 22);
            DatCot(_dgvNhanVien, "TrangThai", "Trạng thái", 18);
            if (_dgvNhanVien.Columns.Contains("SoDienThoai"))
                _dgvNhanVien.Columns["SoDienThoai"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (_dgvNhanVien.Columns.Contains("TenVaiTro"))
                _dgvNhanVien.Columns["TenVaiTro"].DefaultCellStyle.Font = ThemeManager.NoteFont;
        }

        private void DgvDoanhSo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DatCot(_dgvDoanhSo, "MaNhanVien", "Mã", 8);
            DatCot(_dgvDoanhSo, "HoTen", "Họ tên", 32);
            DatCot(_dgvDoanhSo, "TenVaiTro", "Vai trò", 22);
            DatCot(_dgvDoanhSo, "SoHoaDon", "Số hóa đơn", 14);
            DatCot(_dgvDoanhSo, "TongDoanhSo", "Tổng doanh số", 24);
        }

        private static void DatCot(DataGridView dgv, string ten, string tieuDe, float doRong)
        {
            if (!dgv.Columns.Contains(ten)) return;
            var cot = dgv.Columns[ten];
            cot.Visible = true;
            cot.HeaderText = tieuDe;
            cot.FillWeight = doRong;
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void BtnXemDoanhSo_Click(object sender, EventArgs e)
        {
            LoadDoanhSo();
        }

        private void LoadDanhMuc()
        {
            DataTable dtVaiTro = _bll.GetDanhSachVaiTro();
            _cboVaiTro.DataSource = dtVaiTro.Copy();
            _cboVaiTro.DisplayMember = "TenVaiTro";
            _cboVaiTro.ValueMember = "MaVaiTro";

            DataTable dtLoc = dtVaiTro.Copy();
            DataRow allRow = dtLoc.NewRow();
            allRow["MaVaiTro"] = 0;
            allRow["TenVaiTro"] = "Tất cả vai trò";
            dtLoc.Rows.InsertAt(allRow, 0);
            _cboLocVaiTro.DataSource = dtLoc;
            _cboLocVaiTro.DisplayMember = "TenVaiTro";
            _cboLocVaiTro.ValueMember = "MaVaiTro";
        }

        private void LoadDanhSachNhanVien()
        {
            int? maVaiTro = _cboLocVaiTro.SelectedValue != null && Convert.ToInt32(_cboLocVaiTro.SelectedValue) > 0
                ? (int?)Convert.ToInt32(_cboLocVaiTro.SelectedValue) : null;
            string trangThai = _cboLocTrangThai.SelectedItem?.ToString();

            _dgvNhanVien.DataSource = _bll.GetDanhSachNhanVien(_txtTuKhoa.Text, maVaiTro, trangThai);
        }

        private void LoadDoanhSo()
        {
            _dgvDoanhSo.DataSource = _bll.GetDoanhSoNhanVien(_dtpTuNgay.Value, _dtpDenNgay.Value);
        }

        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(_dgvNhanVien, e.RowIndex)) return;
            var row = _dgvNhanVien.Rows[e.RowIndex];
            _maNhanVienDangChon = Convert.ToInt32(row.Cells["MaNhanVien"].Value);
            _txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            if (row.Cells["NgaySinh"].Value != DBNull.Value)
                _dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            _cboGioiTinh.SelectedItem = row.Cells["GioiTinh"].Value?.ToString();
            _txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            _txtEmail.Text = row.Cells["Email"].Value?.ToString();
            _txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            if (row.Cells["NgayVaoLam"].Value != DBNull.Value)
                _dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
            _txtTenDN.Text = row.Cells["TenDangNhap"].Value?.ToString();
            _txtTenDN.ReadOnly = true; // Không cho sửa tên đăng nhập
            _txtMatKhau.Clear();
            _txtMatKhau.Enabled = false;
            _cboVaiTro.SelectedValue = Convert.ToInt32(row.Cells["MaVaiTro"].Value);
            _cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value?.ToString();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            var nv = LayThongTinTuForm();
            string loi = _bll.ThemNhanVien(nv, _txtMatKhau.Text);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
            LoadDanhSachNhanVien();
        }

        // Nút "Lưu": chưa chọn nhân viên (đang Thêm mới) thì thêm, đã chọn thì cập nhật.
        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_maNhanVienDangChon <= 0)
            {
                BtnThem_Click(sender, e);
                return;
            }
            var nv = LayThongTinTuForm();
            nv.MaNhanVien = _maNhanVienDangChon;
            string loi = _bll.SuaNhanVien(nv, MaNhanVienDangDangNhap);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachNhanVien();
        }

        private void BtnKhoaMo_Click(object sender, EventArgs e)
        {
            if (_maNhanVienDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string trangThaiHienTai = _cboTrangThai.SelectedItem?.ToString();
            string trangThaiMoi = trangThaiHienTai == "Hoạt động" ? "Khóa" : "Hoạt động";

            string loi = _bll.KhoaMoKhoa(_maNhanVienDangChon, trangThaiMoi, MaNhanVienDangDangNhap);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Đã chuyển trạng thái sang: {trangThaiMoi}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachNhanVien();
        }

        private NhanVienDTO LayThongTinTuForm()
        {
            return new NhanVienDTO
            {
                HoTen = _txtHoTen.Text,
                NgaySinh = _dtpNgaySinh.Value.Date,
                GioiTinh = _cboGioiTinh.SelectedItem?.ToString(),
                SoDienThoai = _txtSDT.Text,
                Email = _txtEmail.Text,
                DiaChi = _txtDiaChi.Text,
                NgayVaoLam = _dtpNgayVaoLam.Value.Date,
                TenDangNhap = _txtTenDN.Text,
                MaVaiTro = _cboVaiTro.SelectedValue != null ? Convert.ToInt32(_cboVaiTro.SelectedValue) : 0,
                TrangThai = _cboTrangThai.SelectedItem?.ToString()
            };
        }

        private void LamMoiForm()
        {
            _maNhanVienDangChon = 0;
            _txtHoTen.Clear();
            _txtSDT.Clear();
            _txtEmail.Clear();
            _txtDiaChi.Clear();
            _txtTenDN.Clear();
            _txtTenDN.ReadOnly = false;
            _txtMatKhau.Clear();
            _txtMatKhau.Enabled = true;
            _cboTrangThai.SelectedIndex = 0;
        }
    }
}