// Control VGrid
// Chức năng:
// - Lưới dữ liệu dùng chung của V-Pharma, tự áp style bằng ThemeManager.StyleGrid khi tạo.
// - Màu, viền, font (cell style cấp lưới) lấy từ ThemeManager nên không ghi vào Designer.
//   Định dạng riêng (Format, Alignment) đặt ở DefaultCellStyle của từng cột như bình thường.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Lưới V-Pharma: nền trắng, tiêu đề cột nền xám nhạt, chọn cả dòng, cột tự giãn.
    [ToolboxItem(true)]
    public class VGrid : DataGridView
    {
        private DataGridViewAutoSizeColumnsMode _cheDoGianCot = DataGridViewAutoSizeColumnsMode.Fill;
        private bool _choApCheDoGian;
        private bool _daHenGianCot;

        // Tạo lưới và áp style chung.
        // Chế độ giãn cột được hoãn tới lúc lưới hiện lần đầu: cột thêm trong Designer hoặc constructor
        // của form giữ đúng độ rộng đã đặt, rồi mới giãn theo tỷ lệ đó
        // (giống khi ThemeManager.ApplyForm bật Fill lúc form Load).
        public VGrid()
        {
            DoubleBuffered = true;
            ThemeManager.StyleGrid(this);
            base.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            _choApCheDoGian = true;
        }

        // Lưới hiện lần đầu (form Show hoặc chọn tab chứa lưới): hẹn bật chế độ giãn cột đã chọn.
        // - Không dùng OnCreateControl vì StyleGrid đã ép tạo handle ngay trong constructor, lúc chưa có cột.
        // - Phải có form chứa đang hiện: trong InitializeComponent, khi chuỗi panel chưa gắn vào form,
        //   lưới cũng báo Visible = true dù form chưa Show.
        // - Hẹn bằng BeginInvoke: form con hiện trước khi Load chạy, nên chờ Load (ThemeManager.ApplyForm)
        //   xong rồi mới giãn; lệnh hẹn vẫn chạy trước lần vẽ đầu tiên.
        protected override void OnVisibleChanged(System.EventArgs e)
        {
            base.OnVisibleChanged(e);
            Form form = FindForm();
            if (!_choApCheDoGian || _daHenGianCot || !Visible || form == null || !form.Visible) return;
            _daHenGianCot = true;
            BeginInvoke(new MethodInvoker(ApCheDoGianCot));
        }

        // Bật chế độ giãn cột đang chờ (chỉ một lần).
        private void ApCheDoGianCot()
        {
            if (IsDisposed || !_choApCheDoGian) return;
            _choApCheDoGian = false;
            base.AutoSizeColumnsMode = _cheDoGianCot;
        }

        // ===== Cột trạng thái (badge) và cột tiền (N0, canh phải) =====

        private string _cotTrangThai = "";
        private string _cotTien = "";
        private string[] _dsCotTrangThai = new string[0];
        private string[] _dsCotTien = new string[0];

        // Tên các cột trạng thái, cách nhau bằng dấu phẩy. Ô trong các cột này vẽ thành badge viên thuốc
        // màu theo nhóm trạng thái (ThemeManager.StyleStatusCell + VeBadgeTrongO).
        [Category("V-Pharma")]
        [Description("Tên cột trạng thái (Name hoặc DataPropertyName), cách nhau bằng dấu phẩy; ô hiện dạng badge.")]
        [DefaultValue("")]
        public string CotTrangThai
        {
            get { return _cotTrangThai; }
            set
            {
                _cotTrangThai = value ?? "";
                _dsCotTrangThai = TachDanhSach(_cotTrangThai);
                Invalidate();
            }
        }

        // Tên các cột tiền, cách nhau bằng dấu phẩy. Ô trong các cột này định dạng N0 và canh phải.
        [Category("V-Pharma")]
        [Description("Tên cột tiền (Name hoặc DataPropertyName), cách nhau bằng dấu phẩy; định dạng N0, canh phải.")]
        [DefaultValue("")]
        public string CotTien
        {
            get { return _cotTien; }
            set
            {
                _cotTien = value ?? "";
                _dsCotTien = TachDanhSach(_cotTien);
                Invalidate();
            }
        }

        private static string[] TachDanhSach(string s)
        {
            var ds = s.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < ds.Length; i++) ds[i] = ds[i].Trim();
            return ds;
        }

        // Cột có thuộc danh sách không (so theo Name hoặc DataPropertyName, không phân biệt hoa thường).
        private bool CotThuoc(int columnIndex, string[] ds)
        {
            if (ds.Length == 0 || columnIndex < 0 || columnIndex >= Columns.Count) return false;
            DataGridViewColumn cot = Columns[columnIndex];
            foreach (string ten in ds)
            {
                if (string.Equals(cot.Name, ten, System.StringComparison.OrdinalIgnoreCase)
                    || string.Equals(cot.DataPropertyName, ten, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Định dạng trước khi chuyển cho handler CellFormatting của form (form vẫn ghi đè được).
        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (CotThuoc(e.ColumnIndex, _dsCotTien))
                {
                    e.CellStyle.Format = "N0";
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (CotThuoc(e.ColumnIndex, _dsCotTrangThai)) ThemeManager.StyleStatusCell(e);
            }
            base.OnCellFormatting(e);
        }

        // Handler CellPainting của form chạy trước; nếu form chưa tự vẽ thì vẽ badge cho cột trạng thái.
        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            if (!e.Handled && e.RowIndex >= 0 && CotThuoc(e.ColumnIndex, _dsCotTrangThai))
                ThemeManager.VeBadgeTrongO(e);
        }

        // ===== Giá trị mặc định của lưới V-Pharma (do StyleGrid đặt); chỉ lưu vào Designer khi khác =====

        // Không cho thêm dòng trống ở cuối lưới.
        [DefaultValue(false)]
        public new bool AllowUserToAddRows
        {
            get { return base.AllowUserToAddRows; }
            set { base.AllowUserToAddRows = value; }
        }

        // Không cho kéo đổi chiều cao dòng.
        [DefaultValue(false)]
        public new bool AllowUserToResizeRows
        {
            get { return base.AllowUserToResizeRows; }
            set { base.AllowUserToResizeRows = value; }
        }

        // Cột tự giãn lấp đầy chiều ngang.
        [DefaultValue(DataGridViewAutoSizeColumnsMode.Fill)]
        public new DataGridViewAutoSizeColumnsMode AutoSizeColumnsMode
        {
            get { return _choApCheDoGian ? _cheDoGianCot : base.AutoSizeColumnsMode; }
            set
            {
                _cheDoGianCot = value;
                if (!_choApCheDoGian) base.AutoSizeColumnsMode = value;
            }
        }

        // Chiều cao tiêu đề cột 40px.
        [DefaultValue(40)]
        public new int ColumnHeadersHeight
        {
            get { return base.ColumnHeadersHeight; }
            set { base.ColumnHeadersHeight = value; }
        }

        // Không cho kéo đổi chiều cao tiêu đề cột.
        [DefaultValue(DataGridViewColumnHeadersHeightSizeMode.DisableResizing)]
        public new DataGridViewColumnHeadersHeightSizeMode ColumnHeadersHeightSizeMode
        {
            get { return base.ColumnHeadersHeightSizeMode; }
            set { base.ColumnHeadersHeightSizeMode = value; }
        }

        // Chỉ chọn một dòng.
        [DefaultValue(false)]
        public new bool MultiSelect
        {
            get { return base.MultiSelect; }
            set { base.MultiSelect = value; }
        }

        // Ẩn cột tiêu đề dòng bên trái.
        [DefaultValue(false)]
        public new bool RowHeadersVisible
        {
            get { return base.RowHeadersVisible; }
            set { base.RowHeadersVisible = value; }
        }

        // Bấm ô nào cũng chọn cả dòng.
        [DefaultValue(DataGridViewSelectionMode.FullRowSelect)]
        public new DataGridViewSelectionMode SelectionMode
        {
            get { return base.SelectionMode; }
            set { base.SelectionMode = value; }
        }

        // Màu nền vùng trống do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Color BackgroundColor
        {
            get { return base.BackgroundColor; }
            set { base.BackgroundColor = value; }
        }

        // Màu đường kẻ do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Color GridColor
        {
            get { return base.GridColor; }
            set { base.GridColor = value; }
        }

        // Viền ngoài do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = value; }
        }

        // Kiểu đường kẻ ô do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewCellBorderStyle CellBorderStyle
        {
            get { return base.CellBorderStyle; }
            set { base.CellBorderStyle = value; }
        }

        // Viền tiêu đề cột do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewHeaderBorderStyle ColumnHeadersBorderStyle
        {
            get { return base.ColumnHeadersBorderStyle; }
            set { base.ColumnHeadersBorderStyle = value; }
        }

        // Tắt style hệ thống cho tiêu đề cột (để dùng màu ThemeManager), không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool EnableHeadersVisualStyles
        {
            get { return base.EnableHeadersVisualStyles; }
            set { base.EnableHeadersVisualStyles = value; }
        }

        // Font và màu ô cấp lưới do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewCellStyle DefaultCellStyle
        {
            get { return base.DefaultCellStyle; }
            set { base.DefaultCellStyle = value; }
        }

        // Font và màu tiêu đề cột do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewCellStyle ColumnHeadersDefaultCellStyle
        {
            get { return base.ColumnHeadersDefaultCellStyle; }
            set { base.ColumnHeadersDefaultCellStyle = value; }
        }

        // Màu dòng xen kẽ do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewCellStyle AlternatingRowsDefaultCellStyle
        {
            get { return base.AlternatingRowsDefaultCellStyle; }
            set { base.AlternatingRowsDefaultCellStyle = value; }
        }
    }
}
