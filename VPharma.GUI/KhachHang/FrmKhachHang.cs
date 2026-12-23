using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.KhachHang
{
    public partial class FrmKhachHang : ModuleFormBase
    {
        private const int SoDongMoiTrang = 20;

        private KhachHangBLL bll = new KhachHangBLL();
        private CultureInfo viVN = new CultureInfo("vi-VN"); 

        private string tuKhoa = ""; 
        private int trangHienTai = 1;
        private int maDangChon = 0; 
        private bool dangTai = false; 

        public FrmKhachHang()
        {
            InitializeComponent();

            colTongTien.DefaultCellStyle.FormatProvider = viVN;

            WireClick(btnTim, btnTim_Click);
            WireClick(btnTrangTruoc, btnTrangTruoc_Click);
            WireClick(btnTrangSau, btnTrangSau_Click);
            WireClick(btnThem, btnThem_Click);
            WireClick(btnLuu, btnLuu_Click);
            WireClick(btnXoa, btnXoa_Click);
            WireSelectionChanged(dgvKhachHang, dgvKhachHang_SelectionChanged);

            txtTimKiem.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SafeRun(TimKiem);
                }
            };
        }

        protected override void ApplyTheme()
        {
            lblTrang.ForeColor = ThemeManager.TextMuted;
            lblTrang.Font = ThemeManager.NoteFont;
            colSDT.DefaultCellStyle.Font = ThemeManager.MonoFont;
            colSoHD.DefaultCellStyle.Font = ThemeManager.MonoFont;
            UiHelpers.DatGoiY(txtTimKiem, "Tìm theo tên hoặc SĐT");
        }

        // Đường kẻ phân cách màu Border giữa phần hồ sơ và lịch sử mua.
        private void pnlLichSu_Paint(object sender, PaintEventArgs e)
        {
            using (var but = new System.Drawing.Pen(ThemeManager.Border))
                e.Graphics.DrawLine(but, 0, 0, pnlLichSu.Width, 0);
        }

        protected override void OnRuntimeLoad()
        {
            TaiDanhSach(false);
        }


        private void TaiDanhSach(bool giuNoiDungForm)
        {
            int tongSo = bll.DemKhachHang(tuKhoa);
            int tongTrang = bll.TinhTongTrang(tongSo, SoDongMoiTrang);
            if (trangHienTai > tongTrang) trangHienTai = tongTrang;

            List<KhachHangDTO> ds = bll.LayTrang(tuKhoa, trangHienTai, SoDongMoiTrang);

            dangTai = true;
            try
            {
                dgvKhachHang.DataSource = ds;

                if (!giuNoiDungForm)
                {
                    if (ds.Count > 0) maDangChon = ds[0].MaKhachHang;
                    else maDangChon = 0;
                }
                ChonDongTheoMa(maDangChon);
            }
            finally
            {
                dangTai = false;
            }

            lblTrang.Text = "Trang " + trangHienTai + " / " + tongTrang + " · " + tongSo + " khách hàng";
            btnTrangTruoc.Enabled = trangHienTai > 1;
            btnTrangSau.Enabled = trangHienTai < tongTrang;

            if (!giuNoiDungForm)
            {
                if (ds.Count > 0) HienThongTin(ds[0]);
                else LamMoiForm();
            }
        }

        private void ChonDongTheoMa(int ma)
        {
            dgvKhachHang.ClearSelection();
            foreach (DataGridViewRow dong in dgvKhachHang.Rows)
            {
                KhachHangDTO k = (KhachHangDTO)dong.DataBoundItem;
                if (k.MaKhachHang == ma)
                {
                    dong.Selected = true;
                    dgvKhachHang.CurrentCell = dong.Cells[0];
                    break;
                }
            }
        }

        private void TimKiem()
        {
            tuKhoa = txtTimKiem.Text.Trim();
            trangHienTai = 1;
            TaiDanhSach(false);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void btnTrangTruoc_Click(object sender, EventArgs e)
        {
            trangHienTai--;
            TaiDanhSach(false);
        }

        private void btnTrangSau_Click(object sender, EventArgs e)
        {
            trangHienTai++;
            TaiDanhSach(false);
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai) return;
            if (dgvKhachHang.SelectedRows.Count == 0 || !UiHelpers.CoDongHopLe(dgvKhachHang)) return;

            KhachHangDTO k = dgvKhachHang.SelectedRows[0].DataBoundItem as KhachHangDTO;
            if (k == null) return;
            HienThongTin(k);
        }


        private void HienThongTin(KhachHangDTO k)
        {
            maDangChon = k.MaKhachHang;
            txtHoTen.Text = k.HoTen;
            txtSDT.Text = k.SoDienThoai;
            txtDiaChi.Text = k.DiaChi;
            lblDiem.Text = "Điểm tích lũy " + k.DiemTichLuy.ToString("N0", viVN);

            if (k.NgaySinh != null)
            {
                dtpNgaySinh.Value = k.NgaySinh.Value;
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }

            int viTri = 0;
            if (k.GioiTinh != null) viTri = cboGioiTinh.FindStringExact(k.GioiTinh);
            if (viTri < 0) viTri = 0;
            cboGioiTinh.SelectedIndex = viTri;

            HienLichSuMua(k.MaKhachHang);
            btnXoa.Enabled = true;
        }

        private void HienLichSuMua(int maKhachHang)
        {
            List<LichSuMuaDTO> lichSu = bll.LayLichSuMua(maKhachHang);
            dgvLichSu.DataSource = lichSu;
            lblLichSu.Text = "Lịch sử mua · tổng chi " + bll.TinhTongChi(lichSu).ToString("N0", viVN) + " đ";
        }

        private void LamMoiForm()
        {
            maDangChon = 0;
            txtHoTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Checked = false;
            cboGioiTinh.SelectedIndex = 0;
            lblDiem.Text = "Điểm tích lũy 0";
            dgvLichSu.DataSource = null;
            lblLichSu.Text = "Lịch sử mua";
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            dgvKhachHang.ClearSelection();
            txtHoTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            KhachHangDTO k = new KhachHangDTO();
            k.MaKhachHang = maDangChon;
            k.HoTen = txtHoTen.Text;
            k.SoDienThoai = txtSDT.Text;
            k.DiaChi = txtDiaChi.Text;
            if (dtpNgaySinh.Checked) k.NgaySinh = dtpNgaySinh.Value.Date;
            if (cboGioiTinh.SelectedIndex > 0) k.GioiTinh = cboGioiTinh.Text;

            string loi = bll.Luu(k);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            maDangChon = k.MaKhachHang;  
            btnXoa.Enabled = true;
            TaiDanhSach(true);
            Info("Đã lưu khách hàng.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;

            string loi = bll.Xoa(maDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiDanhSach(false);
            Info("Đã xóa khách hàng.");
        }
    }
}