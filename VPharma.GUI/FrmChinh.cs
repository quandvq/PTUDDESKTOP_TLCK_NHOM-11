using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Form Bán hàng implement interface này để FrmChinh cảnh báo nếu còn đơn chưa thanh toán khi Đăng xuất
    public interface IFormCoDonChuaThanhToan
    {
        bool ConDonChuaThanhToan();
    }

    public partial class FrmChinh : Form
    {
        private readonly DashboardBLL _dashboardBLL = new DashboardBLL();
        private readonly NguoiDungHienTaiDTO _nguoiDung;
        private List<DoanhThuNgayDTO> _dsDoanhThu7Ngay = new List<DoanhThuNgayDTO>();
        private Form _formConDangMo = null;
        private Button _nutMenuDangChon = null;
        private bool _dangDangXuat = false;

        // Constructor mặc định dùng để chạy thử trực tiếp khi chưa ghép FrmDangNhap
        public FrmChinh() : this(new NguoiDungHienTaiDTO
        {
            MaNhanVien = 1,
            HoTen = "Trần Thị Thu Hà",
            MaVaiTro = 1,
            TenVaiTro = "Chủ nhà thuốc",
            TenDangNhap = "chunhathuoc"
        })
        {
        }

        // Constructor nhận thông tin nhân viên từ FrmDangNhap
        public FrmChinh(NguoiDungHienTaiDTO nguoiDung)
        {
            InitializeComponent();
            // Những việc Designer không lưu được: tắt tự sinh cột của lưới cảnh báo, hiện giờ hiện tại,
            // tên máy chủ thật và màu nền theo ThemeManager.
            dgvCanhBaoKho.AutoGenerateColumns = false;
            tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            tsslMayChu.Text = LayThongTinMayChu();
            Icon = LayIconUngDung();
            ApDungMauNen();
            _nguoiDung = nguoiDung;
        }

        // Constructor dùng sau khi đăng nhập: nhận nhân viên từ TaiKhoanBLL.NguoiDungHienTai
        public FrmChinh(NhanVienDTO nhanVien) : this(new NguoiDungHienTaiDTO
        {
            MaNhanVien = nhanVien.MaNhanVien,
            HoTen = nhanVien.HoTen,
            MaVaiTro = nhanVien.MaVaiTro,
            TenVaiTro = nhanVien.TenVaiTro,
            TenDangNhap = nhanVien.TenDangNhap
        })
        {
            _nhanVien = nhanVien;
        }

        // Nhân viên đầy đủ để truyền cho các form kế thừa ModuleFormBase
        private readonly NhanVienDTO _nhanVien;

        // Màu nền các vùng (Designer không ghi mã màu; lấy từ ThemeManager lúc chạy).
        private void ApDungMauNen()
        {
            BackColor = ThemeManager.PageBackground;
            ForeColor = ThemeManager.TextMain;
            pnlDesktop.BackColor = ThemeManager.PageBackground;
            pnlDashboard.BackColor = ThemeManager.PageBackground;
            tlpKpi.BackColor = ThemeManager.PageBackground;
            tlpBottom.BackColor = ThemeManager.PageBackground;
            pnlHeader.BackColor = ThemeManager.Surface;
            statusStrip.BackColor = ThemeManager.Surface;
            tsslKetNoi.ForeColor = ThemeManager.Success;
            tsslMayChu.ForeColor = ThemeManager.TextMuted;
            tsslThoiGian.ForeColor = ThemeManager.TextMuted;
            lblChartNote.ForeColor = ThemeManager.TextMuted;
        }

        // "Máy chủ: <DataSource> · <InitialCatalog>" lấy từ chuỗi kết nối VPharmaConn trong App.config.
        private static string LayThongTinMayChu()
        {
            try
            {
                var cauHinh = ConfigurationManager.ConnectionStrings["VPharmaConn"];
                if (cauHinh == null) return "Máy chủ: (chưa cấu hình)";
                var b = new SqlConnectionStringBuilder(cauHinh.ConnectionString);
                return "Máy chủ: " + b.DataSource + " · " + b.InitialCatalog;
            }
            catch (ArgumentException)
            {
                return "Máy chủ: (chuỗi kết nối không hợp lệ)";
            }
        }

        private bool LaChuNhaThuoc
        {
            get { return _nguoiDung.TenVaiTro == "Chủ nhà thuốc"; }
        }

        private NhanVienDTO NhanVienHienTai
        {
            get
            {
                return _nhanVien ?? new NhanVienDTO
                {
                    MaNhanVien = _nguoiDung.MaNhanVien,
                    HoTen = _nguoiDung.HoTen,
                    MaVaiTro = _nguoiDung.MaVaiTro,
                    TenVaiTro = _nguoiDung.TenVaiTro,
                    TenDangNhap = _nguoiDung.TenDangNhap
                };
            }
        }

        private void FrmChinh_Load(object sender, EventArgs e)
        {
            // Nạp quyền thực tế từ bảng PhanQuyen nếu chưa có sẵn
            if (_nguoiDung.DanhSachMaQuyen == null || _nguoiDung.DanhSachMaQuyen.Count == 0)
            {
                var kqQuyen = _dashboardBLL.LayQuyenTheoVaiTro(_nguoiDung.MaVaiTro);
                if (kqQuyen.Success && kqQuyen.Data != null)
                    _nguoiDung.DanhSachMaQuyen = kqQuyen.Data;
            }

            lblNguoiDung.Text = _nguoiDung.HoTen + " · " + _nguoiDung.TenVaiTro;
            ApDungPhanQuyen();

            if (_nguoiDung.CoQuyen("DASHBOARD"))
                HienThiDashboard();
            else
                MoChucNangTheoMa("BAN_HANG", btnMenuBanHang);
        }

        // ================= PHÂN QUYỀN MENU =================
        private void ApDungPhanQuyen()
        {
            foreach (Control ctrl in flpMenu.Controls)
            {
                var btn = ctrl as VMenuButton;
                if (btn == null || string.IsNullOrEmpty(btn.MaChucNang)) continue;

                bool duocPhep = _nguoiDung.CoQuyen(btn.MaChucNang);
                btn.Enabled = duocPhep;
                btn.Visible = duocPhep;
            }

            bool duocDoiMatKhau = _nguoiDung.CoQuyen("DOI_MAT_KHAU");
            btnDoiMatKhau.Enabled = duocDoiMatKhau;
            btnDoiMatKhau.Visible = duocDoiMatKhau;
        }

        // ================= DASHBOARD TỔNG QUAN =================
        private void TaiDuLieuDashboard()
        {
            var kqThongKe = _dashboardBLL.LayThongKeTongQuan();
            if (!kqThongKe.Success)
            {
                UiHelpers.ShowWarning(kqThongKe.Message);
                return;
            }

            DashboardThongKeDTO tk = kqThongKe.Data;
            cardDoanhThu.GiaTri = string.Format("{0:N0} đ", tk.DoanhThuHomNay);
            string dau = tk.PhanTramSoVoiHomQua >= 0 ? "+" : "";
            cardDoanhThu.ChuThich = string.Format("{0}{1:0}% so với hôm qua", dau, tk.PhanTramSoVoiHomQua);
            cardDoanhThu.MucChuThich = tk.PhanTramSoVoiHomQua >= 0 ? MucTrangThai.Tot : MucTrangThai.Loi;

            cardHoaDon.GiaTri = tk.SoHoaDonHomNay.ToString("N0");
            cardHoaDon.ChuThich = tk.SoKhachMoiHomNay + " khách mới";
            cardHoaDon.MucChuThich = MucTrangThai.ThongTin;

            cardSapHetHang.GiaTri = tk.SoSanPhamSapHetHang + " sản phẩm";
            cardSapHetHang.ChuThich = tk.SoSanPhamSapHetHang > 0
                ? "Dưới mức tối thiểu"
                : "Đủ tồn kho an toàn";
            cardSapHetHang.MucChuThich = tk.SoSanPhamSapHetHang > 0 ? MucTrangThai.ChuY : MucTrangThai.Tot;

            cardSapHetHan.GiaTri = tk.SoLoSapHetHan + " lô";
            cardSapHetHan.ChuThich = string.Format("≤ {0} ngày, {1} lô đã hết hạn", tk.NgayCanhBao, tk.SoLoDaHetHan);
            cardSapHetHan.MucChuThich = tk.SoLoDaHetHan > 0 ? MucTrangThai.Loi
                : tk.SoLoSapHetHan > 0 ? MucTrangThai.ChuY : MucTrangThai.Tot;

            var kqBieuDo = _dashboardBLL.LayDoanhThu7NgayGanNhat();
            if (kqBieuDo.Success)
            {
                _dsDoanhThu7Ngay = kqBieuDo.Data;
                pnlBieuDo.Invalidate();
            }
            else
            {
                UiHelpers.ShowWarning("Không tải được biểu đồ doanh thu: " + kqBieuDo.Message);
            }

            var kqCanhBao = _dashboardBLL.LayDanhSachCanhBaoKho();
            if (kqCanhBao.Success)
            {
                dgvCanhBaoKho.DataSource = kqCanhBao.Data;
            }
            else
            {
                UiHelpers.ShowWarning("Không tải được cảnh báo kho: " + kqCanhBao.Message);
            }
        }

        private void HienThiDashboard()
        {
            DongFormConHienTai();
            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            lblTieuDeTrang.Text = "Tổng quan";
            DanhDauMenuDangChon(btnMenuDashboard);
            TaiDuLieuDashboard();
        }

        // ================= MỞ FORM THEO MÃ CHỨC NĂNG =================
        // Một dòng cho mỗi mục menu: mã chức năng -> tiêu đề trên header + cách tạo form.
        // Thêm / đổi màn hình chỉ cần sửa bảng này.
        private sealed class MucMenu
        {
            public string TieuDe;
            public Func<Form> TaoForm;
        }

        private Dictionary<string, MucMenu> _bangMenu;

        private Dictionary<string, MucMenu> BangMenu
        {
            get
            {
                if (_bangMenu == null)
                {
                    _bangMenu = new Dictionary<string, MucMenu>
                    {
                        { "BAN_HANG",     new MucMenu { TieuDe = "Bán hàng",              TaoForm = () => new BanHang.FrmBanHang(_nguoiDung.MaNhanVien) } },
                        { "HOA_DON",      new MucMenu { TieuDe = "Tra cứu hóa đơn",       TaoForm = () => new BanHang.FrmHoaDon(_nguoiDung.MaNhanVien, LaChuNhaThuoc) } },
                        { "TRA_HANG",     new MucMenu { TieuDe = "Khách trả hàng",        TaoForm = () => new BanHang.FrmTraHang() } },
                        { "KHACH_HANG",   new MucMenu { TieuDe = "Quản lý khách hàng",    TaoForm = () => new KhachHang.FrmKhachHang() } },
                        { "NHAP_KHO",     new MucMenu { TieuDe = "Lập phiếu nhập kho",    TaoForm = () => new Kho.FrmNhapKho() } },
                        { "TON_KHO",      new MucMenu { TieuDe = "Tồn kho và cảnh báo",   TaoForm = () => new Kho.FrmTonKho() } },
                        { "XUAT_HUY",     new MucMenu { TieuDe = "Lập phiếu xuất hủy",    TaoForm = () => new Kho.FrmXuatHuy() } },
                        { "NHA_CUNG_CAP", new MucMenu { TieuDe = "Nhà cung cấp",          TaoForm = () => new Kho.FrmNhaCungCap() } },
                        { "SP_TRA_CUU",   new MucMenu { TieuDe = "Quản lý sản phẩm",      TaoForm = () => new SanPham.FrmSanPham() } },
                        { "DANH_MUC",     new MucMenu { TieuDe = "Quản lý danh mục",      TaoForm = () => new SanPham.FrmDanhMuc() } },
                        { "KM_XEM",       new MucMenu { TieuDe = "Khuyến mãi và voucher", TaoForm = () => new KhuyenMai.FrmKhuyenMai(LaChuNhaThuoc) } },
                        { "NHAN_VIEN",    new MucMenu { TieuDe = "Quản lý nhân viên",     TaoForm = () => new NhanVien.FrmNhanVien() } },
                        { "PHAN_QUYEN",   new MucMenu { TieuDe = "Phân quyền chức năng",  TaoForm = () => new HeThong.FrmPhanQuyen() } },
                        { "BAO_CAO",      new MucMenu { TieuDe = "Báo cáo thống kê",      TaoForm = () => new BaoCao.FrmBaoCao() } }
                    };
                }
                return _bangMenu;
            }
        }

        private void MoChucNangTheoMa(string maCode, Button nutMenu)
        {
            MucMenu muc;
            if (!BangMenu.TryGetValue(maCode, out muc)) return;
            MoFormCon(GanNguoiDung(muc.TaoForm()), muc.TieuDe, nutMenu);
        }

        // Form kế thừa ModuleFormBase nhận nhân viên đang đăng nhập (CurrentUser).
        private Form GanNguoiDung(Form frm)
        {
            var frmModule = frm as ModuleFormBase;
            if (frmModule != null)
                frmModule.SetRuntimeContext(NhanVienHienTai);
            return frm;
        }

        // Mở Tồn kho khi bấm vào cảnh báo trên Dashboard: chọn sẵn tab và lọc theo loại cảnh báo / tên sản phẩm.
        // Thẻ và bảng cảnh báo vẫn hiện với người không có quyền Tồn kho, nên phải kiểm tra quyền ở đây.
        private void MoTonKhoDaLoc(string loaiCanhBao, string tuKhoa)
        {
            if (!_nguoiDung.CoQuyen("TON_KHO"))
            {
                UiHelpers.ShowWarning("Bạn không có quyền xem Tồn kho và cảnh báo.");
                return;
            }

            MoFormCon(GanNguoiDung(new Kho.FrmTonKho(loaiCanhBao, tuKhoa)), BangMenu["TON_KHO"].TieuDe, btnMenuTonKho);
        }

        private void MoFormCon(Form frmCon, string tieuDe, Button nutMenu)
        {
            DongFormConHienTai();
            pnlDashboard.Visible = false;

            _formConDangMo = frmCon;
            frmCon.TopLevel = false;
            frmCon.FormBorderStyle = FormBorderStyle.None;
            frmCon.Dock = DockStyle.Fill;

            pnlDesktop.Controls.Add(frmCon);
            frmCon.BringToFront();
            frmCon.Show();

            lblTieuDeTrang.Text = tieuDe;
            if (nutMenu != null) DanhDauMenuDangChon(nutMenu);
        }

        private void DongFormConHienTai()
        {
            if (_formConDangMo != null)
            {
                pnlDesktop.Controls.Remove(_formConDangMo);
                _formConDangMo.Close();
                _formConDangMo.Dispose();
                _formConDangMo = null;
            }
        }

        private void DanhDauMenuDangChon(Button btnMoi)
        {
            var nutCu = _nutMenuDangChon as VMenuButton;
            if (nutCu != null) nutCu.Active = false;

            _nutMenuDangChon = btnMoi;
            var nutMoi = _nutMenuDangChon as VMenuButton;
            if (nutMoi != null) nutMoi.Active = true;
        }

        // ================= VẼ BIỂU ĐỒ & TÔ MÀU CẢNH BÁO =================
        // Cột doanh thu bo góc trên; cột hôm nay màu ChartToday, các ngày khác ChartNormal.
        private void PnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            if (_dsDoanhThu7Ngay == null || _dsDoanhThu7Ngay.Count == 0) return;

            Graphics g = e.Graphics;
            int w = pnlBieuDo.Width;
            int h = pnlBieuDo.Height;
            const int paddingBottom = 30;
            const int paddingTop = 16;
            int chieuCaoToiDa = Math.Max(10, h - paddingBottom - paddingTop);

            decimal maxVal = _dsDoanhThu7Ngay.Max(x => x.DoanhThu);
            if (maxVal <= 0) maxVal = 1;

            int soCot = _dsDoanhThu7Ngay.Count;
            int khoangRongMoiCot = Math.Max(1, w / soCot);
            int rongCot = Math.Max(6, Math.Min(36, khoangRongMoiCot - 16));
            int yDay = h - paddingBottom;

            using (var penDuongKe = new Pen(ThemeManager.Border))
            {
                g.DrawLine(penDuongKe, 0, yDay, w, yDay);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < soCot; i++)
            {
                var item = _dsDoanhThu7Ngay[i];
                bool homNay = item.Ngay.Date == DateTime.Today;
                int chieuCaoCot = (int)(item.DoanhThu / maxVal * chieuCaoToiDa);
                if (item.DoanhThu > 0 && chieuCaoCot < 6) chieuCaoCot = 6;

                int x = i * khoangRongMoiCot + (khoangRongMoiCot - rongCot) / 2;
                if (chieuCaoCot > 0)
                {
                    var cot = new Rectangle(x, yDay - chieuCaoCot, rongCot, chieuCaoCot);
                    using (GraphicsPath path = ThemeManager.TaoDuongBoGocTren(cot, 6))
                    using (var brush = new SolidBrush(homNay ? ThemeManager.ChartToday : ThemeManager.ChartNormal))
                    {
                        g.FillPath(brush, path);
                    }
                }

                var oChu = new Rectangle(i * khoangRongMoiCot, yDay + 6, khoangRongMoiCot, paddingBottom - 6);
                TextRenderer.DrawText(g, item.ThuHienThi, homNay ? ThemeManager.NoteBoldFont : ThemeManager.NoteFont, oChu,
                    homNay ? ThemeManager.Primary : ThemeManager.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.SingleLine);
            }
            g.SmoothingMode = SmoothingMode.Default;
        }

        // Đổi kích thước thì vẽ lại cả biểu đồ (Panel thường chỉ vẽ lại phần mới lộ ra).
        private void PnlBieuDo_Resize(object sender, EventArgs e)
        {
            pnlBieuDo.Invalidate();
        }

        // Mức badge của một dòng cảnh báo kho: 1 = đã hết hạn / hết hàng (Loi); 2, 3 = sắp hết hạn, dưới tối thiểu (ChuY).
        private static MucTrangThai LayMucCanhBao(CanhBaoKhoDTO item)
        {
            return item.MauCanhBao == TonKhoBLL.MAU_DO ? MucTrangThai.Loi : MucTrangThai.ChuY;
        }

        // Cột Cảnh báo vẽ thành badge viên thuốc.
        private void DgvCanhBaoKho_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvCanhBaoKho.Rows.Count) return;
            if (dgvCanhBaoKho.Columns[e.ColumnIndex].Name != "colCanhBao") return;

            var item = dgvCanhBaoKho.Rows[e.RowIndex].DataBoundItem as CanhBaoKhoDTO;
            if (item == null) return;
            ThemeManager.VeBadgeTrongO(e, LayMucCanhBao(item));
        }

        private void DgvCanhBaoKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoKho.Rows.Count) return;

            var item = dgvCanhBaoKho.Rows[e.RowIndex].DataBoundItem as CanhBaoKhoDTO;
            if (item == null) return;

            string colName = dgvCanhBaoKho.Columns[e.ColumnIndex].Name;
            if (colName == "colHanDung")
            {
                e.Value = item.HanSuDung.HasValue ? item.HanSuDung.Value.ToString("dd/MM/yyyy") : "—";
                e.FormattingApplied = true;
            }
            else if (colName == "colCanhBao")
            {
                // Nền viên thuốc vẽ trong DgvCanhBaoKho_CellPainting; ở đây chỉ đặt chữ cho đúng màu badge.
                var mau = ThemeManager.LayMauBadge(LayMucCanhBao(item));
                e.CellStyle.ForeColor = mau.Chu;
                e.CellStyle.SelectionForeColor = mau.Chu;
                e.CellStyle.Font = ThemeManager.StatusFont;
            }
        }

        // ================= BẤM VÀO CẢNH BÁO MỞ FrmTonKho ĐÃ LỌC =================
        private void CardSapHetHang_Click(object sender, EventArgs e)
        {
            MoTonKhoDaLoc("SAP_HET_HANG", null);
        }

        private void CardSapHetHan_Click(object sender, EventArgs e)
        {
            MoTonKhoDaLoc("SAP_HET_HAN", null);
        }

        private void DgvCanhBaoKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UiHelpers.CoDongHopLe(dgvCanhBaoKho, e.RowIndex)) return;

            var item = UiHelpers.SelectedItem<CanhBaoKhoDTO>(dgvCanhBaoKho);
            if (item == null) return;

            MoTonKhoDaLoc(item.LoaiCanhBao, item.TenSanPham);
        }

        // ================= SỰ KIỆN MENU, ĐỔI MẬT KHẨU & ĐĂNG XUẤT =================
        private void BtnMenuDashboard_Click(object sender, EventArgs e)
        {
            HienThiDashboard();
        }

        private void BtnMenuChucNang_Click(object sender, EventArgs e)
        {
            var btn = sender as VMenuButton;
            if (btn != null && !string.IsNullOrEmpty(btn.MaChucNang))
                MoChucNangTheoMa(btn.MaChucNang, btn);
        }

        // Icon cửa sổ: chữ "V" trắng trên ô bo góc màu Primary. Tạo một lần, dùng suốt phiên.
        private static Icon _iconUngDung;

        private static Icon LayIconUngDung()
        {
            if (_iconUngDung != null) return _iconUngDung;
            using (var bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.Transparent);
                    using (GraphicsPath o = ThemeManager.TaoDuongBoGoc(new Rectangle(0, 0, 31, 31), 7))
                    using (var nen = new SolidBrush(ThemeManager.Primary))
                        g.FillPath(nen, o);
                    using (var chu = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("V", chu, Brushes.White, new RectangleF(0, 1, 32, 32), sf);
                }
                _iconUngDung = System.Drawing.Icon.FromHandle(bmp.GetHicon());
            }
            return _iconUngDung;
        }

        // Menu đổi bề ngang (hiện/ẩn thanh cuộn dọc): các mục co theo để không sinh thanh cuộn ngang.
        private void FlpMenu_ClientSizeChanged(object sender, EventArgs e)
        {
            int rong = flpMenu.ClientSize.Width;
            if (rong <= 0) return;
            foreach (Control c in flpMenu.Controls) c.Width = rong;
        }

        // Viền dưới 1px màu Border của thanh tiêu đề.
        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ThemeManager.Border))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void BtnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // FrmDoiMatKhau tự lấy người dùng từ TaiKhoanBLL.NguoiDungHienTai
            using (var frm = new HeThong.FrmDoiMatKhau())
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);
            }
        }

        private bool KiemTraConDonChuaThanhToan()
        {
            var frmBanHang = _formConDangMo as IFormCoDonChuaThanhToan;
            return frmBanHang != null && frmBanHang.ConDonChuaThanhToan();
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "V-Pharma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            if (KiemTraConDonChuaThanhToan())
            {
                DialogResult canhBao = MessageBox.Show(
                    "Hiện vẫn còn đơn hàng đang lập chưa thanh toán!\nNếu đăng xuất ngay, dữ liệu đơn hiện tại sẽ bị mất.\n\nBạn vẫn muốn tiếp tục đăng xuất?",
                    "Cảnh báo đơn chưa thanh toán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (canhBao != DialogResult.Yes) return;
            }

            DongFormConHienTai();
            _dangDangXuat = true;
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void FrmChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_dangDangXuat && e.CloseReason == CloseReason.UserClosing && KiemTraConDonChuaThanhToan())
            {
                DialogResult rs = MessageBox.Show(
                    "Hiện còn đơn hàng chưa thanh toán. Bạn có chắc muốn thoát?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (rs != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            DongFormConHienTai();
        }

        private void TmrDongHo_Tick(object sender, EventArgs e)
        {
            tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }
    }
}