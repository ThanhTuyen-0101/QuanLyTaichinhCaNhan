using System;
using System.Data;

namespace QuanLyNganSach
{
    // LỚP NGHIỆP VỤ: Điều phối logic và giao tiếp với Kho lưu trữ
    public class DichVuNghiepVuNganSach
    {
        private readonly KhoLuuTruNganSach _khoLuuTru;
        private readonly int _maTaiKhoan;

        public DichVuNghiepVuNganSach(int maTaiKhoan)
        {
            _maTaiKhoan = maTaiKhoan;
            _khoLuuTru = new KhoLuuTruNganSach(_maTaiKhoan);
        }

        // Tải hạng mục cho ComboBox
        public DataTable TaiDanhSachHangMuc()
        {
            return _khoLuuTru.LayHangMuc();
        }

        // Tải danh sách ngân sách chính
        public DataTable TaiDanhSachNganSach()
        {
            DataTable dt = _khoLuuTru.LayNganSach();
            // Xử lý logic nghiệp vụ (chuyển đổi DBNull)
            foreach (DataRow row in dt.Rows)
            {
                if (row["TienDo"] == DBNull.Value)
                    row["TienDo"] = 0;
                else
                    row["TienDo"] = Convert.ToInt32(row["TienDo"]);
            }
            return dt;
        }

        // Tải chi tiết cho ngân sách Tổng Quát (logic merge phức tạp)
        public DataTable TaiChiTietNganSachTongQuat(DateTime batDau, DateTime ketThuc, decimal soTienNganSach)
        {
            DataTable dtGiaoDich = _khoLuuTru.LayChiTietGiaoDichTongQuat(batDau, ketThuc);
            DataTable dtTongChi = _khoLuuTru.LayTongChiTheoHangMucTongQuat(batDau, ketThuc, soTienNganSach);

            // Tạo DataTable kết quả (giống như trong Form cũ)
            DataTable dtKetQua = new DataTable();
            dtKetQua.Columns.Add("TenHangMuc", typeof(string));
            dtKetQua.Columns.Add("SoTienChi", typeof(decimal));
            dtKetQua.Columns.Add("TienDo", typeof(int));
            dtKetQua.Columns.Add("MaGiaoDich", typeof(int));
            dtKetQua.Columns.Add("NgayGiaoDich", typeof(DateTime));
            dtKetQua.Columns.Add("GhiChu", typeof(string));

            // Logic nghiệp vụ: Gộp dữ liệu từ 2 truy vấn
            foreach (DataRow rowGiaoDich in dtGiaoDich.Rows)
            {
                string tenHangMuc = rowGiaoDich["TenHangMuc"].ToString();
                DataRow newRow = dtKetQua.NewRow();
                newRow["TenHangMuc"] = tenHangMuc;
                newRow["SoTienChi"] = rowGiaoDich["SoTienChi"];
                newRow["MaGiaoDich"] = rowGiaoDich["MaGiaoDich"];
                newRow["NgayGiaoDich"] = rowGiaoDich["NgayGiaoDich"];
                newRow["GhiChu"] = rowGiaoDich["GhiChu"];

                foreach (DataRow rowTongChi in dtTongChi.Rows)
                {
                    if (rowTongChi["TenHangMuc"].ToString() == tenHangMuc)
                    {
                        newRow["TienDo"] = Convert.ToInt32(rowTongChi["TienDo"]);
                        break;
                    }
                }
                dtKetQua.Rows.Add(newRow);
            }
            return dtKetQua;
        }

        // Logic nghiệp vụ: Kiểm tra trùng lặp
        private bool KiemTraTrungLap(ComboBoxItem selectedItem, DateTime batDau, DateTime ketThuc, int? maNganSach, out string message)
        {
            string maHangMuc = selectedItem.IsTongQuat ? null : selectedItem.Value;
            int count = _khoLuuTru.KiemTraTrungLap(maHangMuc, batDau, ketThuc, maNganSach);

            if (count > 0)
            {
                message = selectedItem.IsTongQuat
                    ? "Đã tồn tại ngân sách trong khoảng thời gian này! Không thể thêm/sửa ngân sách Tổng Quát."
                    : $"Đã tồn tại ngân sách Tổng Quát hoặc ngân sách cho hạng mục {selectedItem.DisplayText} trong khoảng thời gian này!";
                return true;
            }
            message = string.Empty;
            return false;
        }

        // Logic nghiệp vụ: Thêm
        public bool ThemNganSach(ComboBoxItem selectedItem, decimal soTien, DateTime batDau, DateTime ketThuc, out string message)
        {
            if (KiemTraTrungLap(selectedItem, batDau, ketThuc, null, out message))
            {
                return false;
            }

            string maHangMuc = selectedItem.IsTongQuat ? null : selectedItem.Value;
            string loaiNganSach = selectedItem.IsTongQuat ? "TongQuat" : "HangMuc";

            _khoLuuTru.ThemNganSach(maHangMuc, soTien, loaiNganSach, batDau, ketThuc);
            message = "Thêm ngân sách thành công!";
            return true;
        }

        // Logic nghiệp vụ: Sửa
        public bool SuaNganSach(int maNganSach, ComboBoxItem selectedItem, decimal soTien, DateTime batDau, DateTime ketThuc, out string message)
        {
            if (KiemTraTrungLap(selectedItem, batDau, ketThuc, maNganSach, out message))
            {
                return false;
            }

            string maHangMuc = selectedItem.IsTongQuat ? null : selectedItem.Value;
            string loaiNganSach = selectedItem.IsTongQuat ? "TongQuat" : "HangMuc";

            _khoLuuTru.SuaNganSach(maNganSach, maHangMuc, soTien, loaiNganSach, batDau, ketThuc);
            message = "Sửa ngân sách thành công!";
            return true;
        }

        // Logic nghiệp vụ: Xóa
        public bool XoaNganSach(int maNganSach, out string message)
        {
            try
            {
                _khoLuuTru.XoaNganSach(maNganSach);
                message = "Xóa ngân sách thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Lỗi khi xóa ngân sách: {ex.Message}";
                return false;
            }
        }
    }
}