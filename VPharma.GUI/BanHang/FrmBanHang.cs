using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL.BanHang;
using VPharma.DTO;
using VPharma.DTO.BanHang;
using VPharma.DTO.KhuyenMai;

namespace VPharma.GUI.BanHang
{
    public partial class FrmBanHang : ModuleFormBase
    {
        private readonly BanHangBLL _bll = new BanHangBLL();
        private readonly List<GioHangItemDTO> _gioHang = new List<GioHangItemDTO>();
        private int _maNhanVienHienTai;
        private int? _maKhachHang = null;
        private VoucherDTO _voucherApDung = null;
        private decimal _tienGiamVoucher = 0;
        private int? _maKMDon = null;
        private decimal _tienGiamKMDon = 0;
        private string _soHoaDonVuaLap = null;      // hóa đơn thanh toán gần nhất trong phiên, để nút In hóa đơn in lại

        public FrmBanHang(int maNhanVien)
        {
            InitializeComponent();
            _maNhanVienHienTai = maNhanVien;
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.F9) btnThanhToan.PerformClick(); };

            // Giỏ hàng: chỉ cột SL sửa được; Delete hoặc cột "Xóa" bỏ mọi dòng (mọi lô) của sản phẩm.
            dgvGioHang.ReadOnly = false;
            dgvGioHang.CellEndEdit += dgvGioHang_CellEndEdit;
            dgvGioHang.DataError += dgvGioHang_DataError;
            dgvGioHang.KeyDown += dgvGioHang_KeyDown;
            dgvGioHang.CellContentClick += dgvGioHang_CellContentClick;
        }

        // Một dòng hiển thị trong lưới giỏ hàng (mỗi lô một dòng); chỉ SL có setter để sửa trực tiếp.
        private sealed class DongGioHienThi
        {
            public string SanPham { get; set; }
            public string Lo { get; set; }
            public DateTime HSD { get; set; }
            public int SL { get; set; }
            public decimal DonGia { get; set; }
            public decimal Giam { get; set; }
            public decimal ThanhTien { get; set; }
        }

        private const string COT_XOA = "Xoa";

        // Đánh dấu tên sản phẩm kê đơn trong lưới; phần đuôi này được vẽ thành badge "Kê đơn".
        private const string DAU_KE_DON = " [Kê đơn]";

        protected override void ApplyTheme()
        {
            // Số tiền khách phải trả: chữ lớn màu Primary; tiền thối là ô chỉ đọc (nền HeaderBackground).
            lblKhachPhaiTra.Font = ThemeManager.AmountFont;
            lblKhachPhaiTra.ForeColor = ThemeManager.Primary;
            lblKhachPhaiTraTitle.ForeColor = ThemeManager.TextMain;
            lblTongTienHangTitle.ForeColor = ThemeManager.TextMuted;
            lblTienGiamTitle.ForeColor = ThemeManager.TextMuted;
            lblTienThoi.BackColor = ThemeManager.HeaderBackground;
            lblTienThoi.Font = ThemeManager.BodyBoldFont;

            UiHelpers.DatGoiY(txtTimSP, "Quét mã vạch hoặc gõ tên sản phẩm (↑↓ chọn gợi ý, Enter để thêm)");
            UiHelpers.DatGoiY(txtSDTKH, "Số điện thoại");
            UiHelpers.DatGoiY(txtMaVoucher, "Mã voucher");

            ToMauNutPhuongThuc();
        }

        // Tiền mặt / Chuyển khoản là 2 nút chọn một: nút đang chọn nền Tonal viền Primary, nút còn lại kiểu Secondary.
        private void ToMauNutPhuongThuc()
        {
            ToMauNutChon(rdoTienMat);
            ToMauNutChon(rdoChuyenKhoan);
        }

        private static void ToMauNutChon(RadioButton nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.Font = ThemeManager.ButtonFont;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.CheckedBackColor = ThemeManager.MenuActiveBackground;
            nut.FlatAppearance.MouseOverBackColor = ThemeManager.MenuHover;
            nut.FlatAppearance.MouseDownBackColor = ThemeManager.MenuActiveBackground;
            nut.FlatAppearance.BorderColor = nut.Checked ? ThemeManager.Primary : ThemeManager.Border;
            nut.BackColor = ThemeManager.Surface;
            nut.ForeColor = nut.Checked ? ThemeManager.MenuActiveText : ThemeManager.TextMain;
        }

        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            ToMauNutPhuongThuc();
        }

        // Hộp kê đơn: Chú ý khi chưa xác nhận; Tốt kèm giờ xác nhận khi đã tích.
        private void chkXacNhanKeDon_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatHopKeDon();
        }

        private void CapNhatHopKeDon()
        {
            string tenThuoc = string.Join(", ", _gioHang.Where(x => x.LaThuocKeDon).Select(x => x.TenSanPham).Distinct());
            if (chkXacNhanKeDon.Checked)
            {
                pnlKeDonInfo.Loai = VLoaiInfo.Tot;
                pnlKeDonInfo.NoiDung = $"Đơn có thuốc kê đơn ({tenThuoc}). Đã xác nhận kiểm tra đơn thuốc lúc {DateTime.Now:HH:mm}.";
            }
            else
            {
                pnlKeDonInfo.Loai = VLoaiInfo.ChuY;
                pnlKeDonInfo.NoiDung = $"Đơn có thuốc kê đơn ({tenThuoc}). Cần xác nhận đã kiểm tra đơn thuốc trước khi thanh toán.";
            }
        }

        // Cột Sản phẩm: vẽ tên rồi badge "Kê đơn" (mức Chú ý) ngay sau tên.
        private void dgvGioHang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            string giaTri = Convert.ToString(e.Value);
            if (!giaTri.EndsWith(DAU_KE_DON)) return;

            string ten = giaTri.Substring(0, giaTri.Length - DAU_KE_DON.Length);
            e.PaintBackground(e.CellBounds, true);
            bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
            var mauChu = dangChon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;
            // Chừa chỗ cho badge ở bên phải; tên dài thì cắt bằng dấu "…".
            const int RONG_BADGE = 66;
            int rongToiDa = Math.Max(20, e.CellBounds.Width - 6 - RONG_BADGE - 8);
            int rongTen = Math.Min(rongToiDa, TextRenderer.MeasureText(e.Graphics, ten, e.CellStyle.Font,
                new System.Drawing.Size(int.MaxValue, e.CellBounds.Height), TextFormatFlags.NoPrefix).Width);
            var khungChu = new System.Drawing.Rectangle(e.CellBounds.X + 6, e.CellBounds.Y, rongTen, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics, ten, e.CellStyle.Font, khungChu, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int xBadge = khungChu.Right + 6;
            var khungBadge = new System.Drawing.Rectangle(xBadge, e.CellBounds.Y, e.CellBounds.Right - xBadge, e.CellBounds.Height);
            var mau = ThemeManager.LayMauBadge(MucTrangThai.ChuY);
            ThemeManager.VeVienThuoc(e.Graphics, khungBadge, "Kê đơn", ThemeManager.StatusFont, mau.Nen, mau.Chu,
                System.Drawing.ContentAlignment.MiddleLeft, 8);
            e.Handled = true;
        }
        // Bấm nút quét: đưa con trỏ về ô tìm sản phẩm để nhận mã từ máy quét.
        private void btnScan_Click(object sender, EventArgs e)
        {
            txtTimSP.Focus();
        }

        private void txtTimSP_KeyDown(object sender, KeyEventArgs e)
        {
            // Danh sách gợi ý đang mở thì ↑/↓/Enter/Esc thuộc về danh sách.
            if (goiYSanPham.XuLyPhim(e)) return;

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnThemSP.PerformClick();
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string kw = txtTimSP.Text.Trim();
            if (string.IsNullOrEmpty(kw)) return;

            ThemVaoGio(_bll.TimSanPhamThemVaoGio(kw));
        }

        // ===== Gợi ý sản phẩm khi gõ =====
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        private void goiYSanPham_TimGoiY(object sender, VGoiYTimEventArgs e)
        {
            try
            {
                e.KetQua = _bll.GoiYSanPham(e.TuKhoa).Select(sp => new VGoiYMuc
                {
                    Ten = sp.TenSanPham,
                    MoTa = sp.MaVach + "  ·  Tồn " + sp.TonBanDuoc.ToString("N0", ViVN)
                           + "  ·  HSD gần nhất " + sp.HanGanNhat.ToString("dd/MM/yyyy"),
                    GiaTri = sp.GiaBan.ToString("N0", ViVN) + " ₫",
                    Nhan = sp.LaThuocKeDon ? "Kê đơn" : null,
                    Tag = sp.MaSanPham
                }).ToList();
            }
            catch (Exception)
            {
                // Lỗi khi đang gõ thì chỉ không hiện gợi ý; Enter vẫn tìm theo cách cũ và báo lỗi nếu có.
                e.KetQua = new List<VGoiYMuc>();
            }
        }

        private void goiYSanPham_DaChon(object sender, VGoiYChonEventArgs e)
        {
            try
            {
                ThemVaoGio(_bll.TimSanPhamThemVaoGio((int)e.Muc.Tag));
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Không thêm được sản phẩm: " + ex.Message);
            }
        }

        // Thêm 1 đơn vị của sản phẩm tìm được; BLL phân bổ lại theo FEFO (hết lô gần hạn thì sang lô kế tiếp).
        private void ThemVaoGio(GioHangItemDTO sp)
        {
            if (sp == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm còn hạn/tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ApDungGioMoi(_bll.ThemVaoGio(_gioHang, sp.MaSanPham, 1)))
                txtTimSP.Clear();
        }

        // Thay giỏ hàng bằng kết quả BLL trả về; thất bại thì báo và giữ nguyên giỏ.
        private bool ApDungGioMoi(ServiceResult<List<GioHangItemDTO>> ketQua)
        {
            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                CapNhatGiaoDienGioHang();
                return false;
            }
            _gioHang.Clear();
            _gioHang.AddRange(ketQua.Data);
            CapNhatGiaoDienGioHang();
            return true;
        }

        // Sửa SL ở một dòng: BLL tính tổng mới của sản phẩm và phân bổ lại các lô.
        private void dgvGioHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvGioHang, e.RowIndex) || e.RowIndex >= _gioHang.Count) return;
            if (dgvGioHang.Columns[e.ColumnIndex].Name != "SL") return;

            var dong = dgvGioHang.Rows[e.RowIndex].DataBoundItem as DongGioHienThi;
            if (dong == null) return;
            int maLo = _gioHang[e.RowIndex].MaLo;
            int soLuongMoi = dong.SL;
            // Nạp lại lưới sau khi ô thoát hẳn chế độ sửa.
            BeginInvoke(new Action(() => ApDungGioMoi(_bll.SuaSoLuongDong(_gioHang, maLo, soLuongMoi))));
        }

        // Ô SL nhập chữ hoặc số quá lớn: báo và trả lại giá trị cũ.
        private void dgvGioHang_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = false;
            dgvGioHang.CancelEdit();
            UiHelpers.ShowWarning("Số lượng phải là số nguyên không âm.");
        }

        private void dgvGioHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || dgvGioHang.IsCurrentCellInEditMode || dgvGioHang.CurrentRow == null) return;
            e.Handled = true;
            XoaSanPhamCuaDong(dgvGioHang.CurrentRow.Index);
        }

        private void dgvGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvGioHang, e.RowIndex) || dgvGioHang.Columns[e.ColumnIndex].Name != COT_XOA) return;
            XoaSanPhamCuaDong(e.RowIndex);
        }

        // Xóa một dòng là xóa mọi dòng (mọi lô) của sản phẩm đó.
        private void XoaSanPhamCuaDong(int chiSoDong)
        {
            if (chiSoDong < 0 || chiSoDong >= _gioHang.Count) return;
            List<GioHangItemDTO> gioMoi = _bll.XoaSanPham(_gioHang, _gioHang[chiSoDong].MaSanPham);
            _gioHang.Clear();
            _gioHang.AddRange(gioMoi);
            CapNhatGiaoDienGioHang();
        }

        private void btnTimKH_Click(object sender, EventArgs e)
        {
            var dt = _bll.TimKhachHang(txtSDTKH.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                _maKhachHang = (int)dt.Rows[0]["MaKhachHang"];
                lblTenKH.Text = $"{dt.Rows[0]["HoTen"]} · {dt.Rows[0]["DiemTichLuy"]} điểm tích lũy";
            }
            else
            {
                _maKhachHang = null;
                lblTenKH.Text = "Khách lẻ (không tìm thấy SĐT)";
            }
        }

        // "+ Khách mới": thêm nhanh khách (điền sẵn SĐT đang gõ) rồi gán luôn cho đơn hiện tại.
        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmKhachMoi(txtSDTKH.Text))
            {
                if (frm.ShowDialog(FindForm()) != DialogResult.OK || frm.KhachMoi == null) return;

                var kh = frm.KhachMoi;
                _maKhachHang = kh.MaKhachHang;
                txtSDTKH.Text = kh.SoDienThoai;
                lblTenKH.Text = $"{kh.HoTen} · 0 điểm tích lũy";
            }
        }

        // In hóa đơn vừa thanh toán. Đơn đang trong giỏ chưa có số hóa đơn nên phải thanh toán trước.
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count > 0)
            {
                UiHelpers.ShowWarning("Đơn hiện tại chưa thanh toán. Bấm Thanh toán (F9) trước, sau đó in hóa đơn.");
                return;
            }
            if (_soHoaDonVuaLap == null)
            {
                UiHelpers.ShowInfo("Chưa có hóa đơn nào được thanh toán trong phiên bán hàng này.");
                return;
            }
            InHoaDon(_soHoaDonVuaLap);
        }

        private void InHoaDon(string soHoaDon)
        {
            try
            {
                var hd = _bll.LayHoaDonDeIn(soHoaDon);
                if (hd == null)
                {
                    UiHelpers.ShowWarning("Không tìm thấy hóa đơn " + soHoaDon + ".");
                    return;
                }
                HoaDonIn.XemVaIn(FindForm(), hd, false);
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Không in được hóa đơn: " + ex.Message);
            }
        }

        private void btnApDungVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                decimal tongSauKMSP = _gioHang.Sum(x => x.ThanhTien);
                var kq = _bll.KiemTraVoucher(txtMaVoucher.Text, tongSauKMSP);
                _voucherApDung = kq.Voucher;
                _tienGiamVoucher = kq.TienGiam;
                CapNhatTongTien();
                MessageBox.Show($"Áp dụng voucher {_voucherApDung.MaCode} thành công! (Không cộng dồn KM đơn hàng)");
            }
            catch (Exception ex)
            {
                _voucherApDung = null;
                _tienGiamVoucher = 0;
                MessageBox.Show(ex.Message, "Không thể áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTongTien();
            }
        }

        private void CapNhatGiaoDienGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang.Select(x => new DongGioHienThi
            {
                SanPham = x.TenSanPham + (x.LaThuocKeDon ? DAU_KE_DON : ""),
                Lo = x.SoLo,
                HSD = x.HanSuDung,
                SL = x.SoLuong,
                DonGia = x.DonGia,
                Giam = x.GiamGiaDong,
                ThanhTien = x.ThanhTien
            }).ToList();
            DatTieuDeCotGioHang();

            bool coKeDon = _gioHang.Any(x => x.LaThuocKeDon);
            pnlKeDon.Visible = coKeDon;
            if (!coKeDon) chkXacNhanKeDon.Checked = false;
            if (coKeDon) CapNhatHopKeDon();

            CapNhatTongTien();
        }

        // Tiêu đề cột và kiểu chữ: Lô dùng phông đơn cách, Thành tiền đậm; chỉ SL sửa được; cột Xóa ở cuối.
        private void DatTieuDeCotGioHang()
        {
            if (!dgvGioHang.Columns.Contains("SL")) return;
            foreach (DataGridViewColumn cot in dgvGioHang.Columns)
                cot.ReadOnly = cot.Name != "SL";

            if (!dgvGioHang.Columns.Contains(COT_XOA))
            {
                var cotXoa = new DataGridViewLinkColumn
                {
                    Name = COT_XOA,
                    HeaderText = "",
                    Text = "Xóa",
                    UseColumnTextForLinkValue = true,
                    LinkBehavior = LinkBehavior.NeverUnderline,
                    LinkColor = ThemeManager.Danger,
                    ActiveLinkColor = ThemeManager.Danger,
                    VisitedLinkColor = ThemeManager.Danger,
                    TrackVisitedState = false,
                    ReadOnly = true
                };
                cotXoa.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvGioHang.Columns.Add(cotXoa);
            }
            dgvGioHang.Columns[COT_XOA].DisplayIndex = dgvGioHang.Columns.Count - 1;

            dgvGioHang.Columns["SanPham"].HeaderText = "Sản phẩm";
            dgvGioHang.Columns["Lo"].HeaderText = "Lô";
            dgvGioHang.Columns["Lo"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            dgvGioHang.Columns["HSD"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvGioHang.Columns["SL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGioHang.Columns["SL"].ToolTipText = "Bấm vào ô để sửa số lượng";
            dgvGioHang.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvGioHang.Columns["Giam"].HeaderText = "Giảm";
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Font = ThemeManager.BodyBoldFont;

            // Mọi cột giãn theo khung (không cuộn ngang); cột ngắn lề hẹp, rộng tối thiểu bằng nội dung
            // hoặc từ dài nhất của tiêu đề; cột Sản phẩm nhận phần còn lại.
            System.Drawing.Font fontTieuDe = dgvGioHang.ColumnHeadersDefaultCellStyle.Font ?? dgvGioHang.Font;
            foreach (DataGridViewColumn cot in dgvGioHang.Columns)
            {
                cot.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (cot.Name == "SanPham")
                {
                    cot.MinimumWidth = 90;
                    cot.FillWeight = 1000;
                    continue;
                }
                cot.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
                cot.HeaderCell.Style.Padding = new Padding(4, 0, 4, 0);
                int rongNoiDung = cot.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true);
                int rongTieuDe = cot.HeaderText.Split(' ')
                    .Select(tu => TextRenderer.MeasureText(tu, fontTieuDe).Width)
                    .DefaultIfEmpty(0).Max() + 12;
                cot.MinimumWidth = Math.Max(30, Math.Max(rongNoiDung, rongTieuDe));
                cot.FillWeight = 1;
            }
        }

        private void CapNhatTongTien()
        {
            decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
            var kmDon = _bll.TinhKMDonHangTotNhat(tongHang);

            // Voucher không cộng dồn với KM đơn hàng
            if (_voucherApDung != null)
            {
                _maKMDon = null;
                _tienGiamKMDon = 0;
                lblKMInfo.Loai = VLoaiInfo.Tot;
                lblKMInfo.NoiDung = $"Đang dùng voucher: {_voucherApDung.MaCode} (-{_tienGiamVoucher:N0} ₫)";
            }
            else
            {
                _maKMDon = kmDon.MaKM;
                _tienGiamKMDon = kmDon.TienGiam;
                lblKMInfo.Loai = kmDon.MaKM.HasValue ? VLoaiInfo.Tot : VLoaiInfo.ThongTin;
                lblKMInfo.NoiDung = kmDon.MaKM.HasValue ? $"Đang áp dụng: {kmDon.TenKM}" : "Không có KM đơn hàng";
            }

            decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
            lblTongTienHang.Text = tongHang.ToString("N0");
            lblTienGiam.Text = $"-{(_tienGiamKMDon + _tienGiamVoucher):N0}";
            lblKhachPhaiTra.Text = $"{phaiTra:N0} ₫";
            TinhTienThoi();
        }

        private void txtKhachDua_TextChanged(object sender, EventArgs e) => TinhTienThoi();

        private void TinhTienThoi()
        {
            decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
            decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
            if (decimal.TryParse(txtKhachDua.Text.Replace(",", "").Replace(".", ""), out decimal khachDua))
            {
                lblTienThoi.Text = Math.Max(0, khachDua - phaiTra).ToString("N0");
            }
            else lblTienThoi.Text = "0";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Any(x => x.LaThuocKeDon) && !chkXacNhanKeDon.Checked)
            {
                MessageBox.Show("Đơn hàng có thuốc kê đơn. Vui lòng tích xác nhận đã kiểm tra đơn thuốc!", "Quy định bắt buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
                decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
                decimal khachDua = rdoChuyenKhoan.Checked ? phaiTra : decimal.Parse(txtKhachDua.Text.Replace(",", "").Replace(".", ""));

                // Chuyển khoản: hiện mã VietQR, chỉ lưu hóa đơn khi thu ngân xác nhận đã nhận tiền.
                if (rdoChuyenKhoan.Checked && phaiTra > 0 && _gioHang.Count > 0 && !XacNhanChuyenKhoan(phaiTra))
                    return;

                var hd = new HoaDonDTO
                {
                    MaNhanVien = _maNhanVienHienTai,
                    MaKhachHang = _maKhachHang,
                    MaKhuyenMai = _maKMDon,
                    MaVoucher = _voucherApDung?.MaVoucher,
                    TongTienHang = tongHang,
                    TienGiamKhuyenMai = _tienGiamKMDon,
                    TienGiamVoucher = _tienGiamVoucher,
                    TongThanhToan = phaiTra,
                    PhuongThucTT = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt",
                    TienKhachDua = khachDua,
                    TienThoi = Math.Max(0, khachDua - phaiTra),
                    DaXacNhanKeDon = chkXacNhanKeDon.Checked,
                    ThoiDiemXacNhan = chkXacNhanKeDon.Checked ? (DateTime?)DateTime.Now : null
                };

                string soHD = _bll.ThanhToan(hd, _gioHang);
                _soHoaDonVuaLap = soHD;
                btnDonMoi.PerformClick();
                var chon = MessageBox.Show($"Thanh toán thành công! Số hóa đơn: {soHD}\n\nIn hóa đơn ngay?", "Thành công",
                                           MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (chon == DialogResult.Yes) InHoaDon(soHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mở hộp mã QR chuyển khoản; true nếu thu ngân bấm "Đã nhận tiền".
        private bool XacNhanChuyenKhoan(decimal soTien)
        {
            var tk = _bll.LayTaiKhoanNhanTien();
            if (tk == null)
            {
                UiHelpers.ShowWarning("Chưa cấu hình tài khoản nhận tiền chuyển khoản.\n"
                    + "Chạy script VPharma.DAL\\SQL\\04_CapNhat_ChuyenKhoan.sql hoặc thêm NGAN_HANG_BIN, NGAN_HANG_SO_TK vào ThamSoHeThong.");
                return false;
            }

            string noiDung = _bll.TaoNoiDungChuyenKhoan(DateTime.Now);
            string chuoiQR = _bll.TaoChuoiVietQR(tk, soTien, noiDung);
            using (var frm = new FrmQRChuyenKhoan(tk, soTien, VPharma.BLL.BanHang.VietQR.ChuanHoaNoiDung(noiDung), chuoiQR))
            {
                return frm.ShowDialog(FindForm()) == DialogResult.OK;
            }
        }

        private void btnDonMoi_Click(object sender, EventArgs e)
        {
            _gioHang.Clear();
            _maKhachHang = null;
            _voucherApDung = null;
            _tienGiamVoucher = 0;
            txtSDTKH.Clear();
            txtMaVoucher.Clear();
            txtKhachDua.Clear();
            lblTenKH.Text = "Khách lẻ";
            CapNhatGiaoDienGioHang();
        }
    }
}