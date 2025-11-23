using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNganSach
{
    // KHO LƯU TRỮ: Chỉ chịu trách nhiệm truy cập CSDL
    public class KhoLuuTruNganSach
    {
        private readonly DatabaseConnection _db;
        private readonly int _maTaiKhoan;

        public KhoLuuTruNganSach(int maTaiKhoan)
        {
            _db = new DatabaseConnection();
            _maTaiKhoan = maTaiKhoan;
        }

        // Lấy danh sách hạng mục cho ComboBox
        public DataTable LayHangMuc()
        {
            string query = "SELECT MaHangMuc, TenHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", _maTaiKhoan) };
            return _db.ExecuteQuery(query, parameters);
        }

        // Lấy danh sách ngân sách chính
        public DataTable LayNganSach()
        {
            string query = @"
                SELECT 
                    ns.MaNganSach,
                    ISNULL(hm.TenHangMuc, N'Tổng Quát') AS TenHangMuc,
                    ns.SoTienNganSach,
                    ns.ThoiGianBatDau,
                    ns.ThoiGianKetThuc,
                    ISNULL(CAST((
                        SELECT SUM(gd.SoTien) * 100 / NULLIF(ns.SoTienNganSach, 0)
                        FROM GiaoDich gd
                        WHERE (ns.MaHangMuc IS NULL OR gd.MaHangMuc = ns.MaHangMuc)
                        AND gd.NgayGiaoDich BETWEEN ns.ThoiGianBatDau AND ns.ThoiGianKetThuc
                        AND gd.LoaiGiaoDich = 'Chi'
                        AND gd.MaTaiKhoan = @MaTaiKhoan 
                    ) AS INT), 0) AS TienDo
                FROM NganSach ns
                LEFT JOIN HangMuc hm ON ns.MaHangMuc = hm.MaHangMuc
                WHERE ns.MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = { new SqlParameter("@MaTaiKhoan", _maTaiKhoan) };
            return _db.ExecuteQuery(query, parameters);
        }

        // Lấy chi tiết giao dịch cho ngân sách TỔNG QUÁT
        public DataTable LayChiTietGiaoDichTongQuat(DateTime batDau, DateTime ketThuc)
        {
            string query = @"
                SELECT 
                    hm.TenHangMuc, gd.SoTien AS SoTienChi, gd.MaGiaoDich, 
                    gd.NgayGiaoDich, gd.GhiChu
                FROM GiaoDich gd
                INNER JOIN HangMuc hm ON gd.MaHangMuc = hm.MaHangMuc
                WHERE gd.MaTaiKhoan = @MaTaiKhoan
                AND gd.LoaiGiaoDich = 'Chi'
                AND gd.NgayGiaoDich BETWEEN @ThoiGianBatDau AND @ThoiGianKetThuc
                ORDER BY hm.TenHangMuc, gd.NgayGiaoDich";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@ThoiGianBatDau", batDau),
                new SqlParameter("@ThoiGianKetThuc", ketThuc)
            };
            return _db.ExecuteQuery(query, parameters);
        }

        // Lấy tổng chi và tiến độ cho ngân sách TỔNG QUÁT
        public DataTable LayTongChiTheoHangMucTongQuat(DateTime batDau, DateTime ketThuc, decimal soTienNganSach)
        {
            string query = @"
                SELECT 
                    hm.TenHangMuc,
                    ISNULL(SUM(gd.SoTien), 0) AS SoTienChi,
                    ISNULL(CAST(SUM(gd.SoTien) * 100 / NULLIF(@SoTienNganSach, 0) AS INT), 0) AS TienDo
                FROM GiaoDich gd
                INNER JOIN HangMuc hm ON gd.MaHangMuc = hm.MaHangMuc
                WHERE gd.MaTaiKhoan = @MaTaiKhoan
                AND gd.LoaiGiaoDich = 'Chi'
                AND gd.NgayGiaoDich BETWEEN @ThoiGianBatDau AND @ThoiGianKetThuc
                GROUP BY hm.TenHangMuc
                ORDER BY hm.TenHangMuc";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@ThoiGianBatDau", batDau),
                new SqlParameter("@ThoiGianKetThuc", ketThuc),
                new SqlParameter("@SoTienNganSach", soTienNganSach)
            };
            return _db.ExecuteQuery(query, parameters);
        }

        // Kiểm tra trùng lặp
        public int KiemTraTrungLap(string maHangMuc, DateTime batDau, DateTime ketThuc, int? maNganSach = null)
        {
            string query;
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@ThoiGianBatDau", batDau),
                new SqlParameter("@ThoiGianKetThuc", ketThuc)
            };

            if (maHangMuc == null) // Ngân sách Tổng Quát
            {
                query = @"
                    SELECT COUNT(*) 
                    FROM NganSach 
                    WHERE MaTaiKhoan = @MaTaiKhoan 
                    AND (ThoiGianBatDau <= @ThoiGianKetThuc AND ThoiGianKetThuc >= @ThoiGianBatDau)";
            }
            else // Ngân sách Hạng mục
            {
                query = @"
                    SELECT COUNT(*) 
                    FROM NganSach 
                    WHERE MaTaiKhoan = @MaTaiKhoan 
                    AND (MaHangMuc = @MaHangMuc OR MaHangMuc IS NULL)
                    AND (ThoiGianBatDau <= @ThoiGianKetThuc AND ThoiGianKetThuc >= @ThoiGianBatDau)";
                parameters.Add(new SqlParameter("@MaHangMuc", maHangMuc));
            }

            if (maNganSach.HasValue)
            {
                query += " AND MaNganSach != @MaNganSach";
                parameters.Add(new SqlParameter("@MaNganSach", maNganSach.Value));
            }

            DataTable dt = _db.ExecuteQuery(query, parameters.ToArray());
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // Thêm ngân sách
        public int ThemNganSach(string maHangMuc, decimal soTien, string loaiNganSach, DateTime batDau, DateTime ketThuc)
        {
            string query = @"
                INSERT INTO NganSach (MaTaiKhoan, MaHangMuc, SoTienNganSach, LoaiNganSach, ThoiGianBatDau, ThoiGianKetThuc)
                VALUES (@MaTaiKhoan, @MaHangMuc, @SoTien, @LoaiNganSach, @ThoiGianBatDau, @ThoiGianKetThuc)";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@MaHangMuc", (object)maHangMuc ?? DBNull.Value),
                new SqlParameter("@SoTien", soTien),
                new SqlParameter("@LoaiNganSach", loaiNganSach),
                new SqlParameter("@ThoiGianBatDau", batDau),
                new SqlParameter("@ThoiGianKetThuc", ketThuc),
            };
            return _db.ExecuteNonQuery(query, parameters);
        }

        // Sửa ngân sách
        public int SuaNganSach(int maNganSach, string maHangMuc, decimal soTien, string loaiNganSach, DateTime batDau, DateTime ketThuc)
        {
            string query = @"
                UPDATE NganSach
                SET MaHangMuc = @MaHangMuc, SoTienNganSach = @SoTien, LoaiNganSach = @LoaiNganSach,
                    ThoiGianBatDau = @ThoiGianBatDau, ThoiGianKetThuc = @ThoiGianKetThuc
                WHERE MaNganSach = @MaNganSach AND MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaNganSach", maNganSach),
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan),
                new SqlParameter("@MaHangMuc", (object)maHangMuc ?? DBNull.Value),
                new SqlParameter("@SoTien", soTien),
                new SqlParameter("@LoaiNganSach", loaiNganSach),
                new SqlParameter("@ThoiGianBatDau", batDau),
                new SqlParameter("@ThoiGianKetThuc", ketThuc),
            };
            return _db.ExecuteNonQuery(query, parameters);
        }

        // Xóa ngân sách
        public int XoaNganSach(int maNganSach)
        {
            string query = "DELETE FROM NganSach WHERE MaNganSach = @MaNganSach AND MaTaiKhoan = @MaTaiKhoan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaNganSach", maNganSach),
                new SqlParameter("@MaTaiKhoan", _maTaiKhoan)
            };
            return _db.ExecuteNonQuery(query, parameters);
        }
    }
}