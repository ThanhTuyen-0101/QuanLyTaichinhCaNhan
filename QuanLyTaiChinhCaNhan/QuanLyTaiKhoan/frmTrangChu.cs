using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyTaiChinh;
using QuanLyNganSach;
using QuanLyGiaoDich;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmTrangChu : Form
    {
        private int _maTaiKhoan;

        // Thêm các lớp nghiệp vụ
        private readonly DichVuNghiepVuTaiKhoan _dichVuNghiepVuTaiKhoan;
        private readonly DichVuNghiepVuBaoCao _dichVuNghiepVuBaoCao;

        public frmTrangChu(int maTaiKhoan)
        {
            InitializeComponent();
            _maTaiKhoan = maTaiKhoan;

            // Khởi tạo các lớp nghiệp vụ
            _dichVuNghiepVuTaiKhoan = new DichVuNghiepVuTaiKhoan();
            _dichVuNghiepVuBaoCao = new DichVuNghiepVuBaoCao(_maTaiKhoan);

            ToolTip1.SetToolTip(btnImageRefresh, "Tải lại trang");
            LoadData();
        }

        private void WelcomeUser(object sender, EventArgs e)
        {
            try
            {
                lblWelcomeUser.Text = _dichVuNghiepVuTaiKhoan.LayLoiChao(_maTaiKhoan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tên người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSummaryData()
        {
            try
            {
                var (tongThu, tongChi) = _dichVuNghiepVuBaoCao.TaiDuLieuTongQuan();
                lblTongThu.Text = tongThu;
                lblTongChi.Text = tongChi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu tổng quan: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChartData()
        {
            chtThuChi.Series.Clear();
            int currentMonth = DateTime.Now.Month;
            int previousMonth = DateTime.Now.AddMonths(-1).Month;
            int currentYear = DateTime.Now.Year;

            Series seriesCurrentMonthThu = new Series($"Thu - Tháng {currentMonth}/{currentYear}") { ChartType = SeriesChartType.Column };
            Series seriesCurrentMonthChi = new Series($"Chi - Tháng {currentMonth}/{currentYear}") { ChartType = SeriesChartType.Column };
            Series seriesPreviousMonthThu = new Series($"Thu - Tháng {previousMonth}/{currentYear}") { ChartType = SeriesChartType.Column };
            Series seriesPreviousMonthChi = new Series($"Chi - Tháng {previousMonth}/{currentYear}") { ChartType = SeriesChartType.Column };

            bool hasData = false;
            try
            {
                var (thuCurrent, chiCurrent, thuPrevious, chiPrevious) = _dichVuNghiepVuBaoCao.TaiDuLieuBieuDo();

                if (thuCurrent > 0 || chiCurrent > 0 || thuPrevious > 0 || chiPrevious > 0) hasData = true;

                seriesCurrentMonthThu.Points.AddXY(2, thuCurrent);
                seriesCurrentMonthChi.Points.AddXY(2, chiCurrent);
                seriesPreviousMonthThu.Points.AddXY(1, thuPrevious);
                seriesPreviousMonthChi.Points.AddXY(1, chiPrevious);

                chtThuChi.Series.Add(seriesCurrentMonthThu);
                chtThuChi.Series.Add(seriesCurrentMonthChi);
                chtThuChi.Series.Add(seriesPreviousMonthThu);
                chtThuChi.Series.Add(seriesPreviousMonthChi);

                chtThuChi.ChartAreas[0].AxisX.Title = "Tháng";
                chtThuChi.ChartAreas[0].AxisY.Title = "Số tiền (VND)";
                chtThuChi.ChartAreas[0].AxisX.CustomLabels.Clear();
                chtThuChi.ChartAreas[0].AxisX.CustomLabels.Add(new CustomLabel(0.5, 1.5, "Tháng " + previousMonth, 0, LabelMarkStyle.None));
                chtThuChi.ChartAreas[0].AxisX.CustomLabels.Add(new CustomLabel(1.5, 2.5, "Tháng " + currentMonth, 0, LabelMarkStyle.None));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu biểu đồ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!hasData)
            {
                chtThuChi.Hide();
                lblChartText.Text = "Chưa đủ dữ liệu để hiện biểu đồ";
                lblChartText.Visible = true;
            }
            else
            {
                chtThuChi.Show();
                lblChartText.Visible = false;
            }
        }

        private void LoadRecentTransactions()
        {
            dgvGiaoDichGanDay.Rows.Clear();
            try
            {
                DataTable dt = _dichVuNghiepVuBaoCao.TaiGiaoDichGanDay();

                foreach (DataRow reader in dt.Rows)
                {
                    dgvGiaoDichGanDay.Rows.Add(
                        Convert.ToDateTime(reader["NgayGiaoDich"]).ToString("dd/MM/yyyy"),
                        reader["GhiChu"].ToString(),
                        reader["LoaiGiaoDich"].ToString(),
                        reader["TenHangMuc"].ToString(),
                        Convert.ToDecimal(reader["SoTien"]).ToString("N0") + " VND"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giao dịch: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBudgetProgress()
        {
            try
            {
                var (phanTram, thongBao) = _dichVuNghiepVuBaoCao.TaiTienDoNganSach();

                lblThongBaoNganSach.Text = thongBao;
                prgNganSach.Maximum = 100;
                prgNganSach.Value = phanTram;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tiến trình ngân sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            WelcomeUser(this, EventArgs.Empty);
            LoadSummaryData();
            LoadChartData();
            LoadRecentTransactions();
            LoadBudgetProgress();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có muốn đăng xuất?", "Đăng xuất?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (r == DialogResult.Yes)
            {
                frmXacThuc xacThucForm = new frmXacThuc();
                xacThucForm.Show();
                this.Close();
            }
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            frmThongTinCaNhan thongTinForm = new frmThongTinCaNhan(_maTaiKhoan);
            thongTinForm.ShowDialog();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text) || txtSearch.Text == "Nhập từ khóa...")
            {
                MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmTimKiem timKiemForm = new frmTimKiem(_maTaiKhoan, txtSearch.Text.Trim());
            timKiemForm.ShowDialog();
        }

        private void btnHangMuc_Click(object sender, EventArgs e)
        {
            frmQuanLyHangMuc hanhMucForm = new frmQuanLyHangMuc(_maTaiKhoan);
            hanhMucForm.ShowDialog();

        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            frmTaoBaoCao form = new frmTaoBaoCao(_maTaiKhoan); // Truyền _maTaiKhoan
            form.ShowDialog();
        }

        private void btnNganSach_Click(object sender, EventArgs e)
        {
            frmNganSach nganSachform = new frmNganSach(_maTaiKhoan);
            nganSachform.ShowDialog();

        }

        private void btnGiaoDich_Click(object sender, EventArgs e)
        {
            frmQuanLyGiaoDich giaoDichForm = new frmQuanLyGiaoDich(_maTaiKhoan);
            giaoDichForm.ShowDialog();

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe form = new frmThongKe(_maTaiKhoan); // Truyền _maTaiKhoan
            form.ShowDialog();
        }

        private void linklblChiTietGiaoDich_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmQuanLyGiaoDich giaoDichForm = new frmQuanLyGiaoDich(_maTaiKhoan);
            giaoDichForm.ShowDialog();

        }


        private void linklblChiTietNganSach_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmNganSach nganSachForm = new frmNganSach(_maTaiKhoan);
            nganSachForm.ShowDialog();
        }

        private void btnImageRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}