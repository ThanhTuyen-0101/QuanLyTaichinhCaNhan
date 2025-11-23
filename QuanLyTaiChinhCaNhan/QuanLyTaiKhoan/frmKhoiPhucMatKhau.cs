using System;
using System.Windows.Forms;
using System.Drawing;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmKhoiPhucMatKhau : Form
    {
        private int currentStep = 1;
        private string otpCode;
        private string emailOrPhone;

        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVu;

        public frmKhoiPhucMatKhau()
        {
            InitializeComponent();
            _dichVuNghiepVu = new DichVuNghiepVuTaiKhoan();
            ShowStep(currentStep);
        }

        private void ShowStep(int step)
        {
            currentStep = step;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel1.Location = new Point(79, 87);
            panel2.Location = new Point(79, 87);
            panel3.Location = new Point(79, 87);
            switch (step)
            {
                case 1: panel1.Visible = true; break;
                case 2: panel2.Visible = true; break;
                case 3: panel3.Visible = true; break;
            }
        }

        private void btnXacNhan1_Click(object sender, EventArgs e)
        {
            emailOrPhone = txtEmailPhone.Text.Trim();

            if (LopXacThuc.IsValidEmailOrPhone(emailOrPhone))
            {
                try
                {

                    bool success;
                    string message = _dichVuNghiepVu.GuiMaKhoiPhuc(emailOrPhone, out success);

                    if (success)
                    {
                        // Lấy OTP giả lập (chỉ 6 ký tự cuối)
                        otpCode = message.Substring(message.Length - 6);
                        MessageBox.Show(message, "Thông báo");
                        ShowStep(2);
                    }
                    else
                    {
                        MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xác nhận: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập Email hoặc Số điện thoại hợp lệ!\n- Email: Định dạng example@domain.com\n- Số điện thoại: 0[6-9][0-9]{8,9}");
            }
        }

        private void btnXacNhan2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOTP.Text) && txtOTP.Text == otpCode)
            {
                ShowStep(3);
            }
            else
            {
                MessageBox.Show("Mã OTP không đúng hoặc để trống!");
            }
        }

        private void btnXacNhan3_Click(object sender, EventArgs e)
        {
            string matKhauMoi = txtMatKhauMoi.Text;
            string nhapLaiMatKhauMoi = txtNhapLaiMatKhauMoi.Text;
            // Gọi hàm từ LopXacThuc
            if (LopXacThuc.IsValidPassword(matKhauMoi) && matKhauMoi == nhapLaiMatKhauMoi)
            {
                try
                {
                    if (_dichVuNghiepVu.DatLaiMatKhau(emailOrPhone, matKhauMoi, nhapLaiMatKhauMoi))
                    {
                        MessageBox.Show("Mật khẩu đã được khôi phục thành công!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi khôi phục mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Mật khẩu mới không khớp hoặc không đáp ứng yêu cầu!\nYêu cầu: Ít nhất 8 ký tự, có chữ hoa, chữ thường và số.");
            }
        }

        private void rdoImgPassMoi_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = false; // Hiển thị mật khẩu mới khi rê chuột vào
        }
        private void rdoImgPassMoi_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = true; // Ẩn mật khẩu mới khi rời chuột
        }
        private void rdoImgNhapLaiPassMoi_MouseEnter(object sender, EventArgs e)
        {
            txtNhapLaiMatKhauMoi.UseSystemPasswordChar = false; // Hiển thị xác nhận mật khẩu mới khi rê chuột vào
        }
        private void rdoImgNhapLaiPassMoi_MouseLeave(object sender, EventArgs e)
        {
            txtNhapLaiMatKhauMoi.UseSystemPasswordChar = true; // Ẩn xác nhận mật khẩu mới khi rời chuột
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}