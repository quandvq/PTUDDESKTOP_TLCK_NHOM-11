using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.SanPham
{
    public partial class FrmDanhMuc : ModuleFormBase
    {
        private NhomSanPhamBLL nhomBll = new NhomSanPhamBLL();
        private NhaSanXuatBLL nsxBll = new NhaSanXuatBLL();
        private DonViTinhBLL dvtBll = new DonViTinhBLL();

        private List<NhomSanPhamDTO> dsNhom;
        private int maNhomDangChon = 0; 
        private int maNSXDangChon = 0;
        private int maDVTDangChon = 0;

        public FrmDanhMuc()
        {
            InitializeComponent();

            WireClick(btnThemNhom, btnThemNhom_Click);
            WireClick(btnLuuNhom, btnLuuNhom_Click);
            WireClick(btnXoaNhom, btnXoaNhom_Click);
            tvNhom.AfterSelect += (sender, e) => SafeRun(HienThongTinNhom);

            WireClick(btnThemNSX, btnThemNSX_Click);
            WireClick(btnLuuNSX, btnLuuNSX_Click);
            WireClick(btnXoaNSX, btnXoaNSX_Click);
            WireSelectionChanged(dgvNSX, dgvNSX_SelectionChanged);

            WireClick(btnThemDVT, btnThemDVT_Click);
            WireClick(btnLuuDVT, btnLuuDVT_Click);
            WireClick(btnXoaDVT, btnXoaDVT_Click);
            WireSelectionChanged(dgvDVT, dgvDVT_SelectionChanged);
        }

        protected override void ApplyTheme()
        {
            tabNhom.BackColor = ThemeManager.PageBackground;
            tabNSX.BackColor = ThemeManager.PageBackground;
            tabDVT.BackColor = ThemeManager.PageBackground;
            tvNhom.BackColor = ThemeManager.Surface;
        }

        // Hộp ghi chú (VInfoBox Chú ý): chỉ hiện khi đang có sản phẩm, vì khi đó không xóa được.
        private static void HienSoSanPham(VInfoBox hop, int soSanPham, string doiTuong)
        {
            hop.NoiDung = "Đang có " + soSanPham + " sản phẩm " + doiTuong + ", không thể xóa.";
            hop.Visible = soSanPham > 0;
        }

        // Cây nhóm: nút cha nền HeaderBackground chữ đậm, nút đang chọn nền MenuActiveBackground.
        private void tvNhom_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == null || e.Bounds.Height <= 0) return;
            Graphics g = e.Graphics;
            var dong = new Rectangle(0, e.Bounds.Y + 2, tvNhom.ClientSize.Width - 1, e.Bounds.Height - 4);
            using (var nenO = new SolidBrush(ThemeManager.Surface)) g.FillRectangle(nenO, new Rectangle(0, e.Bounds.Y, tvNhom.ClientSize.Width, e.Bounds.Height));

            bool laCha = e.Node.Nodes.Count > 0;
            bool dangChon = (e.State & TreeNodeStates.Selected) != 0;
            Color nen = dangChon ? ThemeManager.MenuActiveBackground : laCha ? ThemeManager.HeaderBackground : ThemeManager.Surface;
            if (nen != ThemeManager.Surface)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = ThemeManager.TaoDuongBoGoc(dong, 8))
                using (var b = new SolidBrush(nen)) g.FillPath(b, path);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
            }

            int x = 12 + e.Node.Level * tvNhom.Indent;
            Color chu = dangChon ? ThemeManager.MenuActiveText : ThemeManager.TextMain;
            if (laCha)
            {
                string mui = e.Node.IsExpanded ? "▾" : "▸";
                TextRenderer.DrawText(g, mui, ThemeManager.BodyFont, new Rectangle(x, dong.Y, 16, dong.Height), chu,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }
            Font font = laCha || dangChon ? ThemeManager.BodyBoldFont : ThemeManager.BodyFont;
            TextRenderer.DrawText(g, e.Node.Text, font, new Rectangle(x + 18, dong.Y, dong.Right - x - 18, dong.Height), chu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        protected override void OnRuntimeLoad()
        {
            TaiNhom();
            TaiNSX();
            TaiDVT();
        }

        private bool XacNhanXoa(string ten)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có chắc muốn xóa " + ten + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return traLoi == DialogResult.Yes;
        }


        private void TaiNhom()
        {
            dsNhom = nhomBll.LayTatCa();

            tvNhom.Nodes.Clear();
            ThemNut(tvNhom.Nodes, null);
            tvNhom.ExpandAll();

            List<NhomSanPhamDTO> dsCha = new List<NhomSanPhamDTO>();
            dsCha.Add(new NhomSanPhamDTO { MaNhom = 0, TenNhom = "Không có" });
            dsCha.AddRange(dsNhom);

            cboNhomCha.DataSource = dsCha;
            cboNhomCha.DisplayMember = "TenNhom";
            cboNhomCha.ValueMember = "MaNhom";

            LamMoiNhom();
        }

        private void ThemNut(TreeNodeCollection cacNut, int? maCha)
        {
            foreach (NhomSanPhamDTO nhom in dsNhom)
            {
                if (nhom.MaNhomCha == maCha)
                {
                    TreeNode nut = cacNut.Add(nhom.TenNhom);
                    nut.Tag = nhom;
                    ThemNut(nut.Nodes, nhom.MaNhom);
                }
            }
        }

        private void LamMoiNhom()
        {
            maNhomDangChon = 0;
            tvNhom.SelectedNode = null;
            txtTenNhom.Clear();
            cboNhomCha.SelectedIndex = 0;
            lblSoSanPham.Visible = false;
            btnXoaNhom.Enabled = false;
        }

        private void HienThongTinNhom()
        {
            if (tvNhom.SelectedNode == null) return;

            NhomSanPhamDTO nhom = (NhomSanPhamDTO)tvNhom.SelectedNode.Tag;

            maNhomDangChon = nhom.MaNhom;
            txtTenNhom.Text = nhom.TenNhom;
            cboNhomCha.SelectedValue = nhom.MaNhomCha ?? 0;
            HienSoSanPham(lblSoSanPham, nhomBll.DemSanPham(nhom.MaNhom), "thuộc nhóm này");
            btnXoaNhom.Enabled = true;
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            LamMoiNhom();
            txtTenNhom.Focus();
        }

        private void btnLuuNhom_Click(object sender, EventArgs e)
        {
            int maCha = (int)cboNhomCha.SelectedValue;

            NhomSanPhamDTO nhom = new NhomSanPhamDTO();
            nhom.MaNhom = maNhomDangChon;
            nhom.TenNhom = txtTenNhom.Text;
            if (maCha != 0) nhom.MaNhomCha = maCha;

            string loi = nhomBll.Luu(nhom);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNhom();
            Info("Đã lưu nhóm sản phẩm.");
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("nhóm này")) return;

            string loi = nhomBll.Xoa(maNhomDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNhom();
            Info("Đã xóa nhóm sản phẩm.");
        }


        private void TaiNSX()
        {
            dgvNSX.DataSource = nsxBll.LayTatCa();
            LamMoiNSX();
        }

        private void LamMoiNSX()
        {
            maNSXDangChon = 0;
            dgvNSX.ClearSelection();
            txtTenNSX.Clear();
            txtQuocGia.Clear();
            lblSoSanPhamNSX.Visible = false;
            btnXoaNSX.Enabled = false;
        }

        private void dgvNSX_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNSX.SelectedRows.Count == 0 || !UiHelpers.CoDongHopLe(dgvNSX)) return;

            NhaSanXuatDTO nsx = dgvNSX.SelectedRows[0].DataBoundItem as NhaSanXuatDTO;
            if (nsx == null) return;

            maNSXDangChon = nsx.MaNSX;
            txtTenNSX.Text = nsx.TenNSX;
            txtQuocGia.Text = nsx.QuocGia;
            HienSoSanPham(lblSoSanPhamNSX, nsxBll.DemSanPham(nsx.MaNSX), "của nhà sản xuất này");
            btnXoaNSX.Enabled = true;
        }

        private void btnThemNSX_Click(object sender, EventArgs e)
        {
            LamMoiNSX();
            txtTenNSX.Focus();
        }

        private void btnLuuNSX_Click(object sender, EventArgs e)
        {
            NhaSanXuatDTO nsx = new NhaSanXuatDTO();
            nsx.MaNSX = maNSXDangChon;
            nsx.TenNSX = txtTenNSX.Text;
            nsx.QuocGia = txtQuocGia.Text;

            string loi = nsxBll.Luu(nsx);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNSX();
            Info("Đã lưu nhà sản xuất.");
        }

        private void btnXoaNSX_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("nhà sản xuất này")) return;

            string loi = nsxBll.Xoa(maNSXDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNSX();
            Info("Đã xóa nhà sản xuất.");
        }


        private void TaiDVT()
        {
            dgvDVT.DataSource = dvtBll.LayTatCa();
            LamMoiDVT();
        }

        private void LamMoiDVT()
        {
            maDVTDangChon = 0;
            dgvDVT.ClearSelection();
            txtTenDVT.Clear();
            lblSoSanPhamDVT.Visible = false;
            btnXoaDVT.Enabled = false;
        }

        private void dgvDVT_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDVT.SelectedRows.Count == 0 || !UiHelpers.CoDongHopLe(dgvDVT)) return;

            DonViTinhDTO dvt = dgvDVT.SelectedRows[0].DataBoundItem as DonViTinhDTO;
            if (dvt == null) return;

            maDVTDangChon = dvt.MaDVT;
            txtTenDVT.Text = dvt.TenDVT;
            HienSoSanPham(lblSoSanPhamDVT, dvtBll.DemSanPham(dvt.MaDVT), "dùng đơn vị này");
            btnXoaDVT.Enabled = true;
        }

        private void btnThemDVT_Click(object sender, EventArgs e)
        {
            LamMoiDVT();
            txtTenDVT.Focus();
        }

        private void btnLuuDVT_Click(object sender, EventArgs e)
        {
            DonViTinhDTO dvt = new DonViTinhDTO();
            dvt.MaDVT = maDVTDangChon;
            dvt.TenDVT = txtTenDVT.Text;

            string loi = dvtBll.Luu(dvt);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiDVT();
            Info("Đã lưu đơn vị tính.");
        }

        private void btnXoaDVT_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("đơn vị tính này")) return;

            string loi = dvtBll.Xoa(maDVTDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiDVT();
            Info("Đã xóa đơn vị tính.");
        }
    }
}