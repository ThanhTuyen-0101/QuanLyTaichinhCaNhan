using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmThongTinCaNhan : Form
    {
        private int _maTaiKhoan;
        private string _hoTenOriginal;
        private string _tenDangNhapOriginal;
        private string _emailOriginal;
        private string _soDienThoaiOriginal;

        // Thêm lớp nghiệp vụ
        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVu;

        public frmThongTinCaNhan(int maTaiKhoan)
        {
            InitializeComponent();
            _maTaiKhoan = maTaiKhoan;
            _dichVuNghiepVu = new DichVuNghiepVuTaiKhoan(); // Khởi tạo

            LoadDuLieu();
            SetControlsReadOnly(true);
            btnHuy.Visible = false;
        }

        private void LoadDuLieu()
        {
            try
            {
                DataRow row = _dichVuNghiepVu.TaiThongTinCaNhan(_maTaiKhoan);

                if (row != null)
                {
                    _tenDangNhapOriginal = row["TenDangNhap"].ToString();
                    txtTenDangNhap.Text = _tenDangNhapOriginal;
                    _hoTenOriginal = row["HoTen"].ToString();
                    txtHoTen.Text = _hoTenOriginal;
                    txtMatKhau.Text = row["MatKhau"].ToString();
                    _emailOriginal = row["Email"].ToString();
                    txtEmail.Text = _emailOriginal;
                    _soDienThoaiOriginal = row["SoDienThoai"].ToString();
                    txtSoDienThoai.Text = _soDienThoaiOriginal;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin cá nhân: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsReadOnly(bool readOnly)
        {
            txtHoTen.ReadOnly = readOnly;
            txtTenDangNhap.ReadOnly = readOnly;
            txtMatKhau.ReadOnly = true;
            txtEmail.ReadOnly = readOnly;
            txtSoDienThoai.ReadOnly = readOnly;
            btnUpdate.Text = readOnly ? "Cập nhật" : "Lưu";
        }

        private bool isEditing = false;

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                isEditing = true;
                SetControlsReadOnly(false);
                btnHuy.Visible = true;
            }
            else
            {
                if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtEmail.Text) || 
                    string.IsNullOrEmpty(txtSoDienThoai.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    _dichVuNghiepVu.CapNhatThongTin(_maTaiKhoan, txtHoTen.Text, txtTenDangNhap.Text, txtEmail.Text, txtSoDienThoai.Text);

                    _hoTenOriginal = txtHoTen.Text;
                    _tenDangNhapOriginal = txtTenDangNhap.Text;
                    _emailOriginal = txtEmail.Text;
                    _soDienThoaiOriginal = txtSoDienThoai.Text;
                    MessageBox.Show("Thông tin đã được cập nhật!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                isEditing = false;
                btnHuy.Visible = false;
                SetControlsReadOnly(true);
            }
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            // Truyền mật khẩu cũ trực tiếp
            frmDoiMatKhau doiMatKhauForm = new frmDoiMatKhau(_maTaiKhoan, txtMatKhau.Text);
            if (doiMatKhauForm.ShowDialog() == DialogResult.OK)
            {
                txtMatKhau.Text = doiMatKhauForm.NewPassword;
                MessageBox.Show("Mật khẩu đã được đổi!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void rdoImgPass_MouseEnter(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = false; // Hiển thị mật khẩu khi rê chuột vào
        }

        private void rdoImgPass_MouseLeave(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = true; // Ẩn mật khẩu khi rời chuột
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                txtHoTen.Text = _hoTenOriginal;
                txtTenDangNhap.Text = _tenDangNhapOriginal;
                txtEmail.Text = _emailOriginal;
                txtSoDienThoai.Text = _soDienThoaiOriginal;
                isEditing = false;
                btnHuy.Visible = false;
                SetControlsReadOnly(true);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này? Hành động này không thể hoàn tác!",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string message;
                    bool success = _dichVuNghiepVu.XoaTaiKhoan(_maTaiKhoan, out message);

                    if (success)
                    {
                        MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Khởi động lại ứng dụng
                        System.Diagnostics.Process.Start(Application.ExecutablePath);
                        Environment.Exit(0);
                    }
                    else
                    {
                        MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}