// Component VGoiYTimKiem
// Chức năng:
// - Gắn vào một TextBox (thuộc tính HopNhap): gõ từ SoKyTuToiThieu ký tự, sau DoTreMs ms không gõ thêm thì
//   gọi sự kiện TimGoiY để form nạp kết quả, rồi hiện danh sách gợi ý ngay dưới ô nhập.
// - Mỗi dòng: tên (đậm) + nhãn tùy chọn (ví dụ "Kê đơn"), dòng mô tả nhỏ, giá trị bên phải.
// - Bàn phím: form gọi XuLyPhim(e) đầu tiên trong KeyDown của ô nhập. ↑/↓ chọn, Enter chọn dòng đang sáng,
//   Esc đóng. Nếu chữ vừa đổi mà danh sách chưa kịp cập nhật (ví dụ quét mã vạch rồi Enter ngay),
//   Enter không chọn gợi ý cũ mà trả false để form xử lý như bình thường.
// - Không gọi DAL/BLL, không làm gì lúc thiết kế: an toàn khi mở bằng View Designer.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Một dòng trong danh sách gợi ý.
    public class VGoiYMuc
    {
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public string GiaTri { get; set; }
        // Nhãn viên thuốc sau tên (màu Chú ý), để trống nếu không cần.
        public string Nhan { get; set; }
        // Dữ liệu riêng của form (ví dụ mã sản phẩm).
        public object Tag { get; set; }

        public override string ToString()
        {
            return Ten;
        }
    }

    public class VGoiYTimEventArgs : EventArgs
    {
        public VGoiYTimEventArgs(string tuKhoa)
        {
            TuKhoa = tuKhoa;
            KetQua = new List<VGoiYMuc>();
        }

        public string TuKhoa { get; private set; }
        // Form điền kết quả vào đây; rỗng thì danh sách đóng lại.
        public IList<VGoiYMuc> KetQua { get; set; }
    }

    public class VGoiYChonEventArgs : EventArgs
    {
        public VGoiYChonEventArgs(VGoiYMuc muc)
        {
            Muc = muc;
        }

        public VGoiYMuc Muc { get; private set; }
    }

    [ToolboxItem(true)]
    [DefaultEvent("TimGoiY")]
    public class VGoiYTimKiem : Component
    {
        private const int CaoDong = 44;      // chiều cao một dòng ở 100% DPI
        private const int LeNgang = 12;

        private readonly Timer _hen = new Timer();
        private TextBox _hopNhap;
        private Control _neo;                // khung để canh danh sách (VInputPanel chứa ô nhập, nếu có)
        private Form _form;
        private Panel _khung;                // viền 1px màu Border bao quanh danh sách
        private ListBox _ds;
        private bool _chuDaDoi;              // chữ đã đổi sau lần nạp gợi ý gần nhất
        private int _soKyTuToiThieu = 2;
        private int _soDongHien = 8;

        public VGoiYTimKiem()
        {
            _hen.Interval = 250;
            _hen.Tick += Hen_Tick;
        }

        public VGoiYTimKiem(IContainer container) : this()
        {
            if (container != null) container.Add(this);
        }

        [Category("V-Pharma")]
        [Description("Ô nhập cần hiện gợi ý.")]
        [DefaultValue(null)]
        public TextBox HopNhap
        {
            get { return _hopNhap; }
            set
            {
                if (_hopNhap == value) return;
                if (_hopNhap != null)
                {
                    _hopNhap.TextChanged -= HopNhap_TextChanged;
                    _hopNhap.LostFocus -= HopNhap_LostFocus;
                    _hopNhap.Disposed -= HopNhap_Disposed;
                }
                Dong();
                _hopNhap = value;
                if (_hopNhap != null)
                {
                    _hopNhap.TextChanged += HopNhap_TextChanged;
                    _hopNhap.LostFocus += HopNhap_LostFocus;
                    _hopNhap.Disposed += HopNhap_Disposed;
                }
            }
        }

        [Category("V-Pharma")]
        [Description("Số ký tự tối thiểu trước khi hiện gợi ý.")]
        [DefaultValue(2)]
        public int SoKyTuToiThieu
        {
            get { return _soKyTuToiThieu; }
            set { _soKyTuToiThieu = Math.Max(1, value); }
        }

        [Category("V-Pharma")]
        [Description("Thời gian chờ (ms) sau lần gõ cuối trước khi tìm.")]
        [DefaultValue(250)]
        public int DoTreMs
        {
            get { return _hen.Interval; }
            set { _hen.Interval = Math.Max(50, value); }
        }

        [Category("V-Pharma")]
        [Description("Số dòng hiện tối đa; nhiều hơn thì danh sách cuộn.")]
        [DefaultValue(8)]
        public int SoDongHien
        {
            get { return _soDongHien; }
            set { _soDongHien = Math.Max(1, value); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DangMo
        {
            get { return _khung != null && _khung.Visible; }
        }

        [Category("V-Pharma")]
        [Description("Cần nạp gợi ý cho từ khóa: điền e.KetQua.")]
        public event EventHandler<VGoiYTimEventArgs> TimGoiY;

        [Category("V-Pharma")]
        [Description("Người dùng chọn một dòng gợi ý (Enter hoặc bấm chuột).")]
        public event EventHandler<VGoiYChonEventArgs> DaChon;

        // Gọi đầu tiên trong KeyDown của ô nhập. Trả true nếu phím đã được danh sách gợi ý xử lý.
        public bool XuLyPhim(KeyEventArgs e)
        {
            if (!DangMo) return false;

            switch (e.KeyCode)
            {
                case Keys.Down:
                    DoiDong(+1);
                    break;
                case Keys.Up:
                    DoiDong(-1);
                    break;
                case Keys.PageDown:
                    DoiDong(+_soDongHien);
                    break;
                case Keys.PageUp:
                    DoiDong(-_soDongHien);
                    break;
                case Keys.Escape:
                    Dong();
                    break;
                case Keys.Enter:
                    if (_chuDaDoi || _ds.SelectedIndex < 0)
                    {
                        // Gợi ý đang hiện là của chữ cũ: để form xử lý Enter như khi không có gợi ý.
                        Dong();
                        return false;
                    }
                    ChonDongDangSang();
                    break;
                default:
                    return false;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            return true;
        }

        public void Dong()
        {
            _hen.Stop();
            if (_khung != null) _khung.Visible = false;
        }

        // ===== Gõ chữ / hẹn giờ =====
        private void HopNhap_TextChanged(object sender, EventArgs e)
        {
            if (DesignMode) return;

            _hen.Stop();
            if (_hopNhap.Text.Trim().Length < _soKyTuToiThieu)
            {
                Dong();
                return;
            }
            _chuDaDoi = true;
            _hen.Start();
        }

        private void Hen_Tick(object sender, EventArgs e)
        {
            _hen.Stop();
            if (_hopNhap == null || _hopNhap.IsDisposed || !_hopNhap.Focused) return;

            var thamSo = new VGoiYTimEventArgs(_hopNhap.Text.Trim());
            var xuLy = TimGoiY;
            if (xuLy != null) xuLy(this, thamSo);

            _chuDaDoi = false;
            if (thamSo.KetQua == null || thamSo.KetQua.Count == 0)
            {
                Dong();
                return;
            }
            HienThi(thamSo.KetQua);
        }

        private void HopNhap_LostFocus(object sender, EventArgs e)
        {
            // Bấm chuột vào danh sách thì danh sách nhận focus trước khi chọn: chưa đóng ở đây.
            if (_hopNhap == null || !_hopNhap.IsHandleCreated) return;
            _hopNhap.BeginInvoke((MethodInvoker)delegate
            {
                if (_ds == null || !_ds.Focused) Dong();
            });
        }

        private void HopNhap_Disposed(object sender, EventArgs e)
        {
            HopNhap = null;
        }

        // ===== Hiện danh sách =====
        private void HienThi(IList<VGoiYMuc> ketQua)
        {
            Form form = _hopNhap.FindForm();
            if (form == null) return;
            if (_khung == null || _form != form) TaoDanhSach(form);

            _neo = _hopNhap.Parent is VInputPanel ? _hopNhap.Parent : (Control)_hopNhap;
            int caoDong = _ds.LogicalToDeviceUnits(CaoDong);
            _ds.ItemHeight = caoDong;

            _ds.BeginUpdate();
            _ds.Items.Clear();
            foreach (var muc in ketQua) _ds.Items.Add(muc);
            _ds.SelectedIndex = 0;
            _ds.EndUpdate();

            Point viTri = _form.PointToClient(_neo.PointToScreen(new Point(0, _neo.Height + 2)));
            int cao = Math.Min(ketQua.Count, _soDongHien) * caoDong + 2;
            cao = Math.Max(caoDong + 2, Math.Min(cao, _form.ClientSize.Height - viTri.Y - 4));
            _khung.Bounds = new Rectangle(viTri.X, viTri.Y, _neo.Width, cao);
            _khung.Visible = true;
            _khung.BringToFront();
        }

        private void TaoDanhSach(Form form)
        {
            HuyDanhSach();
            _form = form;

            _ds = new ListBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                DrawMode = DrawMode.OwnerDrawFixed,
                IntegralHeight = false,
                TabStop = false,
                BackColor = ThemeManager.Surface,
                Font = ThemeManager.BodyFont
            };
            _ds.DrawItem += Ds_DrawItem;
            _ds.MouseMove += Ds_MouseMove;
            _ds.MouseClick += Ds_MouseClick;

            _khung = new Panel
            {
                Visible = false,
                BackColor = ThemeManager.Border,
                Padding = new Padding(1)
            };
            _khung.Controls.Add(_ds);
            _form.Controls.Add(_khung);

            // Đổi kích thước form thì vị trí danh sách không còn đúng: đóng lại.
            _form.Resize += Form_Resize;
        }

        private void HuyDanhSach()
        {
            if (_form != null) _form.Resize -= Form_Resize;
            if (_khung != null)
            {
                if (_khung.Parent != null) _khung.Parent.Controls.Remove(_khung);
                _khung.Dispose();
            }
            _khung = null;
            _ds = null;
            _form = null;
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            Dong();
        }

        private void DoiDong(int buoc)
        {
            if (_ds.Items.Count == 0) return;
            int i = _ds.SelectedIndex + buoc;
            _ds.SelectedIndex = Math.Max(0, Math.Min(_ds.Items.Count - 1, i));
        }

        private void ChonDongDangSang()
        {
            var muc = _ds.SelectedItem as VGoiYMuc;
            Dong();
            if (_hopNhap != null && !_hopNhap.IsDisposed) _hopNhap.Focus();
            if (muc == null) return;

            var xuLy = DaChon;
            if (xuLy != null) xuLy(this, new VGoiYChonEventArgs(muc));
        }

        private void Ds_MouseMove(object sender, MouseEventArgs e)
        {
            int i = _ds.IndexFromPoint(e.Location);
            if (i >= 0 && i != _ds.SelectedIndex) _ds.SelectedIndex = i;
        }

        private void Ds_MouseClick(object sender, MouseEventArgs e)
        {
            int i = _ds.IndexFromPoint(e.Location);
            if (i < 0) return;
            _ds.SelectedIndex = i;
            ChonDongDangSang();
        }

        // ===== Vẽ một dòng =====
        private void Ds_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var muc = _ds.Items[e.Index] as VGoiYMuc;
            if (muc == null) return;

            Graphics g = e.Graphics;
            Rectangle r = e.Bounds;
            bool dangSang = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var nen = new SolidBrush(dangSang ? ThemeManager.MenuActiveBackground : ThemeManager.Surface))
                g.FillRectangle(nen, r);
            using (var vien = new Pen(ThemeManager.Border))
                g.DrawLine(vien, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);

            int le = _ds.LogicalToDeviceUnits(LeNgang);
            int nuaCao = r.Height / 2;
            var dongTren = new Rectangle(r.Left + le, r.Top + 2, r.Width - 2 * le, nuaCao);
            var dongDuoi = new Rectangle(r.Left + le, r.Top + nuaCao, r.Width - 2 * le, nuaCao - 2);

            // Giá trị bên phải.
            int rongGia = 0;
            if (!string.IsNullOrEmpty(muc.GiaTri))
            {
                rongGia = TextRenderer.MeasureText(g, muc.GiaTri, ThemeManager.BodyBoldFont).Width;
                TextRenderer.DrawText(g, muc.GiaTri, ThemeManager.BodyBoldFont, dongTren, ThemeManager.Primary,
                    TextFormatFlags.Right | TextFormatFlags.Bottom | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                rongGia += le;
            }

            // Nhãn viên thuốc sau tên.
            int rongNhan = 0;
            Size coNhan = Size.Empty;
            if (!string.IsNullOrEmpty(muc.Nhan))
            {
                coNhan = TextRenderer.MeasureText(g, muc.Nhan, ThemeManager.StatusFont, Size.Empty, TextFormatFlags.NoPadding);
                rongNhan = coNhan.Width + _ds.LogicalToDeviceUnits(16) + _ds.LogicalToDeviceUnits(8);
            }

            // Tên: rút gọn bằng "…" nếu dài.
            int rongTenToiDa = Math.Max(0, dongTren.Width - rongGia - rongNhan);
            var vungTen = new Rectangle(dongTren.Left, dongTren.Top, rongTenToiDa, dongTren.Height);
            var mauTen = dangSang ? ThemeManager.MenuActiveText : ThemeManager.TextMain;
            const TextFormatFlags coTen = TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.SingleLine
                                          | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, muc.Ten, ThemeManager.BodyBoldFont, vungTen, mauTen, coTen);

            if (rongNhan > 0)
            {
                int rongTen = Math.Min(rongTenToiDa,
                    TextRenderer.MeasureText(g, muc.Ten, ThemeManager.BodyBoldFont, Size.Empty, TextFormatFlags.NoPadding).Width);
                int padNgang = _ds.LogicalToDeviceUnits(8);
                int cao = coNhan.Height + _ds.LogicalToDeviceUnits(4);
                var vienNhan = new Rectangle(vungTen.Left + rongTen + padNgang, dongTren.Bottom - cao - 1,
                                             coNhan.Width + 2 * padNgang, cao);
                var mau = ThemeManager.LayMauBadge(MucTrangThai.ChuY);
                using (var nen = new SolidBrush(mau.Nen))
                {
                    var cu = g.SmoothingMode;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    int d = vienNhan.Height;
                    using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        path.AddArc(vienNhan.Left, vienNhan.Top, d, d, 90, 180);
                        path.AddArc(vienNhan.Right - d, vienNhan.Top, d, d, 270, 180);
                        path.CloseFigure();
                        g.FillPath(nen, path);
                    }
                    g.SmoothingMode = cu;
                }
                TextRenderer.DrawText(g, muc.Nhan, ThemeManager.StatusFont, vienNhan, mau.Chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }

            // Dòng mô tả.
            if (!string.IsNullOrEmpty(muc.MoTa))
                TextRenderer.DrawText(g, muc.MoTa, ThemeManager.CaptionFont, dongDuoi, ThemeManager.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                HopNhap = null;
                _hen.Dispose();
                HuyDanhSach();
            }
            base.Dispose(disposing);
        }
    }
}
