using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.DTO;

namespace VPharma.GUI.HeThong
{
    public partial class FrmPhanQuyen : ModuleFormBase
    {
        private readonly PhanQuyenBLL nghiepVuPhanQuyen = new PhanQuyenBLL();
        private List<PhanQuyenDTO> danhSachQuyenHienTai = new List<PhanQuyenDTO>();
        private readonly Dictionary<int, bool> quyenBanDau = new Dictionary<int, bool>();

        public FrmPhanQuyen()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {
            lstVaiTro.BorderStyle = BorderStyle.None; // ApplyChildren thêm viền cho ListBox; ở đây mỗi vai trò đã là một ô có khung riêng.
            lstVaiTro.BackColor = ThemeManager.Surface;
            lstVaiTro.ForeColor = ThemeManager.TextMain;
            lstVaiTro.Font = ThemeManager.BodyFont;
            colNhomChucNang.DefaultCellStyle.Font = ThemeManager.NoteFont;
            colNhomChucNang.DefaultCellStyle.ForeColor = ThemeManager.TextMuted;
            colDuocPhep.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            CauHinhBangPhanQuyen();
        }

        protected override void OnRuntimeLoad()
        {
            NhanVienDTO nguoiDung = LayNguoiDungHienTai();
            if (nguoiDung == null)
            {
                UiHelpers.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
                KhoaThaoTacChinhSua(true);
                Close();
                return;
            }

            if (!nghiepVuPhanQuyen.KiemTraLaChuNhaThuoc(nguoiDung))
            {
                UiHelpers.ShowWarning("Chỉ Chủ nhà thuốc mới có quyền sử dụng chức năng này.");
                KhoaThaoTacChinhSua(true);
                Close();
                return;
            }

            TaiDanhSachVaiTro();
            GanSuKienDieuKhien();
        }

        private void CauHinhBangPhanQuyen()
        {
            dgvPhanQuyen.AutoGenerateColumns = false;
            dgvPhanQuyen.ReadOnly = false;
            dgvPhanQuyen.EditMode = DataGridViewEditMode.EditOnEnter;

            colNhomChucNang.ReadOnly = true;
            colTenChucNang.ReadOnly = true;
            colDuocPhep.ReadOnly = false;
        }

        private void GanSuKienDieuKhien()
        {
            WireClick(btnChonTatCa, (nguon, suKien) => DatTatCaQuyen(true));
            WireClick(btnBoChonTatCa, (nguon, suKien) => DatTatCaQuyen(false));
            WireClick(btnLuuPhanQuyen, (nguon, suKien) => LuuPhanQuyenDangChon());

            lstVaiTro.SelectedIndexChanged += (nguon, suKien) => { lstVaiTro.Invalidate(); SafeRun(TaiQuyenTheoVaiTroDangChon); };
            dgvPhanQuyen.CurrentCellDirtyStateChanged += dgvPhanQuyen_CurrentCellDirtyStateChanged;
        }

        private NhanVienDTO LayNguoiDungHienTai()
        {
            if (CurrentUser != null) return CurrentUser;
            return TaiKhoanBLL.NguoiDungHienTai;
        }

        private void TaiDanhSachVaiTro()
        {
            ServiceResult<List<VaiTroDTO>> ketQua = nghiepVuPhanQuyen.LayDanhSachVaiTro();
            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                return;
            }

            lstVaiTro.DisplayMember = "TenVaiTro";
            lstVaiTro.ValueMember = "MaVaiTro";
            lstVaiTro.DataSource = ketQua.Data;

            if (lstVaiTro.Items.Count > 0)
            {
                TaiQuyenTheoVaiTroDangChon();
            }
        }

        private void TaiQuyenTheoVaiTroDangChon()
        {
            VaiTroDTO vaiTro = lstVaiTro.SelectedItem as VaiTroDTO;
            if (vaiTro == null) return;

            ServiceResult<List<PhanQuyenDTO>> ketQua = nghiepVuPhanQuyen.LayQuyenTheoVaiTro(vaiTro.MaVaiTro);
            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                return;
            }

            danhSachQuyenHienTai = ketQua.Data ?? new List<PhanQuyenDTO>();
            LuuTrangThaiQuyenBanDau(danhSachQuyenHienTai);
            dgvPhanQuyen.DataSource = null;
            dgvPhanQuyen.DataSource = danhSachQuyenHienTai;

