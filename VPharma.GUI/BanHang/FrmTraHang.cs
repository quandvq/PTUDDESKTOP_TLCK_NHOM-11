using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.BanHang
{
    public partial class FrmTraHang : ModuleFormBase
    {
        private static readonly CultureInfo VN = new CultureInfo("vi-VN");
        private const string GachNgang = "—";
        // Đuôi đánh dấu thuốc kê đơn trong ô Sản phẩm; được vẽ thành badge mức Lỗi.
        private const string DAU_KE_DON = "  [Kê đơn – không nhận trả]";
        private const string LOI_KHONG_PHAI_SO = "Số lượng phải là số nguyên ≥ 0";

        private readonly TraHangBLL _bll = new TraHangBLL();
        private HoaDonTraDTO _hoaDon;
        private bool _dangNap;

        // Ô nhập đang dùng cho cột SL trả (DataGridView dùng lại cùng một TextBox cho mọi ô).
        private TextBox _oNhapSL;

        // Dòng đang rê chuột trên ô SL (-1 = không có) và font số trong ô SL (BodyBoldFont, to hơn chữ bảng 1pt).
        private int _dongReChuot = -1;
        private Font _fontOSoLuong;

        private readonly int maNhanVien = 1;

        public FrmTraHang()
        {
            InitializeComponent();
            CaiDatLuoi();
            GanSuKien();
            LamLai();
        }

        private void CaiDatLuoi()
        {
            var cot = (DataGridViewComboBoxColumn)dgvSanPham.Columns["colTinhTrang"];
            cot.Items.Clear();
            cot.Items.Add(AppConstants.TinhTrangNguyenVen);
            cot.Items.Add(AppConstants.TinhTrangHuHong);
        }

        private void GanSuKien()
        {
            btnTraCuu.Click += btnTraCuu_Click;
            btnTraTatCa.Click += btnTraTatCa_Click;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            btnLamLai.Click += btnLamLai_Click;
            txtSoHoaDon.KeyDown += txtSoHoaDon_KeyDown;
            dgvSanPham.CellValueChanged += dgvSanPham_CellValueChanged;
            dgvSanPham.CurrentCellDirtyStateChanged += dgvSanPham_CurrentCellDirtyStateChanged;
            dgvSanPham.EditingControlShowing += dgvSanPham_EditingControlShowing;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            dgvSanPham.CellMouseEnter += dgvSanPham_CellMouseEnter;
            dgvSanPham.CellMouseLeave += dgvSanPham_CellMouseLeave;
        }

        protected override void ApplyTheme()
        {
            // Khối tổng: nền HeaderBackground; điểm thu hồi màu OnWarning, tổng tiền hoàn AmountFont màu Primary.
            groupBox2.BackColor = ThemeManager.HeaderBackground;
            groupBox2.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, groupBox2.ClientRectangle, ThemeManager.Border, ButtonBorderStyle.Solid);
            label5.Font = ThemeManager.CaptionFont;
            label5.ForeColor = ThemeManager.TextMuted;
            lblGiaTriDiem.Font = ThemeManager.BodyBoldFont;
            lblGiaTriDiem.ForeColor = ThemeManager.OnWarning;
            lblGiaTriTien.Font = ThemeManager.AmountFont;
            lblGiaTriTien.ForeColor = ThemeManager.Primary;
            colTienHoan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienHoan.DefaultCellStyle.Font = ThemeManager.BodyBoldFont;
            colDaMua.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDaTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSLTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Cột "SL trả lần này": tiêu đề nổi (Semibold, Primary, nền MenuActiveBackground), rộng tối thiểu 140px.
            colSLTra.HeaderText = "SL trả lần này ✎";
            colSLTra.HeaderCell.Style.Font = ThemeManager.BodyBoldFont;
            colSLTra.HeaderCell.Style.ForeColor = ThemeManager.Primary;
            colSLTra.HeaderCell.Style.BackColor = ThemeManager.MenuActiveBackground;
            colSLTra.HeaderCell.Style.SelectionBackColor = ThemeManager.MenuActiveBackground;
            colSLTra.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSLTra.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            // Đủ rộng cho tiêu đề trên một dòng, không dưới 140px.
            colSLTra.MinimumWidth = Math.Max(140, TextRenderer.MeasureText(colSLTra.HeaderText, ThemeManager.BodyBoldFont).Width + 32);
            dgvSanPham.RowTemplate.Height = 40;

            Font fontBang = dgvSanPham.DefaultCellStyle.Font ?? dgvSanPham.Font;
            _fontOSoLuong = new Font(ThemeManager.BodyBoldFont.FontFamily, fontBang.Size + 1f, ThemeManager.BodyBoldFont.Style);
            Disposed += (s, e) => _fontOSoLuong.Dispose();

            lblGoiYNhap.Font = ThemeManager.NoteFont;
            lblGoiYNhap.ForeColor = ThemeManager.TextMuted;

            UiHelpers.DatGoiY(txtSoHoaDon, "Nhập số hóa đơn (Enter để tra cứu)");
            UiHelpers.DatGoiY(txtLyDo, "Nhập lý do khách trả hàng");
        }

        // Ô Sản phẩm của thuốc kê đơn: vẽ tên rồi badge "Kê đơn – không nhận trả" mức Lỗi.
        private void dgvSanPham_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colSLTra.Index)
            {
                VeOSoLuong(e);
                return;
            }
            if (e.RowIndex < 0 || e.ColumnIndex != colSanPham.Index) return;
            string giaTri = Convert.ToString(e.Value);
            if (!giaTri.EndsWith(DAU_KE_DON)) return;

            string ten = giaTri.Substring(0, giaTri.Length - DAU_KE_DON.Length);
            string nhan = DAU_KE_DON.Trim().Trim('[', ']');
            e.PaintBackground(e.CellBounds, true);
            bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
            var mauChu = dangChon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;

            int rongBadge = TextRenderer.MeasureText(nhan, ThemeManager.StatusFont).Width + 16;
            int rongToiDa = Math.Max(20, e.CellBounds.Width - 6 - rongBadge - 8);
            int rongTen = Math.Min(rongToiDa, TextRenderer.MeasureText(e.Graphics, ten, e.CellStyle.Font,
                new System.Drawing.Size(int.MaxValue, e.CellBounds.Height), TextFormatFlags.NoPrefix).Width);
            var khungChu = new System.Drawing.Rectangle(e.CellBounds.X + 6, e.CellBounds.Y, rongTen, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics, ten, e.CellStyle.Font, khungChu, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int xBadge = khungChu.Right + 6;
            var khungBadge = new System.Drawing.Rectangle(xBadge, e.CellBounds.Y, e.CellBounds.Right - xBadge, e.CellBounds.Height);
            var mau = ThemeManager.LayMauBadge(MucTrangThai.Loi);
            ThemeManager.VeVienThuoc(e.Graphics, khungBadge, nhan, ThemeManager.StatusFont, mau.Nen, mau.Chu,
                System.Drawing.ContentAlignment.MiddleLeft, 8);
            e.Handled = true;
        }

        // Ô SL ở dòng được trả: vẽ một ô nhập nổi bo góc 6px, cách mép 6px, số canh giữa.
        // SL = 0: nền trắng, viền Primary 1.5px, số 0 màu Outline kèm chữ mờ "Nhập SL".
        // SL > 0: nền MenuActiveBackground, chữ MenuActiveText, viền Primary 2px.
        // Có lỗi: nền DangerBackground, viền Danger 2px. Rê chuột: viền PrimaryHover.
        // Dòng không được trả: để lưới vẽ mặc định ("—" màu Outline, không khung).
        private void VeOSoLuong(DataGridViewCellPaintingEventArgs e)
        {
            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
            if (ct == null || !ct.ChoPhepTra || _fontOSoLuong == null) return;

            e.PaintBackground(e.CellBounds, true);
            Rectangle khung = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + 6, e.CellBounds.Width - 13, e.CellBounds.Height - 13);
            if (khung.Width < 12 || khung.Height < 12)
            {
                e.Handled = true;
                return;
            }

            bool coLoi = !string.IsNullOrEmpty(row.Cells[colSLTra.Index].ErrorText);
            bool coSo = !coLoi && ct.SoLuongTra > 0;
            bool dangRe = e.RowIndex == _dongReChuot;

            Color nen = ThemeManager.Surface, vien = dangRe ? ThemeManager.PrimaryHover : ThemeManager.Primary, mauChu = ThemeManager.Outline;
            float doDay = 1.5f;
            if (coLoi)
            {
                nen = ThemeManager.DangerBackground; vien = ThemeManager.Danger; mauChu = ThemeManager.OnDanger; doDay = 2f;
            }
            else if (coSo)
            {
                nen = ThemeManager.MenuActiveBackground; mauChu = ThemeManager.MenuActiveText; doDay = 2f;
            }

            Graphics g = e.Graphics;
            SmoothingMode cu = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath duong = ThemeManager.TaoDuongBoGoc(khung, 6))
            using (SolidBrush coNen = new SolidBrush(nen))
            using (Pen but = new Pen(vien, doDay))
            {
                g.FillPath(coNen, duong);
                g.DrawPath(but, duong);
            }
            g.SmoothingMode = cu;

            const TextFormatFlags canhGiua = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            if (coLoi || coSo)
            {
                TextRenderer.DrawText(g, Convert.ToString(e.Value), _fontOSoLuong, khung, mauChu, canhGiua);
            }
            else
            {
                // "0" cùng chữ mờ "Nhập SL", cả cụm canh giữa trong ô.
                const string goiY = "Nhập SL";
                const TextFormatFlags trai = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
                Size coSoKhong = TextRenderer.MeasureText(g, "0", _fontOSoLuong, Size.Empty, trai);
                Size coGoiY = TextRenderer.MeasureText(g, goiY, ThemeManager.CaptionFont, Size.Empty, trai);
                int x = khung.X + Math.Max(0, (khung.Width - coSoKhong.Width - 6 - coGoiY.Width) / 2);
                TextRenderer.DrawText(g, "0", _fontOSoLuong, new Rectangle(x, khung.Y, coSoKhong.Width, khung.Height), ThemeManager.Outline, trai);
                Rectangle khungGoiY = new Rectangle(x + coSoKhong.Width + 6, khung.Y, Math.Max(0, khung.Right - x - coSoKhong.Width - 6), khung.Height);
                TextRenderer.DrawText(g, goiY, ThemeManager.CaptionFont, khungGoiY, ControlPaint.Light(ThemeManager.Outline), trai | TextFormatFlags.EndEllipsis);
            }
            e.Handled = true;
        }

        private bool LaOSoLuongDuocTra(int dong, int cot)
        {
            if (cot != colSLTra.Index || dong < 0 || dong >= dgvSanPham.Rows.Count) return false;
            ChiTietTraDTO ct = dgvSanPham.Rows[dong].Tag as ChiTietTraDTO;
            return ct != null && ct.ChoPhepTra;
        }

        // Một cú click vào ô SL là vào chế độ sửa ngay.
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!LaOSoLuongDuocTra(e.RowIndex, e.ColumnIndex) || dgvSanPham.IsCurrentCellInEditMode) return;
            dgvSanPham.BeginEdit(true);
        }

        private void dgvSanPham_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (LaOSoLuongDuocTra(e.RowIndex, e.ColumnIndex))
            {
                _dongReChuot = e.RowIndex;
                dgvSanPham.Cursor = Cursors.IBeam;
                dgvSanPham.InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
            else
            {
                dgvSanPham.Cursor = Cursors.Default;
            }
        }

        private void dgvSanPham_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (_dongReChuot < 0) return;
            int dongCu = _dongReChuot;
            _dongReChuot = -1;
            dgvSanPham.Cursor = Cursors.Default;
            if (dongCu < dgvSanPham.Rows.Count) dgvSanPham.InvalidateCell(colSLTra.Index, dongCu);
        }

        private void txtSoHoaDon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            btnTraCuu.PerformClick();
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            try
            {
                _hoaDon = _bll.TraCuu(txtSoHoaDon.Text);
                HienThongTinHoaDon();
                NapLuoi();
                CapNhatTong();
                btnTraTatCa.Enabled = true;
                DuaConTroVaoOSoLuong(null);
            }
            catch (Exception ex)
            {
                XoaHoaDon();
                MessageBox.Show(ex.Message, "Tra cứu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Trả tất cả: mỗi dòng được trả lấy đủ số còn trả được; dòng kê đơn hoặc đã trả hết giữ nguyên.
        private void btnTraTatCa_Click(object sender, EventArgs e)
        {
            if (_hoaDon == null) return;
            dgvSanPham.EndEdit();

            foreach (DataGridViewRow row in dgvSanPham.Rows)
            {
                ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
                if (ct == null || !ct.ChoPhepTra) continue;

                _dangNap = true;
                row.Cells[colSLTra.Index].Value = ct.ConLai;
                _dangNap = false;
                CapNhatDong(row, ct);
            }
            CapNhatTong();
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (_hoaDon == null)
            {
                MessageBox.Show("Vui lòng tra cứu hóa đơn gốc trước.", "Khách trả hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoHoaDon.Focus();
                return;
            }

            // Ghi nhận số đang gõ dở trong ô (CellValueChanged cập nhật dòng và báo lỗi ô nếu có).
            dgvSanPham.EndEdit();

            DataGridViewCell oLoi = TimOSoLuongLoi();
            if (oLoi != null)
            {
                MessageBox.Show("Có số lượng trả không hợp lệ, vui lòng kiểm tra các ô tô đỏ.", "Khách trả hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvSanPham.CurrentCell = oLoi;
                dgvSanPham.Focus();
                return;
            }

            List<ChiTietTraDTO> dsTra = _hoaDon.ChiTiet.Where(ct => ct.ChoPhepTra && ct.SoLuongTra > 0).ToList();
            if (dsTra.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng trả hoặc bấm “Trả tất cả”.", "Khách trả hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DuaConTroVaoOSoLuong(null);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                MessageBox.Show("Vui lòng nhập lý do trả.", "Khách trả hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus();
                return;
            }

            int soLuong = dsTra.Sum(ct => ct.SoLuongTra);
            decimal tongHoan = _bll.TinhTongHoan(dsTra);
            int diem = _bll.TinhDiemThuHoi(_hoaDon, tongHoan);
            string cauHoi = "Trả " + soLuong + " sản phẩm, hoàn " + tongHoan.ToString("N0", VN) + " đ, thu hồi "
                + diem + " điểm. Lưu phiếu trả?";
            if (MessageBox.Show(cauHoi, "Xác nhận trả hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string soPhieu = _bll.LuuPhieu(_hoaDon, txtLyDo.Text, maNhanVien);
                MessageBox.Show("Đã lưu phiếu trả " + soPhieu + ".", "Khách trả hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không lưu được phiếu trả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            LamLai();
        }

        private void dgvSanPham_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Ô chọn tình trạng: ghi nhận ngay khi chọn để tiền hoàn cập nhật luôn.
            if (dgvSanPham.IsCurrentCellDirty && dgvSanPham.CurrentCell is DataGridViewComboBoxCell)
                dgvSanPham.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvSanPham_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_dangNap || e.RowIndex < 0 || e.RowIndex >= dgvSanPham.Rows.Count) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
            if (ct == null || !ct.ChoPhepTra) return;

            CapNhatDong(row, ct);
            CapNhatTong();
        }

        // Cột SL trả chỉ nhận chữ số; gỡ handler cũ trước khi gắn vì TextBox sửa ô được dùng lại.
        private void dgvSanPham_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (_oNhapSL != null) _oNhapSL.KeyPress -= oNhapSL_KeyPress;
            _oNhapSL = null;

            TextBox o = e.Control as TextBox;
            if (o == null || dgvSanPham.CurrentCell == null || dgvSanPham.CurrentCell.ColumnIndex != colSLTra.Index) return;

            _oNhapSL = o;
            _oNhapSL.KeyPress += oNhapSL_KeyPress;

            // Ô đang sửa: nền trắng, chữ như ô nổi, canh giữa; chọn sẵn toàn bộ để gõ đè.
            e.CellStyle.BackColor = ThemeManager.Surface;
            e.CellStyle.ForeColor = ThemeManager.TextMain;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (_fontOSoLuong != null) e.CellStyle.Font = _fontOSoLuong;
            o.BeginInvoke(new Action(o.SelectAll));
        }

        private void oNhapSL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        // Đọc số lượng trả và đánh dấu lỗi ngay trên ô (không bật hộp thoại).
        private int DocSoLuongTra(DataGridViewRow row, ChiTietTraDTO ct)
        {
            DataGridViewCell o = row.Cells[colSLTra.Index];
            string chu = Convert.ToString(o.Value).Trim();
            if (chu.Length == 0) chu = "0";

            int sl;
            if (!int.TryParse(chu, NumberStyles.None, CultureInfo.InvariantCulture, out sl))
            {
                o.ErrorText = LOI_KHONG_PHAI_SO;
                return 0;
            }
            if (sl > ct.ConLai)
            {
                // Giữ nguyên số đã nhập trong ô để nhân viên tự sửa, nhưng không tính vào tiền hoàn/điểm.
                o.ErrorText = "Còn trả được tối đa " + ct.ConLai;
                return 0;
            }

            o.ErrorText = "";
            o.Value = sl;   // chuẩn hóa ("007" → 7, ô rỗng → 0)
            return sl;
        }

        // Cập nhật số lượng, tình trạng và tiền hoàn của một dòng từ các ô của nó.
        private void CapNhatDong(DataGridViewRow row, ChiTietTraDTO ct)
        {
            _dangNap = true;
            ct.SoLuongTra = DocSoLuongTra(row, ct);
            ct.TinhTrang = Convert.ToString(row.Cells[colTinhTrang.Index].Value);
            ct.TienHoan = _bll.TinhTienHoan(ct);
            row.Cells[colTienHoan.Index].Value = ct.TienHoan.ToString("N0", VN);
            // Dòng đã nhập số hợp lệ: cả dòng đổi nền nhẹ.
            bool hopLe = string.IsNullOrEmpty(row.Cells[colSLTra.Index].ErrorText);
            row.DefaultCellStyle.BackColor = hopLe && ct.SoLuongTra > 0 ? ThemeManager.MenuActiveBackground : Color.Empty;
            _dangNap = false;
        }

        private DataGridViewCell TimOSoLuongLoi()
        {
            foreach (DataGridViewRow row in dgvSanPham.Rows)
            {
                ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
                if (ct == null || !ct.ChoPhepTra) continue;
                DataGridViewCell o = row.Cells[colSLTra.Index];
                if (!string.IsNullOrEmpty(o.ErrorText)) return o;
            }
            return null;
        }

        // Đặt con trỏ vào ô SL của dòng được trả đầu tiên và mở sửa ngay để nhân viên gõ số.
        private void DuaConTroVaoOSoLuong(DataGridViewRow dong)
        {
            if (dong == null)
            {
                foreach (DataGridViewRow row in dgvSanPham.Rows)
                {
                    ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
                    if (ct != null && ct.ChoPhepTra) { dong = row; break; }
                }
            }
            if (dong == null) return;

            dgvSanPham.Focus();
            dgvSanPham.CurrentCell = dong.Cells[colSLTra.Index];
            dgvSanPham.BeginEdit(true);
        }

        private void HienThongTinHoaDon()
        {
            string hanTra = "Còn " + _hoaDon.SoNgayConLai + " ngày được trả";
            if (_hoaDon.SoNgayConLai == 0)
                hanTra = "Hôm nay là ngày cuối được trả";

            lblThongTinHoaDon.Text = string.Format("Ngày mua {0:dd/MM/yyyy} · Khách: {1} · {2}",
                _hoaDon.NgayLap, _hoaDon.TenKhachHang, hanTra);
            lblThongTinHoaDon.Visible = true;
        }

        private void NapLuoi()
        {
            _dangNap = true;
            dgvSanPham.Rows.Clear();

            foreach (ChiTietTraDTO ct in _hoaDon.ChiTiet)
            {
                DataGridViewRow row = dgvSanPham.Rows[dgvSanPham.Rows.Add()];
                row.Tag = ct;   // nhớ dòng này ứng với sản phẩm nào
                row.Cells["colSanPham"].Value = ct.TenSanPham;
                row.Cells["colDaMua"].Value = ct.DaMua;
                row.Cells["colDaTra"].Value = ct.DaTra;

                if (ct.KeDon)
                {
                    row.Cells["colSanPham"].Value = ct.TenSanPham + DAU_KE_DON;
                    row.DefaultCellStyle.BackColor = ThemeManager.HeaderBackground;
                }

                if (ct.ChoPhepTra)
                {
                    row.Cells["colSLTra"].Value = 0;
                    row.Cells["colTinhTrang"].Value = ct.TinhTrang;
                    row.Cells["colTienHoan"].Value = "0";
                }
                else
                {
                    KhoaDong(row);
                }
            }

            _dangNap = false;
        }

        private void KhoaDong(DataGridViewRow row)
        {
            row.Cells["colSLTra"] = new DataGridViewTextBoxCell { Value = GachNgang };
            row.Cells["colTinhTrang"] = new DataGridViewTextBoxCell { Value = GachNgang };
            row.Cells["colTienHoan"].Value = GachNgang;
            row.Cells["colSLTra"].ReadOnly = true;
            row.Cells["colTinhTrang"].ReadOnly = true;
            // "—" màu Outline, không khung (VeOSoLuong bỏ qua dòng này).
            row.Cells["colSLTra"].Style.ForeColor = ThemeManager.Outline;
            row.Cells["colSLTra"].Style.SelectionForeColor = ThemeManager.Outline;
        }

        private void CapNhatTong()
        {
            decimal tong = 0;
            if (_hoaDon != null)
                tong = _bll.TinhTongHoan(_hoaDon.ChiTiet);

            lblGiaTriTien.Text = tong.ToString("N0", VN) + " đ";
            lblGiaTriDiem.Text = _bll.TinhDiemThuHoi(_hoaDon, tong) + " điểm";
        }

        private void XoaHoaDon()
        {
            _hoaDon = null;
            if (dgvSanPham.IsCurrentCellInEditMode) dgvSanPham.CancelEdit();
            dgvSanPham.CurrentCell = null;
            dgvSanPham.Rows.Clear();
            lblThongTinHoaDon.Text = "";
            lblThongTinHoaDon.Visible = false;
            btnTraTatCa.Enabled = false;
            CapNhatTong();
        }

        private void LamLai()
        {
            txtSoHoaDon.Clear();
            txtLyDo.Clear();
            XoaHoaDon();
            txtSoHoaDon.Focus();
        }
    }
}
