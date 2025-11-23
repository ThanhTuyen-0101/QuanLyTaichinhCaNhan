using System;
using System.Windows.Forms;
namespace QuanLyTaiChinhCaNhan
{
    public partial class frmDoiMatKhau : Form
    {
        private int _maTaiKhoan;
        public string NewPassword { get; private set; }

        // Thêm lớp nghiệp vụ
        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVu;

        public frmDoiMatKhau(int maTaiKhoan, string currentPassword)
        {
            InitializeComponent();
            _maTaiKhoan = maTaiKhoan;
            _dichVuNghiepVu = new DichVuNghiepVuTaiKhoan();

            // Lấy mật khẩu cũ từ tham số, không cần lưu trữ
            txtMatKhauCu.Text = currentPassword;
        }

        private void rdoImgPass_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhauCu.UseSystemPasswordChar = false;
        }

        private void rdoImgPass_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhauCu.UseSystemPasswordChar = true;
        }
        private void rdoImgPassMoi_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = false;
        }
        private void rdoImgPassMoi_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = true;
        }
        private void rdoImgNhapLaiPassMoi_MouseEnter(object sender, EventArgs e)
        {
            txtNhapLaiMatKhauMoi.UseSystemPasswordChar = false;
        }
        private void rdoImgNhapLaiPassMoi_MouseLeave(object sender, EventArgs e)
        {
            txtNhapLaiMatKhauMoi.UseSystemPasswordChar = true;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string matKhauCu = txtMatKhauCu.Text;
            string matKhauMoi = txtMatKhauMoi.Text;
            string nhapLaiMatKhauMoi = txtNhapLaiMatKhauMoi.Text;

            if (string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(nhapLaiMatKhauMoi))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string message;
                bool success = _dichVuNghiepVu.DoiMatKhau(_maTaiKhoan, matKhauCu, matKhauMoi, nhapLaiMatKhauMoi, out message);

                if (success)
                {
                    NewPassword = matKhauMoi;
                    this.DialogResult = DialogResult.OK;
                    MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmDoiMatKhau_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (r == DialogResult.No) e.Cancel = true;
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}