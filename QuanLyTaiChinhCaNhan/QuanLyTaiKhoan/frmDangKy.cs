using System;
using System.Windows.Forms;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmDangKy : Form
    {
        public string TenDangNhap => txtTenDangNhap.Text.Trim();
        public string MatKhau => txtMatKhau.Text.Trim();
        public string HoTen => txtHoTen.Text.Trim();
        public string Email => txtEmail.Text.Trim();
        public string SoDienThoai => txtSoDienThoai.Text.Trim();
        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVu;

        public frmDangKy()
        {
            InitializeComponent();
            _dichVuNghiepVu = new DichVuNghiepVuTaiKhoan();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau) ||
                string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(SoDienThoai))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!LopXacThuc.IsValidEmail(Email))
            {
                MessageBox.Show("Email không hợp lệ! Định dạng: example@domain.com", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!LopXacThuc.IsValidPhone(SoDienThoai))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Định dạng: 0[6-9][0-9]{8,9}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {

                string message;
                bool success = _dichVuNghiepVu.DangKy(TenDangNhap, MatKhau, HoTen, Email, SoDienThoai, out message);

                if (success)
                {
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void rdoImgPass_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = false;
        }

        private void rdoImgPass_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;
        }
        private void rdoImgCFPass_MouseEnter(object sender, EventArgs e)
        {
            txtNhapLaiMatKhau.UseSystemPasswordChar = false;
        }

        private void rdoImgCFPass_MouseLeave(object sender, EventArgs e)
        {
            txtNhapLaiMatKhau.UseSystemPasswordChar = true;
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}