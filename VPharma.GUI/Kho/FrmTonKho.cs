using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.Kho
{
    public partial class FrmTonKho : ModuleFormBase
    {
        private TonKhoBLL bll = new TonKhoBLL();
        private CultureInfo viVN = new CultureInfo("vi-VN");   // để số hiển thị dạng 195.000
        private bool daKhoiTao = false;                        // tránh tải dữ liệu khi form chưa sẵn sàng
        private int ngayCanhBao = 90;                          // NGAY_CANH_BAO_HSD, đọc một lần khi mở form

        // Bộ lọc truyền từ Dashboard ("SAP_HET_HANG" | "SAP_HET_HAN" | "HET_HAN"); null = mở bình thường.
        // Chỉ áp cho lần tải đầu, bấm Tìm / Enter thì bỏ để tìm kiếm như bình thường.
        private string loaiCanhBaoLoc;
        private readonly string tuKhoaBanDau;

        public FrmTonKho()
        {
            InitializeComponent();
        }

        // Mở từ cảnh báo trên Dashboard: chọn sẵn tab, chỉ hiện dòng có cảnh báo, điền sẵn từ khóa (tên sản phẩm).
        public FrmTonKho(string loaiCanhBao, string tuKhoa = null) : this()
        {
            loaiCanhBaoLoc = loaiCanhBao;
            tuKhoaBanDau = tuKhoa;
        }

        // ===== Mở form =====
        private void FrmTonKho_Load(object sender, EventArgs e)
        {
            CauHinhLuoi(dgvTheoSanPham);
            CauHinhLuoi(dgvTheoLo);
            CauHinhLuoi(dgvCanhBao);
            CauHinhLuoi(dgvLichSu);

            TaoCotTheoSanPham();
            TaoCotTheoLo();
            TaoCotCanhBao();
            TaoCotLichSu();

            // Bộ lọc từ Dashboard: đặt trước daKhoiTao để việc đổi tab ở đây chưa tải dữ liệu.
            if (!string.IsNullOrEmpty(tuKhoaBanDau))
                txtTimKiem.Text = tuKhoaBanDau;
            if (loaiCanhBaoLoc == "SAP_HET_HANG")
                tabMain.SelectedTab = tpTheoSanPham;
            else if (loaiCanhBaoLoc == "SAP_HET_HAN" || loaiCanhBaoLoc == "HET_HAN")
                tabMain.SelectedTab = tpTheoLo;

            daKhoiTao = true;          // đặt TRƯỚC khi truy vấn để nút Tìm vẫn chạy lại được nếu lần đầu bị lỗi
            if (NapNgayCanhBao() && NapComboNhom())
                TaiDuLieu();
        }

        // ===== Nút Tìm / nhấn Enter / đổi tab =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            loaiCanhBaoLoc = null;
            TaiDuLieu();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                loaiCanhBaoLoc = null;
                TaiDuLieu();
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDuLieu();   // mỗi lần đổi tab thì tải lại dữ liệu của tab đó
        }

        // ===== Nạp dữ liệu =====
        // Số ngày cảnh báo dùng cho chú thích và tô màu cột "Còn (ngày)"; đọc một lần thay vì mỗi ô một truy vấn.
        private bool NapNgayCanhBao()
        {
            try
            {
                ngayCanhBao = bll.LayNgayCanhBao();
                return true;
            }
            catch (Exception ex)
            {
                HienLoi("Không đọc được số ngày cảnh báo hạn dùng", ex);
                return false;
            }
        }

        private bool NapComboNhom()
        {
            try
            {
                var ds = bll.LayDanhSachNhom();
                ds.Insert(0, new NhomDTO { MaNhom = 0, TenNhom = "Tất cả" });

                cboNhom.DisplayMember = "TenNhom";
                cboNhom.ValueMember = "MaNhom";
                cboNhom.DataSource = ds;
                return true;
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được danh sách nhóm", ex);
                return false;
            }
        }

        private void TaiDuLieu()
        {
            if (!daKhoiTao) return;

            string tuKhoa = txtTimKiem.Text.Trim();

            int? maNhom = null;
            if (cboNhom.SelectedValue != null && (int)cboNhom.SelectedValue != 0)
                maNhom = (int)cboNhom.SelectedValue;

            try
            {
                if (tabMain.SelectedTab == tpTheoSanPham)
                {
                    var ds = bll.LayTheoSanPham(tuKhoa, maNhom);
                    if (loaiCanhBaoLoc == "SAP_HET_HANG")
                        ds = ds.Where(x => x.MauCanhBao != TonKhoBLL.MAU_XANH).ToList();
                    dgvTheoSanPham.DataSource = ds;
                }
                else if (tabMain.SelectedTab == tpTheoLo)
                {
                    var ds = bll.LayTheoLo(tuKhoa, maNhom);
                    if (loaiCanhBaoLoc == "SAP_HET_HAN" || loaiCanhBaoLoc == "HET_HAN")
                        ds = ds.Where(x => x.MauCanhBao != TonKhoBLL.MAU_XANH).ToList();
                    dgvTheoLo.DataSource = ds;
                    CapNhatChuThich(ds);
                }
                else if (tabMain.SelectedTab == tpCanhBao)
                {
                    dgvCanhBao.DataSource = bll.LayCanhBao(tuKhoa, maNhom);
                }
                else
                {
                    dgvLichSu.DataSource = bll.LayLichSu(tuKhoa, maNhom);
                }
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được dữ liệu tồn kho", ex);
            }
        }

        // Hiện đầy đủ nội dung lỗi (kể cả lỗi bên trong) để biết nguyên nhân thật
        private void HienLoi(string tieuDe, Exception ex)
        {
            string chiTiet = "";
            for (Exception loi = ex; loi != null; loi = loi.InnerException)
                chiTiet += "- " + loi.Message + "\n";

            MessageBox.Show(tieuDe + ":\n\n" + chiTiet, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Ba nhãn đếm dưới lưới tab "Theo lô": đỏ / cam / vàng
        private void CapNhatChuThich(List<TonKhoLoDTO> ds)
        {
            int soHetHan = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_DO);
            int soHanGap = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_CAM);
            int soSapHetHan = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_VANG);

            lblHetHan.Text = soHetHan + " lô hết hạn";
            lblHanGap.Text = soHanGap + " lô còn ≤ " + TonKhoBLL.NGAY_HAN_GAP + " ngày";
            lblSapHetHan.Text = soSapHetHan + " lô còn " + (TonKhoBLL.NGAY_HAN_GAP + 1)
                                + "–" + ngayCanhBao + " ngày";
        }

        // ===== Cột của các lưới =====
        private void TaoCotTheoSanPham()
        {
            ThemCot(dgvTheoSanPham, "TenSanPham", "Sản phẩm", 30);
            ThemCot(dgvTheoSanPham, "TenNhom", "Nhóm", 18);
            ThemCot(dgvTheoSanPham, "TonBanDuoc", "Tồn bán được", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "TonHetHan", "Tồn hết hạn", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "MucTonToiThieu", "Tồn tối thiểu", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "TrangThai", "Trạng thái", 14);
        }

        private void TaoCotTheoLo()
        {
            ThemCot(dgvTheoLo, "TenSanPham", "Sản phẩm", 26);
            ThemCot(dgvTheoLo, "SoLo", "Số lô", 11);
            dgvTheoLo.Columns["SoLo"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            ThemCot(dgvTheoLo, "NgayNhap", "Ngày nhập", 11, "dd/MM/yyyy");
            ThemCot(dgvTheoLo, "HanSuDung", "Hạn dùng", 11, "dd/MM/yyyy");
            ThemCot(dgvTheoLo, "SoNgayCon", "Còn (ngày)", 12, "N0", true);
            ThemCot(dgvTheoLo, "SoLuongTon", "Tồn", 7, "N0", true);
            ThemCot(dgvTheoLo, "GiaNhap", "Giá nhập", 10, "N0", true);
            ThemCot(dgvTheoLo, "TrangThai", "Trạng thái", 14);
        }

        private void TaoCotCanhBao()
        {
            ThemCot(dgvCanhBao, "TenSanPham", "Sản phẩm", 34);
            ThemCot(dgvCanhBao, "SoLo", "Lô", 12);
            ThemCot(dgvCanhBao, "HanSuDung", "Hạn dùng", 12, "dd/MM/yyyy");
            ThemCot(dgvCanhBao, "Ton", "Tồn", 8, "N0", true);
            ThemCot(dgvCanhBao, "CanhBao", "Cảnh báo", 24);
        }

        private void TaoCotLichSu()
        {
            ThemCot(dgvLichSu, "Ngay", "Ngày", 14, "dd/MM/yyyy HH:mm");
            ThemCot(dgvLichSu, "Loai", "Loại", 13);
            ThemCot(dgvLichSu, "SoChungTu", "Số chứng từ", 12);
            ThemCot(dgvLichSu, "TenSanPham", "Sản phẩm", 28);
            ThemCot(dgvLichSu, "SoLo", "Số lô", 11);
            ThemCot(dgvLichSu, "SoLuong", "Số lượng", 9, "+#,##0;-#,##0", true);   // +40 / -34
        }

        // Thêm 1 cột vào lưới: tên thuộc tính DTO, tiêu đề, độ rộng, định dạng, canh phải
        private void ThemCot(DataGridView dgv, string thuocTinh, string tieuDe, int doRong,
                             string dinhDang = null, bool canhPhai = false)
        {
            var cot = new DataGridViewTextBoxColumn();
            cot.Name = thuocTinh;
            cot.DataPropertyName = thuocTinh;
            cot.HeaderText = tieuDe;
            cot.FillWeight = doRong;
            cot.DefaultCellStyle.NullValue = "—";      // ô rỗng (ví dụ cảnh báo hết hàng không có lô) hiện dấu —

            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = viVN;
            }
            if (canhPhai)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dgv.Columns.Add(cot);
        }

        // ===== Hành vi riêng của lưới =====
        // Màu, phông, chiều cao dòng do ThemeManager.StyleGrid lo (ModuleFormBase gọi khi form mở).
        private void CauHinhLuoi(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;       // tự khai báo cột, không để tự sinh
            dgv.ReadOnly = true;
            dgv.AllowUserToDeleteRows = false;
            dgv.CellFormatting += dgv_CellFormatting;
            dgv.CellPainting += dgv_CellPainting;
        }

        // Ô "Trạng thái" / "Cảnh báo" vẽ thành badge viên thuốc theo MauCanhBao do BLL tính.
        private void dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string tenCot = dgv.Columns[e.ColumnIndex].Name;
            if (tenCot != "TrangThai" && tenCot != "CanhBao") return;

            var dong = dgv.Rows[e.RowIndex].DataBoundItem as ICoMauCanhBao;
            if (dong == null) return;
            ThemeManager.VeBadgeTrongO(e, LayMucCanhBao(dong.MauCanhBao));
        }

        // Cột "Còn (ngày)": âm (đã hết hạn) chữ Danger; còn trong ngưỡng cảnh báo chữ OnWarning.
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].Name != "SoNgayCon" || e.Value == null) return;

            int soNgay;
            if (!int.TryParse(Convert.ToString(e.Value), out soNgay)) return;
            Color? mau = soNgay < 0 ? ThemeManager.Danger
                : soNgay <= ngayCanhBao ? ThemeManager.OnWarning : (Color?)null;
            if (mau == null) return;
            e.CellStyle.ForeColor = mau.Value;
            e.CellStyle.SelectionForeColor = mau.Value;
        }

        // Mức cảnh báo của TonKhoBLL -> mức trạng thái badge.
        // Đỏ (đã hết hạn) = Loi; cam (còn <= 30 ngày) và vàng (sắp hết hạn) = ChuY; còn hạn = Tot.
        private static MucTrangThai LayMucCanhBao(int mau)
        {
            switch (mau)
            {
                case TonKhoBLL.MAU_DO: return MucTrangThai.Loi;
                case TonKhoBLL.MAU_CAM:
                case TonKhoBLL.MAU_VANG: return MucTrangThai.ChuY;
                default: return MucTrangThai.Tot;
            }
        }

        protected override void ApplyTheme()
        {
            // Ba badge đếm dưới tab "Theo lô" (VChip: hết hạn = Lỗi, còn gấp / sắp hết hạn = Chú ý) đặt màu trong Designer.
            lblGhiChu.ForeColor = ThemeManager.TextMuted;
            lblGhiChu.Font = ThemeManager.NoteFont;
            UiHelpers.DatGoiY(txtTimKiem, "Tìm sản phẩm");
        }
    }
}