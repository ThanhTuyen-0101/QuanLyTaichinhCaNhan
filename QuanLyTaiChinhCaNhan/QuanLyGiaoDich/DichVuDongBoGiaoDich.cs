
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace QuanLyTaiChinhCaNhan
{
    public class DichVuDongBoGiaoDich
    {
        private readonly string _duongDanFirebase = "https://quanlychitieu-73780-default-rtdb.asia-southeast1.firebasediatabase.app/";
        private readonly string _maBiMatFirebase = "XyZKM2o4UyJZeFfLm9THRNjMGqSFCbLqLmYww7QG";
        private readonly FirebaseClient _clientFirebase;
        private readonly KhoLuuTruGiaoDich _khoLuuTru;
        private DateTime _thoiDiemDongBoCuoi;

        public DichVuDongBoGiaoDich(KhoLuuTruGiaoDich khoLuuTru)
        {
            _khoLuuTru = khoLuuTru;
            _clientFirebase = new FirebaseClient(_duongDanFirebase,
                new FirebaseOptions { AuthTokenAsyncFactory = () => Task.FromResult(_maBiMatFirebase) });
        }

        private void TaiThoiDiemDongBoCuoi(int maTaiKhoan)
        {
            _thoiDiemDongBoCuoi = _khoLuuTru.TaiThoiDiemDongBoCuoi(maTaiKhoan);
            Debug.WriteLine($"Đã tải thời điểm đồng bộ cuối (+07:00): {_thoiDiemDongBoCuoi:yyyy-MM-dd HH:mm:ss}");
        }

        private void GhiNhatKy(int maTaiKhoan, string ketQua, string chiTietLoi = null)
        {
            _khoLuuTru.GhiNhatKyDongBo(maTaiKhoan, ketQua, chiTietLoi);
            Debug.WriteLine($"Ghi nhật ký đồng bộ: MaTaiKhoan={maTaiKhoan}, KetQua={ketQua}, ChiTietLoi={chiTietLoi ?? "Không có"}");
        }

        public async Task<bool> DongBoDuLieuAsync(int maTaiKhoan)
        {
            if (!HoTroMang.KiemTraKetNoiInternet())
            {
                GhiNhatKy(maTaiKhoan, "ThatBai", "Không có kết nối Internet.");
                return false;
            }

            try
            {
                TaiThoiDiemDongBoCuoi(maTaiKhoan);
                Debug.WriteLine($"Bắt đầu đồng bộ tất cả cho MaTaiKhoan: {maTaiKhoan} tại {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                bool dayDuLieuLenThanhCong = await DongBoTuSqlLenFirebaseAsync(maTaiKhoan);
                bool taiDuLieuVeThanhCong = await DongBoTuFirebaseVeSqlAsync(maTaiKhoan);

                if (dayDuLieuLenThanhCong && taiDuLieuVeThanhCong)
                {
                    var thoiDiemDongBo = DateTime.Now;
                    _khoLuuTru.GhiNhatKyDongBo(maTaiKhoan, "ThanhCong"); // Ghi log thời điểm thành công
                    _thoiDiemDongBoCuoi = thoiDiemDongBo; // Cập nhật thời điểm
                    Debug.WriteLine($"Hoàn tất đồng bộ, thời điểm đồng bộ cuối cập nhật (+07:00): {_thoiDiemDongBoCuoi:yyyy-MM-dd HH:mm:ss}");
                    return true;
                }

                GhiNhatKy(maTaiKhoan, "ThatBai", "Đồng bộ không hoàn tất: Một hoặc cả hai quá trình đồng bộ thất bại.");
                return false;
            }
            catch (Exception ex)
            {
                GhiNhatKy(maTaiKhoan, "ThatBai", $"Lỗi đồng bộ tất cả: {ex.Message}");
                return false;
            }
        }

        private async Task<bool> DongBoTuSqlLenFirebaseAsync(int maTaiKhoan)
        {
            try
            {
                var danhSachCho = _khoLuuTru.LayGiaoDichChoDongBo(maTaiKhoan, _thoiDiemDongBoCuoi);
                foreach (var giaoDichCucBo in danhSachCho)
                {
                    var maFirebase = giaoDichCucBo.MaFirebase ?? Guid.NewGuid().ToString();

                    if (giaoDichCucBo.TrangThaiDongBo == "Deleted")
                    {
                        if (giaoDichCucBo.MaFirebase != null)
                        {
                            try
                            {
                                await _clientFirebase.Child($"GiaoDich/{maFirebase}").DeleteAsync();
                                Debug.WriteLine($"Đã xóa giao dịch trên Firebase với mã: {maFirebase}");
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Lỗi khi xóa trên Firebase (MaGiaoDich: {giaoDichCucBo.MaGiaoDich}): {ex.Message}");
                            }
                        }
                        _khoLuuTru.XoaGiaoDichVinhVien(giaoDichCucBo.MaGiaoDich);
                        Debug.WriteLine($"Đã xóa giao dịch cục bộ với MaGiaoDich: {giaoDichCucBo.MaGiaoDich}");
                        continue;
                    }

                    var duLieuFirebase = new Dictionary<string, object>
                    {
                        { "MaTaiKhoan", giaoDichCucBo.MaTaiKhoan },
                        { "TenHangMuc", giaoDichCucBo.TenHangMuc },
                        { "SoTien", giaoDichCucBo.SoTien },
                        { "LoaiGiaoDich", giaoDichCucBo.LoaiGiaoDich },
                        { "GhiChu", giaoDichCucBo.GhiChu ?? "" },
                        { "NgayGiaoDich", giaoDichCucBo.NgayGiaoDich.ToString("yyyy-MM-ddTHH:mm:ss+07:00") },
                        { "LastModified", giaoDichCucBo.ThoiDiemChinhSua.ToString("yyyy-MM-ddTHH:mm:ss+07:00") },
                        { "Version", giaoDichCucBo.PhienBan },
                        { "DeviceId", giaoDichCucBo.MaThietBi }
                    };

                    try
                    {
                        var mucFirebase = await _clientFirebase.Child($"GiaoDich/{maFirebase}").OnceSingleAsync<Dictionary<string, object>>();
                        if (mucFirebase != null && mucFirebase.ContainsKey("LastModified"))
                        {
                            DateTime thoiDiemSuaFirebase = DateTimeOffset.Parse(mucFirebase["LastModified"].ToString()).DateTime;
                            if (thoiDiemSuaFirebase >= giaoDichCucBo.ThoiDiemChinhSua)
                            {
                                Debug.WriteLine($"Bỏ qua đẩy lên Firebase (MaGiaoDich: {giaoDichCucBo.MaGiaoDich}) vì Firebase mới hơn.");
                                _khoLuuTru.CapNhatTrangThaiDongBo(giaoDichCucBo.MaGiaoDich, "Completed");
                                continue;
                            }
                        }

                        await _clientFirebase.Child($"GiaoDich/{maFirebase}").PutAsync(duLieuFirebase);
                        Debug.WriteLine($"Đã đồng bộ lên Firebase với mã: {maFirebase}");
                        _khoLuuTru.CapNhatMaFirebase(giaoDichCucBo.MaGiaoDich, maFirebase);
                        _khoLuuTru.CapNhatTrangThaiDongBo(giaoDichCucBo.MaGiaoDich, "Completed");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Lỗi khi đẩy lên Firebase (MaGiaoDich: {giaoDichCucBo.MaGiaoDich}): {ex.Message}");
                        _khoLuuTru.CapNhatTrangThaiDongBo(giaoDichCucBo.MaGiaoDich, "Failed");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi đồng bộ từ SQL Server lên Firebase: {ex.Message}");
                GhiNhatKy(maTaiKhoan, "ThatBai", $"Lỗi SQL->Firebase: {ex.Message}");
                return false;
            }
        }

        private async Task<bool> DongBoTuFirebaseVeSqlAsync(int maTaiKhoan)
        {
            try
            {
                var cacMucFirebase = await _clientFirebase.Child("GiaoDich")
                    .OrderBy("MaTaiKhoan")
                    .EqualTo(maTaiKhoan)
                    .OnceAsync<Dictionary<string, object>>();

                var danhSachMaFirebase = new HashSet<string>();

                foreach (var muc in cacMucFirebase)
                {
                    var duLieu = muc.Object;
                    var maFirebase = muc.Key;
                    danhSachMaFirebase.Add(maFirebase);

                    DateTime thoiDiemSuaFirebase;
                    try
                    {
                        thoiDiemSuaFirebase = DateTimeOffset.Parse(duLieu["LastModified"].ToString()).DateTime;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Lỗi khi phân tích LastModified từ Firebase (MaFirebase: {maFirebase}): {ex.Message}");
                        continue;
                    }

                    if (thoiDiemSuaFirebase <= _thoiDiemDongBoCuoi)
                    {
                        continue; // Bỏ qua nếu dữ liệu không mới
                    }

                    var giaoDichCucBo = _khoLuuTru.LayGiaoDichCucBoBangMaFirebase(maFirebase);
                    if (giaoDichCucBo == null || (thoiDiemSuaFirebase > giaoDichCucBo.ThoiDiemChinhSua && giaoDichCucBo.TrangThaiDongBo != "Pending"))
                    {
                        var giaoDich = new ThongTinGiaoDich
                        {
                            MaTaiKhoan = Convert.ToInt32(duLieu["MaTaiKhoan"]),
                            TenHangMuc = duLieu["TenHangMuc"].ToString(),
                            SoTien = Convert.ToDecimal(duLieu["SoTien"]),
                            LoaiGiaoDich = duLieu["LoaiGiaoDich"].ToString(),
                            GhiChu = duLieu["GhiChu"].ToString(),
                            NgayGiaoDich = DateTimeOffset.Parse(duLieu["NgayGiaoDich"].ToString()).DateTime,
                            ThoiDiemChinhSua = thoiDiemSuaFirebase,
                            PhienBan = Convert.ToInt32(duLieu["Version"]),
                            MaThietBi = duLieu["DeviceId"].ToString(),
                            MaFirebase = maFirebase
                        };

                        try
                        {
                            if (!_khoLuuTru.KiemTraHangMucTonTai(giaoDich.MaTaiKhoan, giaoDich.TenHangMuc, giaoDich.LoaiGiaoDich))
                            {
                                _khoLuuTru.ThemHangMuc(giaoDich.MaTaiKhoan, giaoDich.TenHangMuc, giaoDich.LoaiGiaoDich);
                            }
                            _khoLuuTru.CapNhatHoacThemGiaoDichTuFirebase(giaoDich);
                            Debug.WriteLine($"Đã đồng bộ từ Firebase về SQL Server với mã: {maFirebase}");
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Lỗi khi đồng bộ từ Firebase (MaFirebase: {maFirebase}): {ex.Message}");
                        }
                    }
                }

                // Xử lý các mục đã bị xóa trên Firebase nhưng còn tồn tại ở cục bộ
                var trangThaiCucBo = _khoLuuTru.LayTrangThaiDongBoCucBo(maTaiKhoan);
                foreach (var mucCucBo in trangThaiCucBo)
                {
                    if (!danhSachMaFirebase.Contains(mucCucBo.MaFirebase) && mucCucBo.TrangThaiDongBo != "Pending")
                    {
                        Debug.WriteLine($"Đã xóa giao dịch cục bộ với MaGiaoDich: {mucCucBo.MaGiaoDich} vì không tồn tại trên Firebase");
                        _khoLuuTru.XoaGiaoDichVinhVien(mucCucBo.MaGiaoDich);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi đồng bộ từ Firebase về SQL Server: {ex.Message}");
                GhiNhatKy(maTaiKhoan, "ThatBai", $"Lỗi Firebase->SQL: {ex.Message}");
                return false;
            }
        }
    }
}