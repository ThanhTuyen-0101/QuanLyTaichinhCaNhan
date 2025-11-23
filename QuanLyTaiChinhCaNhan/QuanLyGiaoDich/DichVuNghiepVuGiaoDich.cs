
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace QuanLyTaiChinhCaNhan
{
    public class DichVuNghiepVuGiaoDich
    {
        private readonly int _maTaiKhoan;
        private readonly KhoLuuTruGiaoDich _khoLuuTru;
        private readonly DichVuDongBoGiaoDich _dichVuDongBo;
        private readonly System.Windows.Forms.Timer _boDemGioDongBo;
        public readonly string MaThietBi = Guid.NewGuid().ToString();

        // Sự kiện để thông báo cho Giao diện người dùng khi cần tải lại dữ liệu
        public event Action DongBoHoanTat;

        public DichVuNghiepVuGiaoDich(int maTaiKhoan)
        {
            _maTaiKhoan = maTaiKhoan;
            _khoLuuTru = new KhoLuuTruGiaoDich();
            _dichVuDongBo = new DichVuDongBoGiaoDich(_khoLuuTru);

            _boDemGioDongBo = new System.Windows.Forms.Timer
            {
                Interval = 300000 // 5 phút
            };
            _boDemGioDongBo.Tick += async (s, ev) => await KhiBoDemGioDiem();
        }

        public void BatDauBoDemGioDongBo()
        {
            _boDemGioDongBo.Start();
            Debug.WriteLine("Khởi tạo bộ đếm giờ đồng bộ");
        }

        public void DungBoDemGioDongBo()
        {
            _boDemGioDongBo.Stop();
            Debug.WriteLine("Tạm dừng bộ đếm giờ đồng bộ");
        }

        private async Task KhiBoDemGioDiem()
        {
            Debug.WriteLine($"[TIMER TICK] {DateTime.Now:HH:mm:ss}");
            await ThucHienDongBoDuLieuAsync(isManual: false);
        }

        public async Task<bool> ThucHienDongBoDuLieuAsync(bool isManual = true)
        {
            DungBoDemGioDongBo(); // Dừng để tránh chạy chồng chéo
            Debug.WriteLine($"Bắt đầu đồng bộ (Thủ công: {isManual}) cho MaTaiKhoan: {_maTaiKhoan}");

            bool thanhCong = await _dichVuDongBo.DongBoDuLieuAsync(_maTaiKhoan);

            DongBoHoanTat?.Invoke(); // Phát sự kiện để Giao diện tải lại
            BatDauBoDemGioDongBo(); // Khởi động lại
            return thanhCong;
        }

        public (DataTable Thu, DataTable Chi) TaiDanhSachGiaoDich()
        {
            try
            {
                return _khoLuuTru.LayDanhSachGiaoDich(_maTaiKhoan);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi khi tải giao dịch: {ex.Message}");
                throw new Exception("Lỗi khi tải giao dịch.", ex);
            }
        }

        public List<string> TaiDanhSachHangMuc(string loaiHangMuc)
        {
            return _khoLuuTru.LayDanhSachHangMuc(_maTaiKhoan, loaiHangMuc);
        }

        public bool KiemTraHangMucTonTai(string tenHangMuc, string loaiHangMuc)
        {
            return _khoLuuTru.KiemTraHangMucTonTai(_maTaiKhoan, tenHangMuc, loaiHangMuc);
        }

        private void DamBaoHangMucTonTai(string tenHangMuc, string loaiHangMuc)
        {
            if (!_khoLuuTru.KiemTraHangMucTonTai(_maTaiKhoan, tenHangMuc, loaiHangMuc))
            {
                _khoLuuTru.ThemHangMuc(_maTaiKhoan, tenHangMuc, loaiHangMuc);
            }
        }

        public int ThemGiaoDich(string tenHangMuc, decimal soTien, string loaiGiaoDich, string ghiChu, DateTime ngayGiaoDich)
        {
            DamBaoHangMucTonTai(tenHangMuc, loaiGiaoDich);
            return _khoLuuTru.ThemGiaoDich(_maTaiKhoan, tenHangMuc, soTien, loaiGiaoDich, ghiChu, ngayGiaoDich, MaThietBi);
        }

        public void SuaGiaoDich(int maGiaoDich, string tenHangMuc, decimal soTien, string loaiGiaoDich, string ghiChu, DateTime ngayGiaoDich)
        {
            DamBaoHangMucTonTai(tenHangMuc, loaiGiaoDich);
            _khoLuuTru.CapNhatGiaoDich(maGiaoDich, _maTaiKhoan, tenHangMuc, soTien, loaiGiaoDich, ghiChu, ngayGiaoDich, MaThietBi);
        }

        public void XoaGiaoDich(int maGiaoDich)
        {
            _khoLuuTru.DanhDauXoaGiaoDich(maGiaoDich);
        }
    }
}