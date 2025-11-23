using System;
using System.Windows.Forms;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmDangNhap : Form
    {
        public int MaTaiKhoan { get; private set; }

        // Thêm lớp nghiệp vụ
        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVu;

        public frmDangNhap()
        {
            InitializeComponent();
            _dichVuNghiepVu = new DichVuNghiepVuTaiKhoan();
        }
        private void rdoImgPass_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = false;
        }

        private void rdoImgPass_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true;
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string message;
                int maTaiKhoan = _dichVuNghiepVu.DangNhap(tenDangNhap, matKhau, out message);

                if (maTaiKhoan != -1) // Đăng nhập thành công
                {
                    MaTaiKhoan = maTaiKhoan;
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
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linklblKhoiPhucMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmKhoiPhucMatKhau frmKhoiPhuc = new frmKhoiPhucMatKhau();
            frmKhoiPhuc.ShowDialog();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linklblDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDangKy frmDangKy = new frmDangKy();
            frmDangKy.ShowDialog();
        }
    }
}