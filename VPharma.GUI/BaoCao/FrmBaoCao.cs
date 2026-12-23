using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using VPharma.BLL;

namespace VPharma.GUI.BaoCao
{
    public partial class FrmBaoCao : ModuleFormBase
    {
        private readonly BaoCaoBLL _bll = new BaoCaoBLL();

        private string _tenFile = "BaoCao";   // tên gợi ý khi xuất file

        public FrmBaoCao()
        {
            InitializeComponent();
            CaiDatDieuKhien();
        }

        private void CaiDatDieuKhien()
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;

            cboGomTheo.SelectedIndex = 1;
            lstLoaiBaoCao.SelectedIndex = 0;

            // chỉ xuất và in được sau khi đã xem báo cáo
            btnXuat.Enabled = false;
            btnIn.Enabled = false;
            CapNhatTrang();
        }

        protected override void ApplyTheme()
        {
            lstLoaiBaoCao.BorderStyle = BorderStyle.None; // mỗi loại báo cáo là một ô có khung riêng
            lstLoaiBaoCao.BackColor = ThemeManager.Surface;
            lstLoaiBaoCao.Font = ThemeManager.BodyFont;
            lblTrang.Font = ThemeManager.MonoFont;
            groupBox1.Height = groupBox1.Height - groupBox1.DisplayRectangle.Height + lstLoaiBaoCao.ItemHeight * lstLoaiBaoCao.Items.Count + 4;
            groupBox2.Height = groupBox2.Height - groupBox2.DisplayRectangle.Height + 236 + 4;
        }

        // Kẻ ngang ngăn thanh công cụ với nội dung báo cáo.
        private void pnlCongCu_Paint(object sender, PaintEventArgs e)
        {
            using (var but = new Pen(ThemeManager.Border))
                e.Graphics.DrawLine(but, 0, pnlCongCu.Height - 1, pnlCongCu.Width, pnlCongCu.Height - 1);
        }

        // Thanh công cụ của ReportViewer được ẩn; ◀ ▶ và số trang làm thay.
        private void btnTrangTruoc_Click(object sender, EventArgs e)
        {
            if (rpvBaoCao.CurrentPage > 1) rpvBaoCao.CurrentPage--;
        }

        private void btnTrangSau_Click(object sender, EventArgs e)
        {
            if (rpvBaoCao.CurrentPage < LayTongTrang()) rpvBaoCao.CurrentPage++;
        }

        private void rpvBaoCao_RenderingComplete(object sender, RenderingCompleteEventArgs e)
        {
            CapNhatTrang();
        }

        private void rpvBaoCao_PageNavigation(object sender, PageNavigationEventArgs e)
        {
            BeginInvoke((Action)CapNhatTrang);
        }

        private int LayTongTrang()
        {
            try { return btnIn.Enabled ? rpvBaoCao.GetTotalPages() : 0; }
            catch (Exception) { return 0; }
        }

        private void CapNhatTrang()
        {
            int tong = LayTongTrang();
            int hienTai = tong == 0 ? 0 : rpvBaoCao.CurrentPage;
            lblTrang.Text = hienTai + " / " + tong;
            btnTrangTruoc.Enabled = hienTai > 1;
            btnTrangSau.Enabled = hienTai < tong;
        }

        private void lstLoaiBaoCao_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool chon = (e.State & DrawItemState.Selected) != 0;

            // Ô chọn giống FrmPhanQuyen: ô chọn nền MenuActiveBackground viền Primary, ô khác nền HeaderBackground.
            Graphics g = e.Graphics;
            using (SolidBrush nenO = new SolidBrush(ThemeManager.Surface))
                g.FillRectangle(nenO, e.Bounds);

            Rectangle o = new Rectangle(e.Bounds.X, e.Bounds.Y + 3, e.Bounds.Width - 1, e.Bounds.Height - 6);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (System.Drawing.Drawing2D.GraphicsPath path = ThemeManager.TaoDuongBoGoc(o, 8))
            {
                using (SolidBrush nen = new SolidBrush(chon ? ThemeManager.MenuActiveBackground : ThemeManager.HeaderBackground))
                    g.FillPath(nen, path);
                if (chon)
                    using (Pen vien = new Pen(ThemeManager.Primary, 1.5f)) g.DrawPath(vien, path);
            }
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;

