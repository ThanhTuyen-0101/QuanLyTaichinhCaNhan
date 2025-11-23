using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyNganSach
{
    public partial class frmNganSach : Form
    {
        private readonly DichVuNghiepVuNganSach _dichVuNghiepVu;
        private int _maTaiKhoan;

        public frmNganSach(int maTaiKhoan)
        {
            InitializeComponent();
            _maTaiKhoan = maTaiKhoan;

            // Khởi tạo lớp nghiệp vụ thay vì DatabaseConnection
            // db = new DatabaseConnection(); // <-- BỊ XÓA
            _dichVuNghiepVu = new DichVuNghiepVuNganSach(_maTaiKhoan); // <-- THÊM MỚI

            cboNganSachHangMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            InitializeDataGridView();

            // Đổi tên hàm và gọi hàm đã tái cấu trúc
            TaiHangMuc();
            TaiNganSach();

            dgvNganSach.DataError += dgvNganSach_DataError;
            dgvNganSach.SelectionChanged += dgvNganSach_SelectionChanged;
        }

        private void InitializeDataGridView()
        {
            try
            {
                
                dgvNganSach.Columns.Clear();
                dgvNganSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNganSach.AllowUserToAddRows = false;
                dgvNganSach.ReadOnly = true;

                var colMaNganSach = new DataGridViewTextBoxColumn { Name = "MaNganSach", HeaderText = "Mã Ngân Sách", DataPropertyName = "MaNganSach", FillWeight = 5 };
                var colTenHangMuc = new DataGridViewTextBoxColumn { Name = "TenHangMuc", HeaderText = "Tên Hạng Mục", DataPropertyName = "TenHangMuc", FillWeight = 20 };
                colTenHangMuc.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                var colSoTienNganSach = new DataGridViewTextBoxColumn { Name = "SoTienNganSach", HeaderText = "Số Tiền", DataPropertyName = "SoTienNganSach", FillWeight = 20 };
                var colThoiGianBatDau = new DataGridViewTextBoxColumn { Name = "ThoiGianBatDau", HeaderText = "Ngày Bắt Đầu", DataPropertyName = "ThoiGianBatDau", FillWeight = 20 };
                var colThoiGianKetThuc = new DataGridViewTextBoxColumn { Name = "ThoiGianKetThuc", HeaderText = "Ngày Kết Thúc", DataPropertyName = "ThoiGianKetThuc", FillWeight = 20 };
                var colTienDo = new DataGridViewProgressColumn { Name = "TienDo", HeaderText = "Tiến Độ", DataPropertyName = "TienDo", FillWeight = 15 };
                colTienDo.MinimumWidth = 120;
                colTienDo.Width = 180;
                dgvNganSach.Columns.AddRange(new DataGridViewColumn[] { colMaNganSach, colTenHangMuc, colSoTienNganSach, colThoiGianBatDau, colThoiGianKetThuc, colTienDo });

                dgvChiTiet.Columns.Clear();
                dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvChiTiet.ReadOnly = true;
                dgvChiTiet.AllowUserToAddRows = false;

                var colChiTietMaGiaoDich = new DataGridViewTextBoxColumn { Name = "MaGiaoDich", HeaderText = "Mã Giao Dịch", DataPropertyName = "MaGiaoDich", FillWeight = 5 };
                var colChiTietTenHangMuc = new DataGridViewTextBoxColumn { Name = "TenHangMuc", HeaderText = "Hạng Mục", DataPropertyName = "TenHangMuc", FillWeight = 20 };
                colChiTietTenHangMuc.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                var colSoTienChi = new DataGridViewTextBoxColumn { Name = "SoTienChi", HeaderText = "Số Tiền Chi", DataPropertyName = "SoTienChi", FillWeight = 20 };
                var colChiTietTienDo = new DataGridViewProgressColumn { Name = "TienDo", HeaderText = "Tiến Độ (%)", DataPropertyName = "TienDo", FillWeight = 20 };
                colChiTietTienDo.MinimumWidth = 120;
                colChiTietTienDo.Width = 180;
                var colNgayGiaoDich = new DataGridViewTextBoxColumn { Name = "NgayGiaoDich", HeaderText = "Ngày Giao Dịch", DataPropertyName = "NgayGiaoDich", FillWeight = 15 };
                var colGhiChu = new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi Chú", DataPropertyName = "GhiChu", FillWeight = 20 };
                colGhiChu.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colChiTietMaGiaoDich, colChiTietTenHangMuc, colSoTienChi, colChiTietTienDo, colNgayGiaoDich, colGhiChu });

                dgvNganSach.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvChiTiet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo DataGridView: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void TaiHangMuc() 
        {
            try
            {
                cboNganSachHangMuc.Items.Clear();
                cboNganSachHangMuc.Items.Add(new ComboBoxItem("Tổng Quát", "TongQuat", true));

               
                DataTable dt = _dichVuNghiepVu.TaiDanhSachHangMuc();

                foreach (DataRow row in dt.Rows)
                {
                    cboNganSachHangMuc.Items.Add(new ComboBoxItem(
                        row["TenHangMuc"].ToString(),
                        row["MaHangMuc"].ToString(),
                        false
                    ));
                }

                cboNganSachHangMuc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách hạng mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void TaiNganSach() 
        {
            try
            {
               
                DataTable dt = _dichVuNghiepVu.TaiDanhSachNganSach();

                dgvNganSach.DataSource = dt;
                if (dgvNganSach.Columns.Contains("TienDo"))
                {
                    dgvNganSach.InvalidateColumn(dgvNganSach.Columns["TienDo"].Index);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách ngân sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     
        private void TaiChiTietNganSachTongQuat(int maNganSach, DateTime thoiGianBatDau, DateTime thoiGianKetThuc, decimal soTienNganSach)
        {
            try
            {
                
                DataTable dt = _dichVuNghiepVu.TaiChiTietNganSachTongQuat(thoiGianBatDau, thoiGianKetThuc, soTienNganSach);

                dgvChiTiet.DataSource = dt;
                if (dgvChiTiet.Columns.Contains("TienDo"))
                {
                    dgvChiTiet.InvalidateColumn(dgvChiTiet.Columns["TienDo"].Index);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải chi tiết ngân sách Tổng Quát: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvChiTiet.DataSource = null;
            }
        }

       
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (!ValidateInput()) return;
              
                ComboBoxItem selectedItem = (ComboBoxItem)cboNganSachHangMuc.SelectedItem;
                decimal soTien = decimal.Parse(txtSoTien.Text);
                DateTime batDau = dtpThoiGianBatDau.Value;
                DateTime ketThuc = dtpThoiGianKetThuc.Value;

                string message;
                bool success = _dichVuNghiepVu.ThemNganSach(selectedItem, soTien, batDau, ketThuc, out message);

                if (success)
                {
                    TaiNganSach(); // Tải lại dữ liệu
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm ngân sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (dgvNganSach.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một ngân sách để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!ValidateInput()) return;

                int maNganSach = Convert.ToInt32(dgvNganSach.SelectedRows[0].Cells["MaNganSach"].Value);
                ComboBoxItem selectedItem = (ComboBoxItem)cboNganSachHangMuc.SelectedItem;
                decimal soTien = decimal.Parse(txtSoTien.Text);
                DateTime batDau = dtpThoiGianBatDau.Value;
                DateTime ketThuc = dtpThoiGianKetThuc.Value;

                string message;
                bool success = _dichVuNghiepVu.SuaNganSach(maNganSach, selectedItem, soTien, batDau, ketThuc, out message);

             
                if (success)
                {
                    TaiNganSach();
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa ngân sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (dgvNganSach.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một ngân sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa ngân sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    
                    int maNganSach = Convert.ToInt32(dgvNganSach.SelectedRows[0].Cells["MaNganSach"].Value);
                    string message;
                    bool success = _dichVuNghiepVu.XoaNganSach(maNganSach, out message);

                    if (success)
                    {
                        TaiNganSach();
                        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa ngân sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNganSach_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvNganSach.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgvNganSach.SelectedRows[0];
                    string tenHangMuc = row.Cells["TenHangMuc"].Value.ToString();
                    txtSoTien.Text = row.Cells["SoTienNganSach"].Value.ToString();
                    dtpThoiGianBatDau.Value = Convert.ToDateTime(row.Cells["ThoiGianBatDau"].Value);
                    dtpThoiGianKetThuc.Value = Convert.ToDateTime(row.Cells["ThoiGianKetThuc"].Value);

                    foreach (ComboBoxItem item in cboNganSachHangMuc.Items)
                    {
                        if (item.DisplayText == tenHangMuc)
                        {
                            cboNganSachHangMuc.SelectedItem = item;
                            break;
                        }
                    }

                    if (tenHangMuc == "Tổng Quát")
                    {
                        int maNganSach = Convert.ToInt32(row.Cells["MaNganSach"].Value);
                        decimal soTienNganSach = Convert.ToDecimal(row.Cells["SoTienNganSach"].Value);
                        TaiChiTietNganSachTongQuat(maNganSach, dtpThoiGianBatDau.Value, dtpThoiGianKetThuc.Value, soTienNganSach);
                    }
                    else
                    {
                        dgvChiTiet.DataSource = null;
                    }
                }
                else
                {
                    dgvChiTiet.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn ngân sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvChiTiet.DataSource = null;
            }
        }


        private void dgvNganSach_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
            MessageBox.Show($"Lỗi dữ liệu tại cột {dgvNganSach.Columns[e.ColumnIndex].HeaderText}, dòng {e.RowIndex + 1}: {e.Exception.Message}", "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtSoTien.Text) || !decimal.TryParse(txtSoTien.Text, out decimal soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpThoiGianBatDau.Value > dtpThoiGianKetThuc.Value)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboNganSachHangMuc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại ngân sách hoặc hạng mục!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}