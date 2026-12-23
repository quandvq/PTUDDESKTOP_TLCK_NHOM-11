// Control VTitle
// Chức năng:
// - Nhãn tiêu đề dùng chung của V-Pharma, tự áp font và màu theo Level bằng ThemeManager.
// - Font và màu không ghi vào Designer; Designer chỉ lưu Level, vị trí, chữ.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Cấp tiêu đề: tiêu đề trang, tiêu đề mục, chú thích nhỏ.
    public enum VTitleLevel
    {
        PageTitle,
        SectionTitle,
        Caption
    }

    // Nhãn tiêu đề V-Pharma: chọn cấp ở thuộc tính Level trong cửa sổ Properties.
    [ToolboxItem(true)]
    public class VTitle : Label
    {
        private VTitleLevel _level = VTitleLevel.PageTitle;

        // Tạo nhãn tiêu đề trang, tự co theo chữ.
        public VTitle()
        {
            AutoSize = true;
            ApDungLevel();
        }

        // Cấp tiêu đề; đổi cấp thì áp lại font và màu tương ứng.
        [Category("V-Pharma")]
        [Description("Cấp tiêu đề: PageTitle, SectionTitle, Caption.")]
        [DefaultValue(VTitleLevel.PageTitle)]
        public VTitleLevel Level
        {
            get { return _level; }
            set
            {
                _level = value;
                ApDungLevel();
            }
        }

        // Tự co theo chữ là mặc định của tiêu đề.
        [DefaultValue(true)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }

        // Font do Level quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        // Màu chữ do Level quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }

        // Gọi hàm style của ThemeManager theo cấp hiện tại.
        private void ApDungLevel()
        {
            if (_level == VTitleLevel.SectionTitle) ThemeManager.StyleSectionTitle(this);
            else if (_level == VTitleLevel.Caption) ThemeManager.StyleCaption(this);
            else ThemeManager.StylePageTitle(this);
        }
    }
}
