
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyTaiChinhCaNhan
{
    public class KhoLuuTruGiaoDich
    {
        private readonly string _chuoiKetNoi = "Server=LAPTOP-O8Q0L0EF\\SQLEXPRESS;Database=QuanLyChiTieu;Integrated Security=True";

        private SqlConnection TaoKetNoi() => new SqlConnection(_chuoiKetNoi);

        public (DataTable Thu, DataTable Chi) LayDanhSachGiaoDich(int maTaiKhoan)
        {
            var tapDuLieu = new DataSet();
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                // Sửa lại AS [Hạng Mục] để khớp với mã gốc trong bieu mau
                string truyVan = @"
                    SELECT g.MaGiaoDich AS [Mã Giao Dịch], h.TenHangMuc AS [Hạng Mục], g.SoTien AS [Số Tiền], 
                           g.LoaiGiaoDich AS [Loại Giao Dịch], g.GhiChu AS [Ghi Chú], 
                           g.NgayGiaoDich AS [Ngày Giao Dịch], g.SyncStatus AS [Trạng Thái Đồng Bộ],
                           g.LastModified AS [Thời Điểm Chỉnh Sửa], g.Version AS [Phiên Bản], g.DeviceId AS [Thiết Bị], g.FirebaseId AS [Firebase ID]
                    FROM GiaoDich g
                    INNER JOIN HangMuc h ON g.MaHangMuc = h.MaHangMuc
                    WHERE g.MaTaiKhoan = @MaTaiKhoan AND g.LoaiGiaoDich = @LoaiGiaoDich AND g.SyncStatus != 'Deleted'";

                using (var cmdThu = new SqlCommand(truyVan, ketNoi))
                {
                    cmdThu.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmdThu.Parameters.AddWithValue("@LoaiGiaoDich", "Thu");
                    var adapterThu = new SqlDataAdapter(cmdThu);
                    var dtThu = new DataTable("Thu");
                    adapterThu.Fill(dtThu);
                    tapDuLieu.Tables.Add(dtThu);
                }

                using (var cmdChi = new SqlCommand(truyVan, ketNoi))
                {
                    cmdChi.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmdChi.Parameters.AddWithValue("@LoaiGiaoDich", "Chi");
                    var adapterChi = new SqlDataAdapter(cmdChi);
                    var dtChi = new DataTable("Chi");
                    adapterChi.Fill(dtChi);
                    tapDuLieu.Tables.Add(dtChi);
                }
            }
            return (tapDuLieu.Tables["Thu"], tapDuLieu.Tables["Chi"]);
        }

        public List<string> LayDanhSachHangMuc(int maTaiKhoan, string loaiHangMuc)
        {
            var danhSach = new List<string>();
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "SELECT TenHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND LoaiHangMuc = @LoaiHangMuc";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@LoaiHangMuc", loaiHangMuc);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(reader["TenHangMuc"].ToString());
                        }
                    }
                }
            }
            return danhSach;
        }

        public bool KiemTraHangMucTonTai(int maTaiKhoan, string tenHangMuc, string loaiHangMuc)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "SELECT COUNT(*) FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND TenHangMuc = @TenHangMuc AND LoaiHangMuc = @LoaiHangMuc";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenHangMuc", tenHangMuc);
                    cmd.Parameters.AddWithValue("@LoaiHangMuc", loaiHangMuc);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void ThemHangMuc(int maTaiKhoan, string tenHangMuc, string loaiHangMuc)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "INSERT INTO HangMuc (MaTaiKhoan, TenHangMuc, LoaiHangMuc) VALUES (@MaTaiKhoan, @TenHangMuc, @LoaiHangMuc)";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenHangMuc", tenHangMuc);
                    cmd.Parameters.AddWithValue("@LoaiHangMuc", loaiHangMuc);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int ThemGiaoDich(int maTaiKhoan, string tenHangMuc, decimal soTien, string loaiGiaoDich, string ghiChu, DateTime ngayGiaoDich, string deviceId)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = @"
                    INSERT INTO GiaoDich (MaTaiKhoan, MaHangMuc, SoTien, LoaiGiaoDich, GhiChu, NgayGiaoDich, SyncStatus, LastModified, Version, DeviceId, FirebaseId)
                    OUTPUT INSERTED.MaGiaoDich
                    VALUES (@MaTaiKhoan, 
                            (SELECT TOP 1 MaHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND TenHangMuc = @TenHangMuc AND LoaiHangMuc = @LoaiGiaoDich), 
                            @SoTien, @LoaiGiaoDich, @GhiChu, @NgayGiaoDich, 'Pending', @LastModified, 1, @DeviceId, NULL)";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenHangMuc", tenHangMuc);
                    cmd.Parameters.AddWithValue("@LoaiGiaoDich", loaiGiaoDich);
                    cmd.Parameters.AddWithValue("@SoTien", soTien);
                    cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayGiaoDich", ngayGiaoDich);
                    cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                    cmd.Parameters.AddWithValue("@DeviceId", deviceId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public void CapNhatGiaoDich(int maGiaoDich, int maTaiKhoan, string tenHangMuc, decimal soTien, string loaiGiaoDich, string ghiChu, DateTime ngayGiaoDich, string deviceId)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = @"
                    UPDATE GiaoDich 
                    SET MaHangMuc = (SELECT TOP 1 MaHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND TenHangMuc = @TenHangMuc AND LoaiHangMuc = @LoaiGiaoDich),
                        SoTien = @SoTien, LoaiGiaoDich = @LoaiGiaoDich, GhiChu = @GhiChu, NgayGiaoDich = @NgayGiaoDich, 
                        SyncStatus = 'Pending', LastModified = @LastModified, Version = Version + 1, DeviceId = @DeviceId
                    WHERE MaGiaoDich = @MaGiaoDich AND MaTaiKhoan = @MaTaiKhoan";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaGiaoDich", maGiaoDich);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenHangMuc", tenHangMuc);
                    cmd.Parameters.AddWithValue("@LoaiGiaoDich", loaiGiaoDich);
                    cmd.Parameters.AddWithValue("@SoTien", soTien);
                    cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayGiaoDich", ngayGiaoDich);
                    cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                    cmd.Parameters.AddWithValue("@DeviceId", deviceId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DanhDauXoaGiaoDich(int maGiaoDich)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "UPDATE GiaoDich SET SyncStatus = 'Deleted', LastModified = @LastModified, Version = Version + 1 WHERE MaGiaoDich = @MaGiaoDich";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaGiaoDich", maGiaoDich);
                    cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Các hàm hỗ trợ cho Dịch vụ Đồng bộ ---
        public DateTime TaiThoiDiemDongBoCuoi(int maTaiKhoan)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "SELECT MAX(ThoiGianDongBo) FROM DongBoDuLieu WHERE MaTaiKhoan = @MaTaiKhoan AND KetQua = 'ThanhCong'";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    var ketQua = cmd.ExecuteScalar();
                    return ketQua != DBNull.Value ? (DateTime)ketQua : DateTime.MinValue;
                }
            }
        }

        public void GhiNhatKyDongBo(int maTaiKhoan, string ketQua, string chiTietLoi = null)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = @"
                    INSERT INTO DongBoDuLieu (MaTaiKhoan, ThoiGianDongBo, LoaiDongBo, KetQua, ChiTietLoi)
                    VALUES (@MaTaiKhoan, @ThoiGianDongBo, 'TuDong', @KetQua, @ChiTietLoi)";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@ThoiGianDongBo", DateTime.Now);
                    cmd.Parameters.AddWithValue("@KetQua", ketQua);
                    cmd.Parameters.AddWithValue("@ChiTietLoi", (object)chiTietLoi ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ThongTinGiaoDich> LayGiaoDichChoDongBo(int maTaiKhoan, DateTime thoiDiemDongBoCuoi)
        {
            var danhSach = new List<ThongTinGiaoDich>();
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = @"
                    SELECT g.MaGiaoDich, g.MaTaiKhoan, h.TenHangMuc, g.SoTien, g.LoaiGiaoDich, g.GhiChu, g.NgayGiaoDich,
                           g.SyncStatus, g.LastModified, g.Version, g.DeviceId, g.FirebaseId
                    FROM GiaoDich g
                    INNER JOIN HangMuc h ON g.MaHangMuc = h.MaHangMuc
                    WHERE g.SyncStatus IN ('Pending', 'Deleted') AND g.MaTaiKhoan = @MaTaiKhoan AND g.LastModified > @ThoiDiemDongBoCuoi";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@ThoiDiemDongBoCuoi", thoiDiemDongBoCuoi);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(new ThongTinGiaoDich
                            {
                                MaGiaoDich = reader.GetInt32(0),
                                MaTaiKhoan = reader.GetInt32(1),
                                TenHangMuc = reader.GetString(2),
                                SoTien = reader.GetDecimal(3),
                                LoaiGiaoDich = reader.GetString(4),
                                GhiChu = reader.IsDBNull(5) ? null : reader.GetString(5),
                                NgayGiaoDich = reader.GetDateTime(6),
                                TrangThaiDongBo = reader.GetString(7),
                                ThoiDiemChinhSua = reader.GetDateTime(8),
                                PhienBan = reader.GetInt32(9),
                                MaThietBi = reader.GetString(10),
                                MaFirebase = reader.IsDBNull(11) ? null : reader.GetString(11)
                            });
                        }
                    }
                }
            }
            return danhSach;
        }

        public void XoaGiaoDichVinhVien(int maGiaoDich)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "DELETE FROM GiaoDich WHERE MaGiaoDich = @MaGiaoDich";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaGiaoDich", maGiaoDich);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CapNhatMaFirebase(int maGiaoDich, string maFirebase)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "UPDATE GiaoDich SET FirebaseId = @MaFirebase WHERE MaGiaoDich = @MaGiaoDich";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaFirebase", maFirebase);
                    cmd.Parameters.AddWithValue("@MaGiaoDich", maGiaoDich);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CapNhatTrangThaiDongBo(int maGiaoDich, string trangThai)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "UPDATE GiaoDich SET SyncStatus = @TrangThai WHERE MaGiaoDich = @MaGiaoDich";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmd.Parameters.AddWithValue("@MaGiaoDich", maGiaoDich);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public ThongTinGiaoDich LayGiaoDichCucBoBangMaFirebase(string maFirebase)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "SELECT MaGiaoDich, MaTaiKhoan, SyncStatus, LastModified, Version, DeviceId, FirebaseId FROM GiaoDich WHERE FirebaseId = @MaFirebase";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaFirebase", maFirebase);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ThongTinGiaoDich
                            {
                                MaGiaoDich = reader.GetInt32(0),
                                MaTaiKhoan = reader.GetInt32(1),
                                TrangThaiDongBo = reader.GetString(2),
                                ThoiDiemChinhSua = reader.GetDateTime(3),
                                PhienBan = reader.GetInt32(4),
                                MaThietBi = reader.GetString(5),
                                MaFirebase = reader.IsDBNull(6) ? null : reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void CapNhatHoacThemGiaoDichTuFirebase(ThongTinGiaoDich giaoDich)
        {
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = @"
                    IF EXISTS (SELECT 1 FROM GiaoDich WHERE FirebaseId = @MaFirebase)
                        UPDATE GiaoDich 
                        SET MaHangMuc = (SELECT TOP 1 MaHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND TenHangMuc = @TenHangMuc AND LoaiHangMuc = @LoaiGiaoDich),
                            SoTien = @SoTien, LoaiGiaoDich = @LoaiGiaoDich, GhiChu = @GhiChu, NgayGiaoDich = @NgayGiaoDich,
                            SyncStatus = 'Completed', LastModified = @ThoiDiemChinhSua, Version = @PhienBan, DeviceId = @MaThietBi
                        WHERE FirebaseId = @MaFirebase
                    ELSE
                        INSERT INTO GiaoDich (MaTaiKhoan, MaHangMuc, SoTien, LoaiGiaoDich, GhiChu, NgayGiaoDich, SyncStatus, LastModified, Version, DeviceId, FirebaseId)
                        VALUES (@MaTaiKhoan, 
                                (SELECT TOP 1 MaHangMuc FROM HangMuc WHERE MaTaiKhoan = @MaTaiKhoan AND TenHangMuc = @TenHangMuc AND LoaiHangMuc = @LoaiGiaoDich),
                                @SoTien, @LoaiGiaoDich, @GhiChu, @NgayGiaoDich, 'Completed', @ThoiDiemChinhSua, @PhienBan, @MaThietBi, @MaFirebase)";

                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", giaoDich.MaTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenHangMuc", giaoDich.TenHangMuc);
                    cmd.Parameters.AddWithValue("@LoaiGiaoDich", giaoDich.LoaiGiaoDich);
                    cmd.Parameters.AddWithValue("@SoTien", giaoDich.SoTien);
                    cmd.Parameters.AddWithValue("@GhiChu", (object)giaoDich.GhiChu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayGiaoDich", giaoDich.NgayGiaoDich);
                    cmd.Parameters.AddWithValue("@ThoiDiemChinhSua", giaoDich.ThoiDiemChinhSua);
                    cmd.Parameters.AddWithValue("@PhienBan", giaoDich.PhienBan);
                    cmd.Parameters.AddWithValue("@MaThietBi", giaoDich.MaThietBi);
                    cmd.Parameters.AddWithValue("@MaFirebase", giaoDich.MaFirebase);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<(int MaGiaoDich, string MaFirebase, string TrangThaiDongBo, DateTime ThoiDiemChinhSua)> LayTrangThaiDongBoCucBo(int maTaiKhoan)
        {
            var danhSach = new List<(int, string, string, DateTime)>();
            using (var ketNoi = TaoKetNoi())
            {
                ketNoi.Open();
                string truyVan = "SELECT MaGiaoDich, FirebaseId, SyncStatus, LastModified FROM GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan AND FirebaseId IS NOT NULL";
                using (var cmd = new SqlCommand(truyVan, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetDateTime(3)));
                        }
                    }
                }
            }
            return danhSach;
        }
    }
}