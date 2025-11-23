// frmQuanLyHangMuc.cs (Giữ nguyên tên lớp public partial)
using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace QuanLyTaiChinh
{

    public partial class frmQuanLyHangMuc : Form
    {// Ghi chú Refactoring: [Replace Temp with Query] Thay thế các biến tạm _maTaiKhoan, loaiDangChon
        private readonly NghiepVuHangMuc _nghiepVu;
        private readonly DatabaseHelper _dbHelper;

        public frmQuanLyHangMuc(int maTaiKhoan)
        {
            InitializeComponent();
            // Ghi chú Refactoring: [Extract Class] Khởi tạo NghiepVuHangMuc
            _nghiepVu = new NghiepVuHangMuc(maTaiKhoan);

            // Ghi chú Refactoring: [Remove Unused Field] Loại bỏ _dbHelper không dùng

            listBoxHangMuc.DrawItem += listBoxHangMuc_DrawItem;
            LoadHangMuc();
        }
        // Ghi chú Refactoring: [Move Method] Logic tải dữ liệu và try-catch đã chuyển vào lớp nghiệp vụ

        // Ghi chú Refactoring: [Move Method] Logic tải dữ liệu đã chuyển sang _nghiepVu
        private void LoadHangMuc()
        {
            listBoxHangMuc.Items.Clear();
            string error;
            List<HangMuc> HangMucs = _nghiepVu.LoadHangMuc(out error);
            if (string.IsNullOrWhiteSpace(error) == false)
            {
                MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (var hm in HangMucs)
            {
                listBoxHangMuc.Items.Add(hm);
            }
        }

        // Ghi chú Refactoring: [Move Method] Logic chuyển loại nằm trong Presenter

        private void btnQuanLyThu_Click(object sender, EventArgs e)
        {
            _nghiepVu.ChuyenLoaiVaTaiDuLieu("Thu");
            LoadHangMuc();
        }

        private void btnQuanLyChi_Click(object sender, EventArgs e)
        {
            _nghiepVu.ChuyenLoaiVaTaiDuLieu("Chi");
            LoadHangMuc();
        }
        // Ghi chú Refactoring: [Introduce Parameter Object] Truyền NghiepVuHangMuc
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (frmThemHangMuc frm = new frmThemHangMuc(_nghiepVu))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string message;
                    bool success = _nghiepVu.XuLyThemHangMuc(frm.TenHangMucMoi, frm.TenBieuTuong, out message);
                    HienThiKetQua(success, message);
                }
            }
        }
        // Ghi chú Refactoring: [Move Method] Chỉ gọi hàm và xử lý kết quả UI
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listBoxHangMuc.SelectedItem is HangMuc hm)
            {
                using (frmThemHangMuc frm = new frmThemHangMuc(_nghiepVu, hm.TenHangMuc, hm.BieuTuong))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string message;
                        bool success = _nghiepVu.XuLyCapNhatHangMuc(hm, frm.TenHangMucMoi, frm.TenBieuTuong, out message);
                        HienThiKetQua(success, message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn danh mục để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listBoxHangMuc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var hm = listBoxHangMuc.SelectedItem as HangMuc;
                string message;
                bool success = _nghiepVu.XuLyXoaHangMuc(hm, out message);
                HienThiKetQua(success, message);
            }

        }
        /// Ghi chú Refactoring: [Extract Method] Tách logic hiển thị MessageBox
        private void HienThiKetQua(bool success, string message)
        {
            if (success)
            {
                LoadHangMuc();
                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔴 Logic UI: Vẽ tùy chỉnh (Delegation)
        private void listBoxHangMuc_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            e.DrawFocusRectangle();

            HangMuc hm = listBoxHangMuc.Items[e.Index] as HangMuc;
            if (hm == null) return;

            // Refactoring: [Delegate Method] Gọi lớp Nghiệp vụ để vẽ Icon
            _nghiepVu.DrawItemIcon(e.Graphics, e.Bounds, hm.BieuTuong);

            using (Brush brush = new SolidBrush(e.ForeColor))
            {
                float textY = e.Bounds.Top + (e.Bounds.Height - e.Font.Height) / 2;
                e.Graphics.DrawString(hm.TenHangMuc, e.Font, brush, e.Bounds.Left + 40, textY);
            }
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmQuanLyHangMuc_Load(object sender, EventArgs e)
        {

        }
    }
}