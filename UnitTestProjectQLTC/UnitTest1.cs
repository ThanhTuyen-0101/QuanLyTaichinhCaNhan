using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuanLyTaiChinhCaNhan; // Namespace chính
using System.Data.SqlClient;
using System.Data; // Thêm
using QuanLyGiaoDich; // Thêm (nếu các Form nằm ở namespace khác)
using QuanLyNganSach; // Thêm

namespace UnitTestQLCTCN
{
    [TestClass]
    // Đổi tên lớp Test để khớp với lớp Nghiệp vụ mới
    public class KiemThuDichVuNghiepVuTaiKhoan
    {
        // Đổi AccountService -> DichVuNghiepVuTaiKhoan
        private DichVuNghiepVuTaiKhoan _service;
        private string chuoiketnoi = "Server = LAPTOP-O8Q0L0EF\\SQLEXPRESS; Database = QuanLyChiTieu; Integrated Security = True";

        // Dữ liệu test
        private string userTest = "test_user_thucte";
        private string passTest = "P@ssword123";
        private string emailTest = "test@example.com";
        private string sdtTest = "0987654321";

        // Hàm helper để dọn dẹp database
        private void XoaTaiKhoanTest(string tenDangNhap)
        {
            try
            {
                using (var conn = new SqlConnection(chuoiketnoi))
                {
                    conn.Open();
                    var cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap", conn);
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* Bỏ qua lỗi nếu không thể kết nối hoặc xóa */ }
        }

        [TestInitialize]
        public void ThietLapMoiTest()
        {
            // Khởi tạo lớp Nghiệp vụ mới
            _service = new DichVuNghiepVuTaiKhoan();
            // Dọn dẹp trước mỗi lần test
            XoaTaiKhoanTest(userTest);
        }

        // --- 1. KIỂM THỬ ĐĂNG KÝ THÀNH CÔNG ---
        [TestMethod]
        public void KiemThu_DangKyTaiKhoan_VoiDuLieuHopLe_ThanhCong()
        {
            // Arrange (Chuẩn bị)
            string message;

            // Act (Thực hiện)
            // Cập nhật theo chữ ký phương thức mới (bool, out string)
            bool success = _service.DangKy(userTest, passTest, "Test User", emailTest, sdtTest, out message);

            // Assert (Kiểm tra)
            Assert.IsTrue(success, $"Đăng ký thất bại: {message}");
            Assert.AreEqual("Đăng ký thành công!", message); // Sửa lại message cho khớp
        }

        // --- 2. KIỂM THỬ ĐĂNG NHẬP THÀNH CÔNG ---
        [TestMethod]
        public void KiemThu_DangNhapHeThong_VoiThongTinHopLe_ThanhCong()
        {
            // Arrange (Chuẩn bị)
            string msgDangKy;
            _service.DangKy(userTest, passTest, "Test User", emailTest, sdtTest, out msgDangKy);
            string message;

            // Act (Thực hiện)
            // Cập nhật theo chữ ký phương thức mới (int, out string)
            int maTaiKhoan = _service.DangNhap(userTest, passTest, out message);

            // Assert (Kiểm tra)
            Assert.IsTrue(maTaiKhoan != -1, $"Đăng nhập thất bại: {message}");
            Assert.AreNotEqual(-1, maTaiKhoan, "Phải trả về MaTaiKhoan (không phải -1).");
        }

        // --- 3. KIỂM THỬ ĐỔI MẬT KHẨU THÀNH CÔNG ---
        [TestMethod]
        public void KiemThu_DoiMatKhau_VoiMatKhauCuChinhXac_ThanhCong()
        {
            // Arrange (Chuẩn bị)
            // 1. Tạo tài khoản
            string msgDangKy;
            _service.DangKy(userTest, passTest, "Test User", emailTest, sdtTest, out msgDangKy);

            // 2. Lấy MaTaiKhoan
            string msgLogin;
            int maTaiKhoan = _service.DangNhap(userTest, passTest, out msgLogin);
            string matKhauMoi = "MatKhauMoi123";
            string msgDoiMatKhau;

            // Act (Thực hiện)
            // Cập nhật theo chữ ký phương thức mới
            bool success = _service.DoiMatKhau(maTaiKhoan, passTest, matKhauMoi, matKhauMoi, out msgDoiMatKhau);

            // Assert (Kiểm tra)
            Assert.IsTrue(success, $"Đổi mật khẩu thất bại: {msgDoiMatKhau}");

            // Assert bổ sung: Đăng nhập bằng mật khẩu mới
            string msgLoginMoi;
            int maTaiKhoanMoi = _service.DangNhap(userTest, matKhauMoi, out msgLoginMoi);
            Assert.IsTrue(maTaiKhoanMoi != -1, "Không thể đăng nhập bằng mật khẩu mới.");
        }

        // --- 4. KIỂM THỬ XEM THÔNG TIN CÁ NHÂN ---
        [TestMethod]
        public void KiemThu_XemThongTinCaNhan_ThanhCong()
        {
            // Arrange (Chuẩn bị)
            string msgDangKy;
            _service.DangKy(userTest, passTest, "Test User", emailTest, sdtTest, out msgDangKy);
            string msgLogin;
            int maTaiKhoan = _service.DangNhap(userTest, passTest, out msgLogin);

            // Act (Thực hiện)
            // Cập nhật theo phương thức và kiểu trả về mới (DataRow)
            DataRow taiKhoanRow = _service.TaiThongTinCaNhan(maTaiKhoan);

            // Assert (Kiểm tra)
            Assert.IsNotNull(taiKhoanRow, "Lấy thông tin cá nhân thất bại, DataRow bị null.");

            // Kiểm tra dữ liệu trong DataRow
            Assert.AreEqual(userTest, taiKhoanRow["TenDangNhap"].ToString());
            Assert.AreEqual(emailTest, taiKhoanRow["Email"].ToString());
            Assert.AreEqual(sdtTest, taiKhoanRow["SoDienThoai"].ToString());
        }

        // --- 5. KIỂM THỬ KHÔI PHỤC MẬT KHẨU ---
        [TestMethod]
        // Đổi tên phương thức test cho khớp
        public void KiemThu_DatLaiMatKhau_ThanhCong()
        {
            // Arrange (Chuẩn bị)
            string msgDangKy;
            _service.DangKy(userTest, passTest, "Test User", emailTest, sdtTest, out msgDangKy);
            string matKhauMoi = "DaDuocKhoiPhuc123";

            // Act (Thực hiện)
            // Cập nhật theo chữ ký phương thức mới
            bool success = _service.DatLaiMatKhau(emailTest, matKhauMoi, matKhauMoi);

            // Assert (Kiểm tra)
            Assert.IsTrue(success, "Khôi phục thất bại.");

            // Assert bổ sung: Đăng nhập bằng mật khẩu mới
            string msgLoginMoi;
            int maTaiKhoanMoi = _service.DangNhap(userTest, matKhauMoi, out msgLoginMoi);
            Assert.IsTrue(maTaiKhoanMoi != -1, "Không thể đăng nhập bằng mật khẩu đã khôi phục.");
        }
    }
}