            TextRenderer.DrawText(g, lstLoaiBaoCao.Items[e.Index].ToString(),
                chon ? ThemeManager.BodyBoldFont : ThemeManager.BodyFont,
                new Rectangle(o.X + 14, o.Y, o.Width - 20, o.Height),
                chon ? ThemeManager.MenuActiveText : ThemeManager.TextMain,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        
        private void lstLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            int loai = lstLoaiBaoCao.SelectedIndex;
            bool canNgay = loai != 3;   

            dtpTuNgay.Enabled = canNgay;
            dtpDenNgay.Enabled = canNgay;
            cboGomTheo.Enabled = loai == 0;
            lstLoaiBaoCao.Invalidate();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tu = dtpTuNgay.Value;
                DateTime den = dtpDenNgay.Value;
                string ky = string.Format("Từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}", tu, den);

                switch (lstLoaiBaoCao.SelectedIndex)
                {
                    case 0:
                        bool theoThang = cboGomTheo.Text == "Tháng";
                        HienBaoCao("rptDoanhThu", "dsDoanhThu", _bll.LayDoanhThu(tu, den, theoThang),
                            "BÁO CÁO DOANH THU THEO " + (theoThang ? "THÁNG" : "NGÀY"), ky);
                        break;
                    case 1:
                        HienBaoCao("rptNhanVien", "dsNhanVien", _bll.LayTheoNhanVien(tu, den),
                            "BÁO CÁO DOANH SỐ THEO NHÂN VIÊN", ky);
                        break;
                    case 2:
                        HienBaoCao("rptBanChay", "dsBanChay", _bll.LayBanChay(tu, den),
                            "20 SẢN PHẨM BÁN CHẠY NHẤT", ky);
                        break;
                    case 3:
                        HienBaoCao("rptTonKho", "dsTonKho", _bll.LayTonKho(),
                            "TỒN KHO VÀ HÀNG SẮP HẾT HẠN",
                            string.Format("Tính đến ngày {0:dd/MM/yyyy}", DateTime.Today));
                        break;
                    case 4:
                        HienBaoCao("rptNhapHang", "dsNhapHang", _bll.LayNhapHang(tu, den),
                            "BÁO CÁO NHẬP HÀNG THEO NHÀ CUNG CẤP", ky);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xem được báo cáo: " + LayLoiGoc(ex));
            }
        }

       
        private void HienBaoCao(string tenFile, string tenDataSet, IEnumerable duLieu, string tieuDe, string ky)
        {
            rpvBaoCao.Reset();   
            rpvBaoCao.LocalReport.ReportPath =
                Path.Combine(Application.StartupPath, "BaoCao", tenFile + ".rdlc");
            rpvBaoCao.LocalReport.DataSources.Add(new ReportDataSource(tenDataSet, duLieu));
            rpvBaoCao.LocalReport.SetParameters(new ReportParameter("TieuDe", tieuDe));
            rpvBaoCao.LocalReport.SetParameters(new ReportParameter("KyBaoCao", ky));
            rpvBaoCao.RefreshReport();

            _tenFile = tenFile.Substring(3);  
            btnXuat.Enabled = true;
            btnIn.Enabled = true;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            rpvBaoCao.PrintDialog();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog hop = new SaveFileDialog())
            {
                hop.Filter = "PDF (*.pdf)|*.pdf|Excel (*.xlsx)|*.xlsx";
                hop.FileName = _tenFile;
                if (hop.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string kieu = hop.FilterIndex == 1 ? "PDF" : "EXCELOPENXML";
                    File.WriteAllBytes(hop.FileName, rpvBaoCao.LocalReport.Render(kieu));
                    MessageBox.Show("Đã xuất file.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được file: " + LayLoiGoc(ex));
                }
            }
        }

       
        private static string LayLoiGoc(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex.Message;
        }
    }
}
