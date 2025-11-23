using System;
using System.Data;

namespace QuanLyTaiChinhCaNhan
{
    // LỚP NGHIỆP VỤ: Điều phối logic cho Tài Khoản
    public class DichVuNghiepVuTaiKhoan
    {
        private readonly KhoLuuTruTaiKhoan _khoLuuTru;

        public DichVuNghiepVuTaiKhoan()
        {
            _khoLuuTru = new KhoLuuTruTaiKhoan();
        }

        public bool DangKy(string tenDangNhap, string matKhau, string hoTen, string email, string soDienThoai, out string message)
        {
            if (_khoLuuTru.KiemTraTenDangNhapTonTai(tenDangNhap))
            {
                message = "Tên đăng nhập đã tồn tại!";
                return false;
            }

            _khoLuuTru.ThemTaiKhoan(tenDangNhap, matKhau, hoTen, email, soDienThoai);
            message = "Đăng ký thành công!";
            return true;
        }

        public int DangNhap(string tenDangNhap, string matKhau, out string message)
        {
            object result = _khoLuuTru.XacThucNguoiDung(tenDangNhap, matKhau);
            if (result != null)
            {
                message = "Đăng nhập thành công!";
                return Convert.ToInt32(result);
            }
            message = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return -1; // Mã lỗi
        }

        public bool DoiMatKhau(int maTaiKhoan, string matKhauCu, string matKhauMoi, string matKhauNhapLai, out string message)
        {
            DataRow row = _khoLuuTru.LayThongTinTaiKhoan(maTaiKhoan);
            if (row == null)
            {
                message = "Không tìm thấy tài khoản.";
                return false;
            }

            if (row["MatKhau"].ToString() != matKhauCu)
            {
                message = "Mật khẩu cũ không đúng!";
                return false;
            }
            if (matKhauMoi != matKhauNhapLai)
            {
                message = "Mật khẩu mới và xác nhận mật khẩu không khớp!";
                return false;
            }

            _khoLuuTru.CapNhatMatKhau(maTaiKhoan, matKhauMoi);
            message = "Đổi mật khẩu thành công!";
            return true;
        }

        public string GuiMaKhoiPhuc(string emailOrPhone, out bool success)
        {
            if (!_khoLuuTru.KiemTraEmailHoacSdtTonTai(emailOrPhone))
            {
                success = false;
                return "Không tìm thấy tài khoản với email hoặc số điện thoại này!";
            }

            Random rnd = new Random();
            string otpCode = rnd.Next(100000, 999999).ToString();
            success = true;
            return $"(Demo) Mã OTP của bạn là: {otpCode}"; // Trả về OTP (giả lập)
        }

        public bool DatLaiMatKhau(string emailOrPhone, string matKhauMoi, string nhapLaiMatKhau)
        {
            if (matKhauMoi != nhapLaiMatKhau)
            {
                return false;
            }
            return _khoLuuTru.DatLaiMatKhau(emailOrPhone, matKhauMoi) > 0;
        }

        public DataRow TaiThongTinCaNhan(int maTaiKhoan)
        {
            return _khoLuuTru.LayThongTinTaiKhoan(maTaiKhoan);
        }

        public void CapNhatThongTin(int maTaiKhoan, string hoTen, string tenDangNhap, string email, string soDienThoai)
        {
            _khoLuuTru.CapNhatThongTin(maTaiKhoan, hoTen, tenDangNhap, email, soDienThoai);
        }

        public bool XoaTaiKhoan(int maTaiKhoan, out string message)
        {
            if (_khoLuuTru.XoaTaiKhoan(maTaiKhoan) > 0)
            {
                message = "Tài khoản đã được xóa thành công!";
                return true;
            }
            message = "Không thể xóa tài khoản. Vui lòng thử lại!";
            return false;
        }

        public string LayLoiChao(int maTaiKhoan)
        {
            string hoTen = _khoLuuTru.LayHoTen(maTaiKhoan);
            return hoTen != null ? $"Xin chào, {hoTen}!" : "Xin chào!";
        }
    }
}