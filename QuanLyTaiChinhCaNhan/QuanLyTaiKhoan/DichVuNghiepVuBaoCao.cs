using System;
using System.Data;

namespace QuanLyTaiChinhCaNhan
{
    // LỚP NGHIỆP VỤ: Điều phối logic cho Trang Chủ / Báo cáo
    public class DichVuNghiepVuBaoCao
    {
        private readonly KhoLuuTruBaoCao _khoLuuTru;
        private readonly int _maTaiKhoan;

        public DichVuNghiepVuBaoCao(int maTaiKhoan)
        {
            _maTaiKhoan = maTaiKhoan;
            _khoLuuTru = new KhoLuuTruBaoCao(_maTaiKhoan);
        }

        public (string TongThu, string TongChi) TaiDuLieuTongQuan()
        {
            var (tongThu, tongChi) = _khoLuuTru.LayTongThuChi();
            return (
                "+ " + tongThu.ToString("N0") + " VND",
                "- " + tongChi.ToString("N0") + " VND"
            );
        }

        public (decimal ThuHienTai, decimal ChiHienTai, decimal ThuTruoc, decimal ChiTruoc) TaiDuLieuBieuDo()
        {
            int nam = DateTime.Now.Year;
            int thangHienTai = DateTime.Now.Month;
            int thangTruoc = DateTime.Now.AddMonths(-1).Month;

            return _khoLuuTru.LayDuLieuBieuDo(nam, thangHienTai, thangTruoc);
        }

        public DataTable TaiGiaoDichGanDay()
        {
            return _khoLuuTru.LayGiaoDichGanDay();
        }

        public (int PhanTram, string ThongBao) TaiTienDoNganSach()
        {
            int nam = DateTime.Now.Year;
            int thang = DateTime.Now.Month;
            var (tongChiTieu, nganSachTongQuat) = _khoLuuTru.LayTienDoNganSach(nam, thang);

            decimal phanTram = 0;
            string thongBao;

            if (nganSachTongQuat == 0)
            {
                phanTram = 0;
                thongBao = "Bạn chưa thiết lập ngân sách tổng quát.";
            }
            else
            {
                phanTram = (tongChiTieu / nganSachTongQuat) * 100;
                if (phanTram < 50)
                    thongBao = $"Bạn đã tiêu {phanTram:F2}% ngân sách.";
                else if (phanTram < 80)
                    thongBao = $"Bạn đã tiêu {phanTram:F2}% ngân sách, hãy kiểm soát chi tiêu.";
                else
                    thongBao = $"Bạn đã tiêu {phanTram:F2}% ngân sách, cần giảm chi tiêu ngay!";
            }

            return ((int)Math.Min(phanTram, 100), thongBao);
        }
    }
}