using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyTaiChinhCaNhan
{
    // KHO LƯU TRỮ: Chứa các truy vấn báo cáo, tổng hợp cho Trang Chủ
    public class KhoLuuTruBaoCao
    {
        private readonly LopKetNoi _ketNoi;
        private readonly int _maTaiKhoan;

        public KhoLuuTruBaoCao(int maTaiKhoan)
        {
            _ketNoi = new LopKetNoi();
            _maTaiKhoan = maTaiKhoan;
        }

        public (decimal TongThu, decimal TongChi) LayTongThuChi()
        {
            string query = "SELECT LoaiGiaoDich, SUM(SoTien) FROM GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan GROUP BY LoaiGiaoDich";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", _maTaiKhoan) };

            DataTable dt = _ketNoi.ExecuteQuery(query, parameters);

            decimal tongThu = 0, tongChi = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["LoaiGiaoDich"].ToString() == "Thu")
                    tongThu = Convert.ToDecimal(row[1]);
                else if (row["LoaiGiaoDich"].ToString() == "Chi")
                    tongChi = Convert.ToDecimal(row[1]);
            }
            return (tongThu, tongChi);
        }

        public (decimal ThuHienTai, decimal ChiHienTai, decimal ThuTruoc, decimal ChiTruoc) LayDuLieuBieuDo(int nam, int thangHienTai, int thangTruoc)
        {
            string query = "SELECT SUM(SoTien) FROM GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan AND MONTH(NgayGiaoDich) = @Month AND YEAR(NgayGiaoDich) = @Year AND LoaiGiaoDich = @Loai";

            // --- Lần 1: Thu Hiện Tại ---
            SqlParameter[] paramsThuHienTai = {
        new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
        new SqlParameter("@Year", nam),
        new SqlParameter("@Month", thangHienTai),
        new SqlParameter("@Loai", "Thu")
    };
            object resThuHienTai = _ketNoi.ExecuteScalar(query, paramsThuHienTai);

            // --- Lần 2: Chi Hiện Tại ---
            SqlParameter[] paramsChiHienTai = {
        new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
        new SqlParameter("@Year", nam),
        new SqlParameter("@Month", thangHienTai),
        new SqlParameter("@Loai", "Chi")
    };
            object resChiHienTai = _ketNoi.ExecuteScalar(query, paramsChiHienTai);

            // --- Lần 3: Thu Tháng Trước ---
            SqlParameter[] paramsThuTruoc = {
        new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
        new SqlParameter("@Year", nam),
        new SqlParameter("@Month", thangTruoc),
        new SqlParameter("@Loai", "Thu")
    };
            object resThuTruoc = _ketNoi.ExecuteScalar(query, paramsThuTruoc);

            // --- Lần 4: Chi Tháng Trước ---
            SqlParameter[] paramsChiTruoc = {
        new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
        new SqlParameter("@Year", nam),
        new SqlParameter("@Month", thangTruoc),
        new SqlParameter("@Loai", "Chi")
    };
            object resChiTruoc = _ketNoi.ExecuteScalar(query, paramsChiTruoc);

            return (
                resThuHienTai != DBNull.Value ? Convert.ToDecimal(resThuHienTai) : 0,
                resChiHienTai != DBNull.Value ? Convert.ToDecimal(resChiHienTai) : 0,
                resThuTruoc != DBNull.Value ? Convert.ToDecimal(resThuTruoc) : 0,
                resChiTruoc != DBNull.Value ? Convert.ToDecimal(resChiTruoc) : 0
            );
        }

        public DataTable LayGiaoDichGanDay()
        {
            string query = @"
                SELECT TOP 5
                    gd.NgayGiaoDich, gd.GhiChu, gd.LoaiGiaoDich, 
                    hm.TenHangMuc, gd.SoTien
                FROM GiaoDich gd
                INNER JOIN HangMuc hm ON gd.MaHangMuc = hm.MaHangMuc
                WHERE gd.MaTaiKhoan = @MaTaiKhoan
                ORDER BY gd.NgayGiaoDich DESC";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", _maTaiKhoan) };
            return _ketNoi.ExecuteQuery(query, parameters);
        }

        public (decimal TongChiTieu, decimal NganSachTongQuat) LayTienDoNganSach(int nam, int thang)
        {
            string queryChiTieu = "SELECT SUM(SoTien) FROM GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan AND LoaiGiaoDich = 'Chi' AND MONTH(NgayGiaoDich) = @Month AND YEAR(NgayGiaoDich) = @Year";
            SqlParameter[] paramsChiTieu = {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@Month", thang),
                new SqlParameter("@Year", nam)
            };
            object resChiTieu = _ketNoi.ExecuteScalar(queryChiTieu, paramsChiTieu);

            string queryNganSach = "SELECT TOP 1 SoTienNganSach FROM NganSach WHERE MaTaiKhoan = @MaTaiKhoan AND LoaiNganSach = 'TongQuat' AND MONTH(ThoiGianBatDau) = @Month AND YEAR(ThoiGianBatDau) = @Year";
            SqlParameter[] paramsNganSach = {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@Month", thang),
                new SqlParameter("@Year", nam)
            };
            object resNganSach = _ketNoi.ExecuteScalar(queryNganSach, paramsNganSach);

            return (
                resChiTieu != DBNull.Value ? Convert.ToDecimal(resChiTieu) : 0,
                resNganSach != DBNull.Value ? Convert.ToDecimal(resNganSach) : 0
            );
        }
    }
}