using System.Text.RegularExpressions;

namespace QuanLyTaiChinhCaNhan
{
    // LỚP TIỆN ÍCH: Cung cấp các hàm xác thực
    public static class LopXacThuc
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return false;
            string phonePattern = @"^0[6-9][0-9]{8,9}$";
            return Regex.IsMatch(phone, phonePattern);
        }

        public static bool IsValidEmailOrPhone(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            return IsValidEmail(input) || IsValidPhone(input);
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            return Regex.IsMatch(password, "[A-Z]") && Regex.IsMatch(password, "[a-z]") && Regex.IsMatch(password, "[0-9]");
        }
    }
}