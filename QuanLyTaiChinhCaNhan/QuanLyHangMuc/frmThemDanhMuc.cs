// frmThemHangMuc.cs (Giữ nguyên tên lớp public partial)
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace QuanLyTaiChinh
{
    public partial class frmThemHangMuc : Form
    {
        // Ghi chú Refactoring: [Introduce Parameter Object] Dùng _nghiepVu thay cho string loai
        private readonly NghiepVuHangMuc _nghiepVu;
        private string _tenBieuTuong = string.Empty;
        public string TenHangMucMoi { get; private set; }
        public string TenBieuTuong => _tenBieuTuong;
        public frmThemHangMuc(NghiepVuHangMuc nghiepVu)
        {
            InitializeComponent();
            this._nghiepVu = nghiepVu;
            // Refactoring: [Replace Temp with Query] Lấy LoaiDangChon từ _nghiepVu
            this.Text = $"Thêm danh mục ({_nghiepVu.LoaiDangChon})";
            // Refactoring: [Delegate Method] Yêu cầu Nghiệp vụ tải icons và gán sự kiện
            _nghiepVu.LoadIconsToFlowLayout(flowLayoutPanelIcons, Pb_Click, _tenBieuTuong);
            if (flowLayoutPanelIcons.Controls.Count > 0)
            {
                Pb_Click(flowLayoutPanelIcons.Controls[0], EventArgs.Empty);
            }
            //Refactoring: [Clean Up Resource] Thêm sự kiện giải phóng tài nguyên
            this.FormClosing += frmThemHangMuc_FormClosing;
        }

        // Ghi chú Refactoring: [Introduce Parameter Object] Constructor sửa mới
        public frmThemHangMuc(NghiepVuHangMuc nghiepVu, string tenCu, string iconCu) : this(nghiepVu)
        {
            txtTen.Text = tenCu;
            _tenBieuTuong = iconCu;
            this.Text = "Sửa danh mục";
            // Refactoring: [Delegate Method] Yêu cầu Nghiệp vụ chọn và hiển thị icon cũ
            _nghiepVu.SelectIconAndPreview(_tenBieuTuong, pictureBoxPreview, flowLayoutPanelIcons);
        }
        // Logic UI: Xử lý click icon
        private void Pb_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            if (pb != null)
            {
                _tenBieuTuong = pb.Tag.ToString();
                //Refactoring: [Delegate Method] Gọi Nghiệp vụ xử lý việc đặt viền và tải ảnh preview
                _nghiepVu.SelectIconAndPreview(_tenBieuTuong, pictureBoxPreview, flowLayoutPanelIcons);
            }
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Refactoring: [Decompose Conditional] Logic Validation tại UI
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(TenBieuTuong))
            {
                MessageBox.Show("Vui lòng chọn biểu tượng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TenHangMucMoi = txtTen.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        // 🔴 Logic UI: Giải phóng tài nguyên ảnh (bắt buộc phải nằm trong Form)
        private void frmThemHangMuc_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ghi chú Refactoring: [Clean Up Resource]
            if (pictureBoxPreview.Image != null)
            {
                pictureBoxPreview.Image.Dispose();
            }
            foreach (PictureBox pb in flowLayoutPanelIcons.Controls)
            {
                if (pb.Image != null)
                {
                    pb.Image.Dispose();
                }
            }
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmThemHangMuc_Load(object sender, EventArgs e)
        {

        }
    }
}
