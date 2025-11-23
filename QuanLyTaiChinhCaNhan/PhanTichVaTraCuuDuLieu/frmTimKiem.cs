
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTaiChinhCaNhan
{
    public partial class frmTimKiem : Form
    {
        // Ghi chú Refactoring: [Replace Temp with Query] Loại bỏ _maTaiKhoan và chuoiketnoi khỏi Form
        private readonly NghiepVuPhanTichTraCuu _nghiepVu;
        private readonly string _initialKeyword;

        public frmTimKiem(int maTaiKhoan, string initialKeyword)
        {
            InitializeComponent();
            _nghiepVu = new NghiepVuPhanTichTraCuu(maTaiKhoan);
            _initialKeyword = initialKeyword ?? "";
            LoadLoaiGiaoDich();
            LoadHangMuc();
            SetInitialControl(); // Ghi chú: Xóa tham số _initialKeyword khỏi hàm
            LoadInitialData();
        }
        // Ghi chú Refactoring: [Move Method] 1 lần. Chuyển logic SQL và try-catch sang lớp nghiệp vụ
        private void LoadLoaiGiaoDich()
        {
            try
            {
                DataTable dt = _nghiepVu.LoadOptions("LoaiGiaoDich");
                cbLoaiGiaoDich.Items.Clear();
                cbLoaiGiaoDich.Items.Add("");
                foreach (DataRow row in dt.Rows)
                {
                    cbLoaiGiaoDich.Items.Add(row["LoaiGiaoDich"].ToString());
                }
            }
            catch (Exception ex)
            {
                string errorMessage;
                if (ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }
                else
                {
                    errorMessage = ex.Message;
                }
                MessageBox.Show("Lỗi khi tải loại giao dịch: " + errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ghi chú Refactoring: [Move Method] 1 lần. Chuyển logic SQL và try-catch sang lớp nghiệp vụ
        private void LoadHangMuc()
        {
            try
            {
                DataTable dt = _nghiepVu.LoadOptions("HangMuc");
                cbTenHangMuc.Items.Clear();
                cbTenHangMuc.Items.Add("");
                foreach (DataRow row in dt.Rows)
                {
                    cbTenHangMuc.Items.Add(row["TenHangMuc"].ToString());
                }
            }
            catch (Exception ex)
            {
                string errorMessage;
                if (ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }
                else
                {
                    errorMessage = ex.Message;
                }

                MessageBox.Show("Lỗi khi tải hạng mục: " + errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ghi chú Refactoring: [Extract Method] 1 lần. Tách khối nạp dữ liệu vào DataGridView
        private void PopulateDataGrid(DataTable dt)
        {
            dgvKetQua.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                dgvKetQua.Rows.Add(
                    row["NgayGiaoDich"].ToString(),
                    row["GhiChu"].ToString(),
                    row["LoaiGiaoDich"].ToString(),
                    row["TenHangMuc"].ToString(),
                    Convert.ToDecimal(row["SoTien"]).ToString("N0") + " VND"
                );
            }
        }

        // Ghi chú Refactoring: [Move Method] 1 lần. Logic SQL và xây dựng query đã chuyển ra ngoài
        // Ghi chú Refactoring: [Delegate Method] 1 lần. Ủy quyền xây dựng query tìm kiếm ban đầu
        // Ghi chú Refactoring: [Delegate Method] 1 lần. Ủy quyền thực thi query
        // Trong frmTimKiem.cs (Sau khi Refactoring)

        private void LoadInitialData()
        {
            try
            {
                var (query, parameters) = _nghiepVu.BuildFilterQuery(
                    _initialKeyword, keyword: "",
                    tuNgay: DateTime.MinValue, denNgay: DateTime.MinValue,
                    loaiGiaoDich: "", tenHangMuc: "",
                    tuSoTien: 0, denSoTien: 1000000000,
                    isInitialLoad: true);
                DataTable dt = _nghiepVu.ExecuteQuery(query, parameters);
                PopulateDataGrid(dt);

                if (dgvKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy giao dịch nào với từ khóa: " + _initialKeyword,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                string errorMessage;
                if (ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }
                else
                {
                    errorMessage = ex.Message;
                }

                MessageBox.Show("Lỗi khi tải dữ liệu giao dịch: " + errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ghi chú Refactoring: [Move Method] 1 lần. Chuyển logic BuildFilterQuery ra ngoài
        // Hàm BuildFilterQuery() bị xóa
        private void btnFilter_Click(object sender, EventArgs e)
        {
            // Ghi chú Refactoring: [Extract Method] 1 lần. Giữ lại Validation UI
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FilterData();
        }
        private void FilterData()
        {
            try
            {
                var (query, parameters) = _nghiepVu.BuildFilterQuery(
                   initialKeyword: "", keyword: txtKeyword.Text,
                   tuNgay: dtpTuNgay.Value, denNgay: dtpDenNgay.Value,
                   loaiGiaoDich: cbLoaiGiaoDich.Text, tenHangMuc: cbTenHangMuc.Text,
                   tuSoTien: nudTuSoTien.Value, denSoTien: nudDenSoTien.Value,
                   isInitialLoad: false);
                DataTable dt = _nghiepVu.ExecuteQuery(query, parameters);
                PopulateDataGrid(dt);
                if (dgvKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy giao dịch nào theo bộ lọc hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                string errorMessage;
                if (ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }
                else
                {
                    errorMessage = ex.Message;
                }

                MessageBox.Show("Lỗi khi lọc dữ liệu: " + errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Ghi chú Refactoring: [Extract Method] 1 lần. Tách logic thiết lập UI
        private void SetInitialControl()
        {
            txtKeyword.Text = "";
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            cbLoaiGiaoDich.SelectedIndex = 0;
            cbTenHangMuc.SelectedIndex = 0;
            nudTuSoTien.Value = 0;
            nudDenSoTien.Value = 1000000000;
        }

        // Ghi chú Refactoring: Xóa tham số keyword khỏi SetInitialControl()

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Ghi chú Refactoring: [Extract Method] 1 lần. Gộp logic khởi tạo lại
            LoadInitialData();
            SetInitialControl();
        }


        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {

        }
    }
}