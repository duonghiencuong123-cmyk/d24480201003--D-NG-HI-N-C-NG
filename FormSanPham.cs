using System;
using System.Data;
using System.Windows.Forms;

namespace d24480201003__DƯƠNG_HIỂN_CƯỜNG
{
    public partial class FormSanPham : Form
    {
        private KetNoi db;

        public FormSanPham()
        {
            InitializeComponent();
            db = new KetNoi();
            LoadData();
            UpdateStatus("Sẵn sàng");
        }

        private void LoadData()
        {
            try
            {
                UpdateStatus("Đang tải dữ liệu...");
                string query = "SELECT MaSP, TenSP, SoLuong FROM SANPHAM ORDER BY MaSP";
                DataTable dt = db.ExecuteQuery(query);
                dgvData.DataSource = dt;
                UpdateStatus($"Tải xong: {dt?.Rows.Count ?? 0} sản phẩm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi");
                UpdateStatus("Lỗi tải dữ liệu");
            }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dgvData.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString() ?? "";
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString() ?? "";
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString() ?? "";
                UpdateStatus($"Chọn: {txtMaSP.Text}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;
            try
            {
                string sql = $"INSERT INTO SANPHAM (MaSP, TenSP, SoLuong) VALUES ('{EscapeString(txtMaSP.Text)}', N'{EscapeString(txtTenSP.Text)}', {txtSoLuong.Text})";
                if (db.ExecuteNonQuery(sql))
                {
                    MessageBox.Show("Thêm thành công", "Thành công");
                    LoadData();
                    ClearForm();
                }
                else MessageBox.Show("Thêm thất bại", "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message, "Lỗi");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Chọn sản phẩm để sửa", "Thông báo");
                return;
            }
            if (!ValidateInput(false)) return;
            try
            {
                string sql = $"UPDATE SANPHAM SET TenSP = N'{EscapeString(txtTenSP.Text)}', SoLuong = {txtSoLuong.Text} WHERE MaSP = '{EscapeString(txtMaSP.Text)}'";
                if (db.ExecuteNonQuery(sql))
                {
                    MessageBox.Show("Cập nhật thành công", "Thành công");
                    LoadData();
                    ClearForm();
                }
                else MessageBox.Show("Cập nhật thất bại", "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Chọn sản phẩm để xóa", "Thông báo");
                return;
            }
            var r = MessageBox.Show($"Xóa sản phẩm {txtMaSP.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            try
            {
                string sql = $"DELETE FROM SANPHAM WHERE MaSP = '{EscapeString(txtMaSP.Text)}'";
                if (db.ExecuteNonQuery(sql))
                {
                    MessageBox.Show("Xóa thành công", "Thành công");
                    LoadData();
                    ClearForm();
                }
                else MessageBox.Show("Xóa thất bại", "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            UpdateStatus("Tải lại dữ liệu");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtSoLuong.Clear();
            txtMaSP.Focus();
            UpdateStatus("Đã xóa form");
        }

        private bool ValidateInput(bool isAdding)
        {
            if (isAdding && string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Nhập mã sản phẩm", "Cảnh báo");
                txtMaSP.Focus(); return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Nhập tên sản phẩm", "Cảnh báo");
                txtTenSP.Focus(); return false;
            }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên >= 0", "Cảnh báo");
                txtSoLuong.Focus(); return false;
            }
            return true;
        }

        private void UpdateStatus(string msg) => lblStatus.Text = msg;

        private string EscapeString(string s) => s?.Replace("'", "''") ?? "";
    }
}