            bool chiXem = nghiepVuPhanQuyen.LaVaiTroChiXem(vaiTro);
            KhoaThaoTacChinhSua(chiXem);
        }

        private void KhoaThaoTacChinhSua(bool chiXem)
        {
            colDuocPhep.ReadOnly = chiXem;
            btnChonTatCa.Enabled = !chiXem;
            btnBoChonTatCa.Enabled = !chiXem;
            btnLuuPhanQuyen.Enabled = !chiXem;
        }

        private void DatTatCaQuyen(bool duocPhep)
        {
            if (danhSachQuyenHienTai == null || danhSachQuyenHienTai.Count == 0) return;

            dgvPhanQuyen.EndEdit();
            foreach (PhanQuyenDTO quyen in danhSachQuyenHienTai)
            {
                quyen.DuocPhep = duocPhep;
            }
            dgvPhanQuyen.Refresh();
        }

        private void LuuPhanQuyenDangChon()
        {
            VaiTroDTO vaiTro = lstVaiTro.SelectedItem as VaiTroDTO;
            if (vaiTro == null)
            {
                UiHelpers.WarnSelect("vai trò");
                return;
            }

            dgvPhanQuyen.EndEdit();

            if (!CoThayDoiPhanQuyen())
            {
                UiHelpers.ShowInfo("Chưa có thay đổi gì trong phân quyền.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc muốn lưu phân quyền cho vai trò \"" + vaiTro.TenVaiTro + "\"?",
                "V-Pharma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (xacNhan != DialogResult.Yes) return;

            ServiceResult ketQua = nghiepVuPhanQuyen.LuuPhanQuyen(
                LayNguoiDungHienTai(),
                vaiTro,
                danhSachQuyenHienTai);

            UiHelpers.ShowResult(ketQua);

            if (ketQua.Success)
            {
                TaiQuyenTheoVaiTroDangChon();
            }
        }

        private void LuuTrangThaiQuyenBanDau(List<PhanQuyenDTO> danhSach)
        {
            quyenBanDau.Clear();
            foreach (PhanQuyenDTO quyen in danhSach)
            {
                quyenBanDau[quyen.MaChucNang] = quyen.DuocPhep;
            }
        }

        private bool CoThayDoiPhanQuyen()
        {
            if (danhSachQuyenHienTai == null) return false;

            foreach (PhanQuyenDTO quyen in danhSachQuyenHienTai)
            {
                bool giaTriBanDau;
                if (!quyenBanDau.TryGetValue(quyen.MaChucNang, out giaTriBanDau) ||
                    quyen.DuocPhep != giaTriBanDau)
                {
                    return true;
                }
            }

            return false;
        }

        // Vai trò dạng ô chọn: ô đang chọn nền MenuActiveBackground viền Primary, ô khác nền HeaderBackground.
        private void lstVaiTro_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Graphics g = e.Graphics;
            using (var nenO = new SolidBrush(ThemeManager.Surface)) g.FillRectangle(nenO, e.Bounds);

            bool dangChon = (e.State & DrawItemState.Selected) != 0;
            var o = new Rectangle(e.Bounds.X, e.Bounds.Y + 4, e.Bounds.Width - 1, e.Bounds.Height - 8);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = ThemeManager.TaoDuongBoGoc(o, 8))
            {
                using (var nen = new SolidBrush(dangChon ? ThemeManager.MenuActiveBackground : ThemeManager.HeaderBackground))
                    g.FillPath(nen, path);
                if (dangChon)
                    using (var vien = new Pen(ThemeManager.Primary, 1.5f)) g.DrawPath(vien, path);
            }
            g.SmoothingMode = SmoothingMode.Default;

            string ten = lstVaiTro.GetItemText(lstVaiTro.Items[e.Index]);
            TextRenderer.DrawText(g, ten, dangChon ? ThemeManager.BodyBoldFont : ThemeManager.BodyFont,
                new Rectangle(o.X + 16, o.Y, o.Width - 24, o.Height),
                dangChon ? ThemeManager.MenuActiveText : ThemeManager.TextMain,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        // Cột "Được phép": được phép = vòng tròn Primary có dấu tích trắng; không = vòng tròn viền xám.
        private void dgvPhanQuyen_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colDuocPhep.Index) return;
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);

            bool duocPhep = e.Value is bool && (bool)e.Value;
            int d = 20;
            var tron = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - d) / 2, e.CellBounds.Y + (e.CellBounds.Height - d) / 2, d, d);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (duocPhep)
            {
                using (var nen = new SolidBrush(ThemeManager.Primary)) g.FillEllipse(nen, tron);
                using (var but = new Pen(Color.White, 2f))
                    g.DrawLines(but, new[]
                    {
                        new PointF(tron.X + 5.5f, tron.Y + 10.5f),
                        new PointF(tron.X + 8.5f, tron.Y + 13.5f),
                        new PointF(tron.X + 14.5f, tron.Y + 7f)
                    });
            }
            else
            {
                using (var vien = new Pen(ThemeManager.Outline, 1.5f)) g.DrawEllipse(vien, tron);
            }
            g.SmoothingMode = SmoothingMode.Default;
            e.Handled = true;
        }

        private void dgvPhanQuyen_CurrentCellDirtyStateChanged(object nguon, EventArgs suKien)
        {
            if (dgvPhanQuyen.IsCurrentCellDirty)
            {
                dgvPhanQuyen.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
