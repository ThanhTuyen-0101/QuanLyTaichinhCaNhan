
using Firebase.Database;
using QuanLyTaiChinhCaNhan; 
using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyGiaoDich
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private readonly int _maTaiKhoan;
        private DataTable dtGiaoDichThu;
        private DataTable dtGiaoDichChi;

        private readonly DichVuNghiepVuGiaoDich _dichVuNghiepVu;

        public frmQuanLyGiaoDich(int maTaiKhoan)
        {
            InitializeComponent();
            _maTaiKhoan = maTaiKhoan;

            _dichVuNghiepVu = new DichVuNghiepVuGiaoDich(_maTaiKhoan);

            _dichVuNghiepVu.DongBoHoanTat += async () => await TaiDuLieu();
        }

        private async void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            KhoiTaoCacBangDuLieu();
            await TaiDuLieu();
            ThietLapComboBox();

            CapNhatTrangThaiCacNut();

            _dichVuNghiepVu.BatDauBoDemGioDongBo();
        }


        private void KhoiTaoCacBangDuLieu()
        {
            dtGiaoDichThu = new DataTable();
            dtGiaoDichChi = new DataTable();
            foreach (var dt in new[] { dtGiaoDichThu, dtGiaoDichChi })
            {
                dt.Columns.Add("Mã Giao Dịch", typeof(int));
                dt.Columns.Add("Hạng Mục", typeof(string));
                dt.Columns.Add("Số Tiền", typeof(decimal));
                dt.Columns.Add("Loại Giao Dịch", typeof(string));
                dt.Columns.Add("Ghi Chú", typeof(string));
                dt.Columns.Add("Ngày Giao Dịch", typeof(DateTime));
                dt.Columns.Add("Trạng Thái Đồng Bộ", typeof(string));
                dt.Columns.Add("Thời Điểm Chỉnh Sửa", typeof(DateTime));
                dt.Columns.Add("Phiên Bản", typeof(int));
                dt.Columns.Add("Thiết Bị", typeof(string));
                dt.Columns.Add("Firebase ID", typeof(string));
            }
        }


        private void ThietLapComboBox()
        {
            System.Diagnostics.Debug.WriteLine("ThietLapComboBox được gọi tại: " + DateTime.Now);
            cbGiaoDichThu.Items.AddRange(new[] { "Tất cả", "Tuần này", "Tháng này" });
            cbGiaoDichThu.SelectedIndex = 0;

            cbGiaoDichChi.Items.AddRange(new[] { "Tất cả", "Tuần này", "Tháng này" });
            cbGiaoDichChi.SelectedIndex = 0;

        }

        private void luoiDuLieu_LuaChonThayDoi(object sender, EventArgs e)
        {
            CapNhatTrangThaiCacNut();
        }

        private void CapNhatTrangThaiCacNut()
        {
            btnSua.Enabled = dgvGiaoDich.SelectedRows.Count > 0;
            btnXoa.Enabled = dgvGiaoDich.SelectedRows.Count > 0;
            btnSuaChi.Enabled = dgvGiaoDichChi.SelectedRows.Count > 0;
            btnXoaChi.Enabled = dgvGiaoDichChi.SelectedRows.Count > 0;
        }

        private void cbGiaoDichThu_SelectedIndexChanged(object sender, EventArgs ev)
        {
            LocVaCapNhat(dtGiaoDichThu, dgvGiaoDich, cbGiaoDichThu, txtTongThu);
        }

        private void cbGiaoDichChi_SelectedIndexChanged(object sender, EventArgs ev)
        {
            LocVaCapNhat(dtGiaoDichChi, dgvGiaoDichChi, cbGiaoDichChi, txtTongChi);
        }

        private async Task TaiDuLieu()
        {
            try
            {
                Debug.WriteLine($"Bắt đầu tải dữ liệu cho MaTaiKhoan: {_maTaiKhoan}");

                var (thu, chi) = _dichVuNghiepVu.TaiDanhSachGiaoDich();

                // Gán dữ liệu vào các DataTable
                dtGiaoDichThu = thu;
                dtGiaoDichChi = chi;

                // Cập nhật DataSource
                dgvGiaoDich.DataSource = dtGiaoDichThu;
                dgvGiaoDichChi.DataSource = dtGiaoDichChi;



                LocVaCapNhat(dtGiaoDichThu, dgvGiaoDich, cbGiaoDichThu, txtTongThu);
                LocVaCapNhat(dtGiaoDichChi, dgvGiaoDichChi, cbGiaoDichChi, txtTongChi);

                Debug.WriteLine($"Tải dữ liệu hoàn tất: {dtGiaoDichThu.Rows.Count} Thu, {dtGiaoDichChi.Rows.Count} Chi");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi khi tải dữ liệu: {ex.Message}");
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (DateTime batDau, DateTime ketThuc) LayKhoangThoiGianTuBoLoc(string chuoiLoc)
        {
            DateTime now = DateTime.Now;
            DateTime batDau = DateTime.MinValue, ketThuc = DateTime.MaxValue;

            if (chuoiLoc == "Tuần này")
            {
                int d = (int)now.DayOfWeek;
                batDau = now.Date.AddDays(-d);
                ketThuc = batDau.AddDays(7);
            }
            else if (chuoiLoc == "Tháng này")
            {
                batDau = new DateTime(now.Year, now.Month, 1);
                ketThuc = batDau.AddMonths(1);
            }
            return (batDau, ketThuc);
        }

        private void LocVaCapNhat(DataTable bangDuLieu, DataGridView luoiDuLieu, ComboBox cbLoc, TextBox txtTong)
        {
            try
            {
                var chuoiLoc = cbLoc.SelectedItem?.ToString() ?? "Tất cả";
                var (batDau, ketThuc) = LayKhoangThoiGianTuBoLoc(chuoiLoc);

                var xemDuLieu = new DataView(bangDuLieu);
                if (chuoiLoc != "Tất cả")
                    xemDuLieu.RowFilter = $"[Ngày Giao Dịch] >= #{batDau:MM/dd/yyyy}# AND [Ngày Giao Dịch] < #{ketThuc:MM/dd/yyyy}#";

                luoiDuLieu.DataSource = xemDuLieu;
                decimal tong = xemDuLieu.ToTable().AsEnumerable()
                    .Where(row => row["Số Tiền"] != DBNull.Value)
                    .Sum(row => Convert.ToDecimal(row["Số Tiền"]));
                txtTong.Text = tong.ToString("N0");

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi khi lọc dữ liệu: {ex.Message}");
                MessageBox.Show($"Lỗi khi lọc dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task XuLyThemSuaGiaoDich(string loai, DataRow dong = null)
        {
            try
            {
                _dichVuNghiepVu.DungBoDemGioDongBo();
                Debug.WriteLine($"Bắt đầu xử lý {loai} (Sửa: {dong != null})");

                frmThemGiaoDich frm;
                if (dong == null)
                {
                    frm = new frmThemGiaoDich(_maTaiKhoan, _dichVuNghiepVu, loai);
                }
                else
                {

                    frm = new frmThemGiaoDich(_maTaiKhoan, _dichVuNghiepVu, loai,
                        dong["Hạng Mục"]?.ToString() ?? "",
                        Convert.ToDecimal(dong["Số Tiền"]),
                        dong["Ghi Chú"]?.ToString() ?? "",
                        Convert.ToDateTime(dong["Ngày Giao Dịch"]));
                }

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (dong == null) // Thêm mới
                    {
                        _dichVuNghiepVu.ThemGiaoDich(frm.HangMuc, frm.SoTien, loai, frm.GhiChu, frm.NgayGD);
                    }
                    else // Cập nhật
                    {
                        int maGiaoDich = Convert.ToInt32(dong["Mã Giao Dịch"]);
                        _dichVuNghiepVu.SuaGiaoDich(maGiaoDich, frm.HangMuc, frm.SoTien, loai, frm.GhiChu, frm.NgayGD);
                    }

                    await TaiDuLieu(); // Tải lại dữ liệu
                    MessageBox.Show("Dữ liệu đã được lưu cục bộ. Sẽ được đồng bộ tự động.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi khi xử lý giao dịch {loai}: {ex.Message}");
                MessageBox.Show($"Lỗi khi xử lý giao dịch: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dichVuNghiepVu.BatDauBoDemGioDongBo();
            }
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            try
            {
                if (!HoTroMang.KiemTraKetNoiInternet())
                {
                    MessageBox.Show("Không có kết nối Internet.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Text = "Đang đồng bộ... (vui lòng chờ)";
                btnSync.Enabled = false;

                bool thanhCong = await _dichVuNghiepVu.ThucHienDongBoDuLieuAsync(isManual: true);

                if (thanhCong)
                    MessageBox.Show("Đồng bộ thủ công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Đồng bộ thủ công thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi đồng bộ thủ công: {ex.Message}");
                MessageBox.Show($"Lỗi khi đồng bộ thủ công: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Text = "Quản lý giao dịch";
                btnSync.Enabled = true;
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            await XuLyThemSuaGiaoDich("Thu");
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGiaoDich.CurrentRow != null)
            {
                DataRow dong = ((DataRowView)dgvGiaoDich.CurrentRow.DataBoundItem).Row;
                await XuLyThemSuaGiaoDich("Thu", dong);
            }
        }


        private async void btnThemChi_Click(object sender, EventArgs e)
        {
            await XuLyThemSuaGiaoDich("Chi");
        }

        private async void btnSuaChi_Click(object sender, EventArgs e)
        {
            if (dgvGiaoDichChi.CurrentRow != null)
            {
                DataRow dong = ((DataRowView)dgvGiaoDichChi.CurrentRow.DataBoundItem).Row;
                await XuLyThemSuaGiaoDich("Chi", dong);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            await XuLyXoaGiaoDich(dgvGiaoDich);
        }
        private async void btnXoaChi_Click(object sender, EventArgs e)
        {
            await XuLyXoaGiaoDich(dgvGiaoDichChi);
        }

        private async Task XuLyXoaGiaoDich(DataGridView luoiDuLieu)
        {
            if (luoiDuLieu.CurrentRow == null) return;

            DataRow dong = ((DataRowView)luoiDuLieu.CurrentRow.DataBoundItem).Row;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dichVuNghiepVu.DungBoDemGioDongBo();
                    int maGiaoDich = Convert.ToInt32(dong["Mã Giao Dịch"]);

                    _dichVuNghiepVu.XoaGiaoDich(maGiaoDich);

                    await TaiDuLieu();
                    MessageBox.Show("Giao dịch đã được đánh dấu xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Lỗi khi xóa giao dịch: {ex.Message}");
                    MessageBox.Show($"Lỗi khi xóa giao dịch: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    _dichVuNghiepVu.BatDauBoDemGioDongBo();
                }
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}