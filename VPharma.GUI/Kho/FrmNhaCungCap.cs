using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VPharma.BLL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.GUI.Kho
{
    public partial class FrmNhaCungCap : ModuleFormBase
    {
        private int? _selectedMaNCC = null;
        private readonly NhaCungCapBLL _bll = new NhaCungCapBLL();
        public FrmNhaCungCap()

        {
            InitializeComponent();
        }
        private void LoadDanhSach(string tuKhoa = "")
        {
            dgvNCC.DataSource = _bll.GetAll(tuKhoa);
        }

        private NhaCungCapDTO LayDuLieuTuForm()
        {
            return new NhaCungCapDTO
            {
                MaNCC = _selectedMaNCC ?? 0,
                TenNCC = txtTenNCC.Text,
                MaSoThue = txtMaSoThue.Text,
                SoDienThoai = txtSđt.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                TrangThai = cboTrangThai.Text
            };
        }
        private void FrmNhaCungCap_Load(object sender, EventArgs e)
        {
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0; // Mặc định chọn "Đang hợp tác"
            LoadDanhSach();
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvNCC, e.RowIndex)) return; // Bỏ qua tiêu đề cột, lưới rỗng hoặc vừa nạp lại

            DataGridViewRow row = dgvNCC.Rows[e.RowIndex];

            if (row.Cells["MaNCC"]?.Value != null &&
                int.TryParse(row.Cells["MaNCC"].Value.ToString(), out int ma))
            {
                _selectedMaNCC = ma;
                txtTenNCC.Text = row.Cells["TenNCC"]?.Value?.ToString() ?? "";
                txtMaSoThue.Text = row.Cells["MaSoThue"]?.Value?.ToString() ?? "";
                txtSđt.Text = row.Cells["SoDienThoai"]?.Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"]?.Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"]?.Value?.ToString() ?? "";
                cboTrangThai.Text = row.Cells["TrangThai"]?.Value?.ToString() ?? "Đang hợp tác";
            }
            if (_selectedMaNCC.HasValue)
            {
                dgvLichSu.DataSource = _bll.GetLichSuNhap(_selectedMaNCC.Value);
                pnlLichSu.TieuDe = "Lịch sử nhập hàng – " + txtTenNCC.Text;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            _selectedMaNCC = null;
            txtTenNCC.Clear();
            txtMaSoThue.Clear();
            txtSđt.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            txtTenNCC.Focus();
            dgvLichSu.DataSource = null;
            pnlLichSu.TieuDe = "Lịch sử nhập hàng";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string loi = _bll.Them(ncc);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        // Nút "Lưu": chưa chọn nhà cung cấp nào (đang ở chế độ Thêm mới) thì thêm, ngược lại cập nhật.
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaNCC == null)
            {
                btnThem_Click(sender, e);
                return;
            }

            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string loi = _bll.Sua(ncc);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaNCC == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa/ngừng hợp tác nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi = _bll.XoaHoacNgungHopTac(_selectedMaNCC.Value, out bool daNgungHopTac);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string thongBao = daNgungHopTac
                ? "Nhà cung cấp đã có phiếu nhập nên đã chuyển sang trạng thái 'Ngừng hợp tác'."
                : "Đã xóa nhà cung cấp thành công!";

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnTimKiem_Click(sender, e);
        }

        protected override void ApplyTheme()
        {
            UiHelpers.DatGoiY(txtTimKiem, "Tìm nhà cung cấp");
            txtMaSoThue.Font = ThemeManager.MonoFont;
            txtSđt.Font = ThemeManager.MonoFont;
        }

        // Danh sách: chỉ hiện Tên / SĐT / Trạng thái như wireframe; các cột khác ẩn nhưng vẫn đọc được khi chọn dòng.
        private void dgvNCC_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn cot in dgvNCC.Columns)
                cot.Visible = cot.Name == "TenNCC" || cot.Name == "SoDienThoai" || cot.Name == "TrangThai";
            DatCot(dgvNCC, "TenNCC", "Tên nhà cung cấp", 55);
            DatCot(dgvNCC, "SoDienThoai", "SĐT", 22);
            DatCot(dgvNCC, "TrangThai", "Trạng thái", 23);
            if (dgvNCC.Columns.Contains("SoDienThoai"))
                dgvNCC.Columns["SoDienThoai"].DefaultCellStyle.Font = ThemeManager.MonoFont;
        }

        private void dgvLichSu_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvLichSu.Columns.Contains("MaPhieuNhap")) dgvLichSu.Columns["MaPhieuNhap"].Visible = false;
            if (dgvLichSu.Columns.Contains("GhiChu")) dgvLichSu.Columns["GhiChu"].Visible = false;
            DatCot(dgvLichSu, "SoPhieu", "Số phiếu", 20);
            DatCot(dgvLichSu, "NgayNhap", "Ngày nhập", 18);
            DatCot(dgvLichSu, "SoHoaDonNCC", "Số HĐ NCC", 18);
            DatCot(dgvLichSu, "NguoiNhap", "Người nhập", 22);
            DatCot(dgvLichSu, "TongTien", "Tổng tiền", 22);
            if (dgvLichSu.Columns.Contains("SoPhieu"))
                dgvLichSu.Columns["SoPhieu"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (dgvLichSu.Columns.Contains("NgayNhap"))
                dgvLichSu.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvLichSu.Columns.Contains("TongTien"))
                dgvLichSu.Columns["TongTien"].DefaultCellStyle.Font = ThemeManager.BodyBoldFont;
        }

        private static void DatCot(DataGridView dgv, string ten, string tieuDe, float doRong)
        {
            if (!dgv.Columns.Contains(ten)) return;
            dgv.Columns[ten].HeaderText = tieuDe;
            dgv.Columns[ten].FillWeight = doRong;
        }
    }
}
