using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.GUI.Kho
{
    public partial class FrmNhapKho : ModuleFormBase
    {
        private readonly NhapKhoBLL _bll = new NhapKhoBLL();
        private readonly List<ChiTietNhapDTO> _dsChiTiet = new List<ChiTietNhapDTO>();

        public FrmNhapKho()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {
            lblTongTien.Font = ThemeManager.AmountFont;
            lblTongTien.ForeColor = ThemeManager.Primary;
            lblGhiChuHSD.Text = "Lô phải còn hạn ít nhất " + NhapKhoBLL.SO_NGAY_HSD_TOI_THIEU + " ngày.";
            txtSoPhieu.Font = ThemeManager.MonoFont;
            UiHelpers.DatGoiY(txtSoLo, "Số lô");
            UiHelpers.DatGoiY(txtGiaNhap, "0");
            UiHelpers.DatGoiY(txtSoHoaDonNCC, "Số HĐ");
        }

        // Cột "Xóa" trong lưới: chọn dòng đó rồi xóa như nút Xóa dòng.
        private void dgvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvChiTiet, e.RowIndex) || dgvChiTiet.Columns[e.ColumnIndex].Name != "Xoa") return;
            dgvChiTiet.CurrentCell = dgvChiTiet.Rows[e.RowIndex].Cells[0];
            btnXoaDong_Click(sender, e);
        }

        // Phiếu mới: bỏ các dòng đang nhập và cấp số phiếu mới.
        private void btnPhieuMoi_Click(object sender, EventArgs e)
        {
            _dsChiTiet.Clear();
            CapNhatGridVaTongTien();
            txtSoPhieu.Text = TaoSoPhieu();
            txtSoHoaDonNCC.Clear();
            txtGhiChu.Clear();
            txtSoLo.Clear();
            txtGiaNhap.Clear();
        }

        private void FrmNhapKho_Load(object sender, EventArgs e)
        {
            try
            {
                txtSoPhieu.Text = TaoSoPhieu();
                dtpNgayNhap.Value = DateTime.Now;
                dtpNSX.Value = DateTime.Today;
                dtpHSD.Value = DateTime.Today.AddDays(NhapKhoBLL.SO_NGAY_HSD_TOI_THIEU + 1);

                LoadComboBox();
                // Mặc định chọn nhân viên đang đăng nhập làm người lập phiếu
                if (CurrentUser != null) cboNhanVien.SelectedValue = CurrentUser.MaNhanVien;
                CauHinhGrid();
                CapNhatGridVaTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo màn hình: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.");
                return;
            }

            if (!decimal.TryParse(txtGiaNhap.Text.Replace(",", "").Trim(), out decimal giaNhap))
            {
                MessageBox.Show("Giá nhập không hợp lệ.");
                return;
            }

            var dong = new ChiTietNhapDTO
            {
                MaSanPham = Convert.ToInt32(cboSanPham.SelectedValue),
                TenSanPham = cboSanPham.Text,
                SoLo = txtSoLo.Text.Trim(),
                NgaySanXuat = dtpNSX.Value.Date,
                HanSuDung = dtpHSD.Value.Date,
                SoLuong = (int)nudSoLuong.Value,
                GiaNhap = giaNhap
            };

            string loi = _bll.KiemTraDongNhap(dong);
            if (loi != null)
            {
                MessageBox.Show(loi, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dsChiTiet.Add(dong);
            CapNhatGridVaTongTien();

            // Xóa trắng ô nhập lô cho lần nhập tiếp
            txtSoLo.Clear();
            txtGiaNhap.Clear();
            nudSoLuong.Value = 1;
            txtSoLo.Focus();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;

            int idx = dgvChiTiet.CurrentRow.Index;
            if (idx >= 0 && idx < _dsChiTiet.Count)
            {
                _dsChiTiet.RemoveAt(idx);
                CapNhatGridVaTongTien();
            }
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (cboNCC.SelectedValue == null || cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp và Nhân viên.");
                return;
            }

            var phieu = new PhieuNhapDTO
            {
                SoPhieu = txtSoPhieu.Text.Trim(),
                NgayNhap = dtpNgayNhap.Value,
                MaNCC = Convert.ToInt32(cboNCC.SelectedValue),
                SoHoaDonNCC = txtSoHoaDonNCC.Text.Trim(),
                MaNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue),
                GhiChu = txtGhiChu.Text.Trim(),
                ChiTiet = _dsChiTiet
            };

            int maPN = _bll.LuuPhieuNhap(phieu, out string loi);
            if (maPN > 0)
            {
                MessageBox.Show($"Lưu phiếu nhập thành công! (Mã phiếu: {maPN})", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _dsChiTiet.Clear();
                CapNhatGridVaTongTien();
                txtSoPhieu.Text = TaoSoPhieu();
                txtSoHoaDonNCC.Clear();
                txtGhiChu.Clear();
            }
            else
            {
                MessageBox.Show(loi, "Lỗi lưu phiếu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Số phiếu tự sinh theo giây để hai phiếu lưu liền nhau không trùng (UQ_PhieuNhap_SoPhieu)
        private static string TaoSoPhieu()
        {
            return "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void LoadComboBox()
        {
            cboNCC.DataSource = _bll.LayDanhSachNCC();
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";

            cboSanPham.DataSource = _bll.LayDanhSachSanPham();
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "MaSanPham";

            cboNhanVien.DataSource = _bll.LayDanhSachNhanVien();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNhanVien";
        }

        private void CauHinhGrid()
        {
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.Columns.Clear();

            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenSanPham",
                HeaderText = "Sản phẩm",
                DataPropertyName = "TenSanPham",
                FillWeight = 180
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLo",
                HeaderText = "Số lô",
                DataPropertyName = "SoLo",
                DefaultCellStyle = new DataGridViewCellStyle { Font = ThemeManager.MonoFont },
                FillWeight = 90
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgaySanXuat",
                HeaderText = "Ngày SX",
                DataPropertyName = "NgaySanXuat",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                FillWeight = 90
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HanSuDung",
                HeaderText = "Hạn dùng",
                DataPropertyName = "HanSuDung",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                FillWeight = 90
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "SL",
                DataPropertyName = "SoLuong",
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight },
                FillWeight = 60
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GiaNhap",
                HeaderText = "Giá nhập",
                DataPropertyName = "GiaNhap",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" },
                FillWeight = 90
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien",
                HeaderText = "Thành tiền",
                DataPropertyName = "ThanhTien",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Font = ThemeManager.BodyBoldFont },
                FillWeight = 100
            });
            // Cột Xóa: chữ màu Danger, bấm để bỏ dòng khỏi phiếu.
            dgvChiTiet.Columns.Add(new DataGridViewLinkColumn
            {
                Name = "Xoa",
                HeaderText = "",
                Text = "Xóa",
                UseColumnTextForLinkValue = true,
                LinkBehavior = LinkBehavior.HoverUnderline,
                LinkColor = ThemeManager.Danger,
                ActiveLinkColor = ThemeManager.OnDanger,
                VisitedLinkColor = ThemeManager.Danger,
                TrackVisitedState = false,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter },
                FillWeight = 40
            });
        }

        private void CapNhatGridVaTongTien()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _dsChiTiet.ToList();

            decimal tongTien = _dsChiTiet.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"{tongTien:N0} đ";
        }
    }
}
        