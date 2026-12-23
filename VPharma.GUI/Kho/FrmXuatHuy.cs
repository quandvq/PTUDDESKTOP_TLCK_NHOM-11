using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL.Kho;
using VPharma.DTO.Kho;
using VPharma.GUI;

namespace VPharma.GUI.Kho
{
    public partial class FrmXuatHuy : ModuleFormBase
    {
        private readonly XuatHuyBLL bll = new XuatHuyBLL();
        private List<LoHangDTO> dsLo;                                   
        private readonly List<ChiTietHuyDTO> dsHuy = new List<ChiTietHuyDTO>(); 

        
        private readonly int maNhanVien = 1;

        public FrmXuatHuy()
        {
            InitializeComponent();
            CaiDatDieuKhien();
            CaiDatLuoi();

            btnThemDong.Click += btnThemDong_Click;
            btnLayLoHetHan.Click += btnLayLoHetHan_Click;
            btnPhieuMoi.Click += btnPhieuMoi_Click;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
        }

        
        private void CaiDatDieuKhien()
        {
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            txtSoPhieu.ReadOnly = true;
            nudSoLuong.Maximum = 100000;
            nudSoLuong.Minimum = 1;
            cboLoHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLyDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLyDo.Items.Clear();
            cboLyDo.Items.Add("Hết hạn sử dụng");
            cboLyDo.Items.Add("Hư hỏng");
            cboLyDo.Items.Add("Khác");
        }

        // Cột lưới khai báo trong Designer (DataPropertyName); ở đây chỉ chặn tự sinh cột và đặt định dạng.
        private void CaiDatLuoi()
        {
            dgvChiTiet.AutoGenerateColumns = false;
            colHanDung.DefaultCellStyle.Format = "dd/MM/yyyy";
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoLuong.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        protected override void ApplyTheme()
        {
            txtSoPhieu.Font = ThemeManager.MonoFont;
            colLo.DefaultCellStyle.Font = ThemeManager.MonoFont;
            olGiaTri.DefaultCellStyle.Font = ThemeManager.BodyBoldFont;

            // Tổng giá trị hủy: số lớn màu Danger theo wireframe 2
            lblTongGiaTri.Font = ThemeManager.AmountFont;
            lblTongGiaTri.ForeColor = ThemeManager.Danger;
            UiHelpers.DatGoiY(txtGhiChu, "Ví dụ: Xuất hủy lô hết hạn tháng 12/2026");
        }

        // Cột "Lý do" vẽ thành badge Lỗi.
        private void dgvChiTiet_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLyDo.Index) return;
            ThemeManager.VeBadgeTrongO(e, MucTrangThai.Loi);
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            try
            {
                PhieuMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu: " + ex.Message);
            }
        }

        

        private void PhieuMoi()
        {
            dsLo = bll.LayLoConTon();
            cboLoHang.DisplayMember = "HienThi";
            cboLoHang.ValueMember = "MaLo";
            cboLoHang.DataSource = dsLo;

            txtSoPhieu.Text = bll.LaySoPhieuMoi();
            dtpNgayLap.Value = DateTime.Now;
            txtGhiChu.Clear();
            nudSoLuong.Value = 1;
            cboLyDo.SelectedIndex = 0;
            dsHuy.Clear();
            LamMoiLuoi();
        }

     
        // Gán bản sao mới mỗi lần: dsHuy bị Clear/Add tại chỗ, nếu bind thẳng thì lưới dùng lại
        // CurrencyManager cũ (Position = -1) và văng "Index -1 does not have a value" khi bấm dòng.
        private void LamMoiLuoi()
        {
            dgvChiTiet.CurrentCell = null;
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = dsHuy.ToList();
            dgvChiTiet.ClearSelection();
            lblTongGiaTri.Text = bll.TinhTongGiaTri(dsHuy).ToString("N0") + " đ";
        }

      

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            LoHangDTO lo = cboLoHang.SelectedItem as LoHangDTO;
            if (lo == null) return;

            try
            {
                dsHuy.Add(bll.TaoDongHuy(dsHuy, lo, (int)nudSoLuong.Value, cboLyDo.Text));
                LamMoiLuoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLayLoHetHan_Click(object sender, EventArgs e)
        {
            if (dsLo == null) return;

            dsHuy.AddRange(bll.LayDongLoHetHan(dsLo, dsHuy));
            LamMoiLuoi();
        }

        private void btnPhieuMoi_Click(object sender, EventArgs e)
        {
            PhieuMoi();
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                bll.LuuPhieu(txtSoPhieu.Text, dtpNgayLap.Value, maNhanVien, txtGhiChu.Text, dsHuy);
                MessageBox.Show("Đã lưu phiếu " + txtSoPhieu.Text + ".");
                PhieuMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được phiếu: " + ex.Message);
            }
        }

        private void lblTongGiaTri_Click(object sender, EventArgs e)
        {

        }

        private void FrmXuatHuy_Load(object sender, EventArgs e)
        {

        }
    }
}
