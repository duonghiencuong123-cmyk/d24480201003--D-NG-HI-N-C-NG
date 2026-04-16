using System;
using System.Data;
using System.Windows.Forms;

namespace d24480201003__DƯƠNG_HIỂN_CƯỜNG
{
    public partial class Form1 : Form
    {
        private KetNoi db;
        private bool isEditMode = false;

        public Form1()
        {
            InitializeComponent();
            db = new KetNoi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            UpdateStatus("Ứng dụng đã khởi động");
        }

        private void LoadData()
        {
            try
            {
                UpdateStatus("Đang tải dữ liệu...");
                string query = "SELECT MaSP, TenSP, SoLuong FROM SANPHAM ORDER BY MaSP";
                DataTable dt = db.ExecuteQuery(query);
                
                if (dt != null)
                {
                    dgvData.DataSource = dt;
                    UpdateStatus($"Tải thành công: {dt.Rows.Count} sản phẩm");
                }
                else
                {
                    UpdateStatus("Lỗi khi tải dữ liệu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
                UpdateStatus("Lỗi: " + ex.Message);
            }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvData.Rows[e.RowIndex];
                    txtMaSP.Text = row.Cells["MaSP"].Value?.ToString() ?? "";
                    txtTenSP.Text = row.Cells["TenSP"].Value?.ToString() ?? "";
                    txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString() ?? "";
                    isEditMode = true;
                    UpdateStatus($"Chọn sản phẩm: {txtMaSP.Text}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput(true))
            {
                try
                {
                    UpdateStatus("Đang thêm sản phẩm...");
                    string query = $"INSERT INTO SANPHAM (MaSP, TenSP, SoLuong) VALUES ('{EscapeString(txtMaSP.Text)}', N'{EscapeString(txtTenSP.Text)}', {txtSoLuong.Text})";
                    
                    if (db.ExecuteNonQuery(query))
                    {
                        MessageBox.Show("Thêm sản phẩm thành công!", "Thành công");
                        LoadData();
                        ClearForm();
                        UpdateStatus("Thêm sản phẩm thành công");
                    }
                    else
                    {
                        UpdateStatus("Lỗi khi thêm sản phẩm");
                        MessageBox.Show("Lỗi khi thêm sản phẩm", "Lỗi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
                    UpdateStatus("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa", "Thông báo");
                return;
            }

            if (ValidateInput(false))
            {
                try
                {
                    UpdateStatus("Đang cập nhật sản phẩm...");
                    string query = $"UPDATE SANPHAM SET TenSP = N'{EscapeString(txtTenSP.Text)}', SoLuong = {txtSoLuong.Text} WHERE MaSP = '{txtMaSP.Text}'";
                    
                    if (db.ExecuteNonQuery(query))
                    {
                        MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công");
                        LoadData();
                        ClearForm();
                        UpdateStatus("Cập nhật sản phẩm thành công");
                    }
                    else
                    {
                        UpdateStatus("Lỗi khi cập nhật sản phẩm");
                        MessageBox.Show("Lỗi khi cập nhật sản phẩm", "Lỗi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
                    UpdateStatus("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa", "Thông báo");
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm '{txtMaSP.Text}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    UpdateStatus("Đang xóa sản phẩm...");
                    string query = $"DELETE FROM SANPHAM WHERE MaSP = '{txtMaSP.Text}'";
                    
                    if (db.ExecuteNonQuery(query))
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thành công");
                        LoadData();
                        ClearForm();
                        UpdateStatus("Xóa sản phẩm thành công");
                    }
                    else
                    {
                        UpdateStatus("Lỗi khi xóa sản phẩm");
                        MessageBox.Show("Lỗi khi xóa sản phẩm", "Lỗi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
                    UpdateStatus("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearForm();
            UpdateStatus("Tải lại dữ liệu");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            UpdateStatus("Xóa dữ liệu trên form");
        }

        private void ClearForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtSoLuong.Clear();
            isEditMode = false;
            txtMaSP.Focus();
        }

        private bool ValidateInput(bool isAdding)
        {
            if (isAdding && string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm", "Cảnh báo");
                txtMaSP.Focus();
                return false;
            }

            if (txtMaSP.Text.Length > 6)
            {
                MessageBox.Show("Mã sản phẩm không được vượt quá 6 ký tự", "Cảnh báo");
                txtMaSP.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm", "Cảnh báo");
                txtTenSP.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng", "Cảnh báo");
                txtSoLuong.Focus();
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương", "Cảnh báo");
                txtSoLuong.Clear();
                txtSoLuong.Focus();
                return false;
            }

            return true;
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        private string EscapeString(string text)
        {
            return text.Replace("'", "''");
        }
    }
}
