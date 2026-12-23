using System;
using System.Data;
using VPharma.DAL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.BLL.Kho
{
    public class NhaCungCapBLL
    {
        public const string TrangThaiDangHopTac = "Đang hợp tác";
        public const string TrangThaiNgungHopTac = "Ngừng hợp tác";

        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        // 1. Lấy danh sách NCC (có tìm kiếm)
        public DataTable GetAll(string tuKhoa = "")
        {
            return _dal.GetAll(tuKhoa);
        }

        // 2. Lấy lịch sử nhập hàng của 1 NCC
        public DataTable GetLichSuNhap(int maNCC)
        {
            return _dal.GetLichSuNhap(maNCC);
        }

        // 3. Kiểm tra NCC đã có phiếu nhập chưa
        public bool CoPhieuNhap(int maNCC)
        {
            return _dal.CoPhieuNhap(maNCC);
        }

        // 4. Thêm mới NCC
        public string Them(NhaCungCapDTO ncc)
        {
            string loi = Validate(ncc, 0);
            if (loi != null) return loi;

            if (string.IsNullOrWhiteSpace(ncc.TrangThai))
                ncc.TrangThai = TrangThaiDangHopTac;

            int rows = _dal.Insert(ncc);
            return rows > 0 ? null : "Thêm nhà cung cấp thất bại.";
        }

        // 5. Cập nhật thông tin NCC
        public string Sua(NhaCungCapDTO ncc)
        {
            if (ncc.MaNCC <= 0) return "Vui lòng chọn nhà cung cấp cần sửa.";

            string loi = Validate(ncc, ncc.MaNCC);
            if (loi != null) return loi;

            int rows = _dal.Update(ncc);
            return rows > 0 ? null : "Cập nhật nhà cung cấp thất bại.";
        }

        // 6. Nghiệp vụ xóa: đã có phiếu nhập thì chỉ 'Ngừng hợp tác', chưa có mới được xóa hẳn
        public string XoaHoacNgungHopTac(int maNCC, out bool daNgungHopTac)
        {
            daNgungHopTac = false;
            if (maNCC <= 0) return "Vui lòng chọn nhà cung cấp.";

            if (_dal.CoPhieuNhap(maNCC))
            {
                int rows = _dal.NgungHopTac(maNCC);
                if (rows > 0)
                {
                    daNgungHopTac = true;
                    return null;
                }
                return "Cập nhật trạng thái 'Ngừng hợp tác' thất bại.";
            }
            else
            {
                int rows = _dal.Delete(maNCC);
                return rows > 0 ? null : "Xóa nhà cung cấp thất bại.";
            }
        }

        // 7. Hàm dùng chung kiểm tra dữ liệu đầu vào (dùng cho cả Thêm và Sửa)
        private string Validate(NhaCungCapDTO ncc, int excludeMaNCC)
        {
            if (ncc == null) return "Dữ liệu nhà cung cấp không hợp lệ.";
            if (string.IsNullOrWhiteSpace(ncc.TenNCC)) return "Tên nhà cung cấp không được để trống.";
            if (string.IsNullOrWhiteSpace(ncc.SoDienThoai)) return "Số điện thoại không được để trống.";

            // Cắt khoảng trắng thừa và chuẩn hóa NULL cho các cột không bắt buộc
            ncc.TenNCC = ncc.TenNCC.Trim();
            ncc.SoDienThoai = ncc.SoDienThoai.Trim();
            ncc.MaSoThue = string.IsNullOrWhiteSpace(ncc.MaSoThue) ? null : ncc.MaSoThue.Trim();
            ncc.Email = string.IsNullOrWhiteSpace(ncc.Email) ? null : ncc.Email.Trim();
            ncc.DiaChi = string.IsNullOrWhiteSpace(ncc.DiaChi) ? null : ncc.DiaChi.Trim();

            if (_dal.IsTenNCCExists(ncc.TenNCC, excludeMaNCC))
                return "Tên nhà cung cấp đã tồn tại.";

            return null;
        }
    }
}