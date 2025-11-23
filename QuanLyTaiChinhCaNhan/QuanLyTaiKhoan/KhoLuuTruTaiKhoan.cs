using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyTaiChinhCaNhan
{
    // KHO LƯU TRỮ: Chỉ truy cập bảng TaiKhoan
    public class KhoLuuTruTaiKhoan
    {
        private readonly LopKetNoi _ketNoi;

        public KhoLuuTruTaiKhoan()
        {
            _ketNoi = new LopKetNoi();
        }

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
            SqlParameter[] parameters = { new SqlParameter("@TenDangNhap", tenDangNhap) };
            return Convert.ToInt32(_ketNoi.ExecuteScalar(query, parameters)) > 0;
        }

        public void ThemTaiKhoan(string tenDangNhap, string matKhau, string hoTen, string email, string soDienThoai)
        {
            string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Email, SoDienThoai) VALUES (@TenDangNhap, @MatKhau, @HoTen, @Email, @SoDienThoai)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@Email", email),
                new SqlParameter("@SoDienThoai", soDienThoai)
            };
            _ketNoi.ExecuteNonQuery(query, parameters);
        }

        public object XacThucNguoiDung(string tenDangNhap, string matKhau)
        {
            string query = "SELECT MaTaiKhoan FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau)
            };
            return _ketNoi.ExecuteScalar(query, parameters);
        }

        public int CapNhatMatKhau(int maTaiKhoan, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTaiKhoan", maTaiKhoan),
                new SqlParameter("@MatKhauMoi", matKhauMoi)
            };
            // Trả về số dòng bị ảnh hưởng, nhưng truyền mật khẩu cũ để bảo mật
            return _ketNoi.ExecuteNonQuery(query, parameters);
        }

        public bool KiemTraEmailHoacSdtTonTai(string emailOrPhone)
        {
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE Email = @EmailOrPhone OR SoDienThoai = @EmailOrPhone";
            SqlParameter[] parameters = { new SqlParameter("@EmailOrPhone", emailOrPhone) };
            return Convert.ToInt32(_ketNoi.ExecuteScalar(query, parameters)) > 0;
        }

        public int DatLaiMatKhau(string emailOrPhone, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE Email = @EmailOrPhone OR SoDienThoai = @EmailOrPhone";
            SqlParameter[] parameters = {
                new SqlParameter("@MatKhau", matKhauMoi),
                new SqlParameter("@EmailOrPhone", emailOrPhone)
            };
            return _ketNoi.ExecuteNonQuery(query, parameters);
        }

        public DataRow LayThongTinTaiKhoan(int maTaiKhoan)
        {
            string query = "SELECT TenDangNhap, HoTen, MatKhau, Email, SoDienThoai FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", maTaiKhoan) };
            DataTable dt = _ketNoi.ExecuteQuery(query, parameters);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public void CapNhatThongTin(int maTaiKhoan, string hoTen, string tenDangNhap, string email, string soDienThoai)
        {
            string query = "UPDATE TaiKhoan SET HoTen = @HoTen, TenDangNhap = @TenDangNhap, Email = @Email, SoDienThoai = @SoDienThoai WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTaiKhoan", maTaiKhoan),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@Email", email),
                new SqlParameter("@SoDienThoai", soDienThoai)
            };
            _ketNoi.ExecuteNonQuery(query, parameters);
        }

        public int XoaTaiKhoan(int maTaiKhoan)
        {
            string query = "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", maTaiKhoan) };
            return _ketNoi.ExecuteNonQuery(query, parameters);
        }

        public string LayHoTen(int maTaiKhoan)
        {
            string query = "SELECT HoTen FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", maTaiKhoan) };
            object result = _ketNoi.ExecuteScalar(query, parameters);
            return result?.ToString();
        }
    }
}