
using System;

namespace QuanLyTaiChinhCaNhan
{
    // Lớp Mô hình (hoặc Lớp truyền tải dữ liệu)
    public class ThongTinGiaoDich
    {
        public int MaGiaoDich { get; set; }
        public int MaTaiKhoan { get; set; }
        public string TenHangMuc { get; set; }
        public decimal SoTien { get; set; }
        public string LoaiGiaoDich { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string TrangThaiDongBo { get; set; }
        public DateTime ThoiDiemChinhSua { get; set; }
        public int PhienBan { get; set; }
        public string MaThietBi { get; set; }
        public string MaFirebase { get; set; }
    }
}