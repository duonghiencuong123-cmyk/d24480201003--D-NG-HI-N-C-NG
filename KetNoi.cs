using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace d24480201003__DƯƠNG_HIỂN_CƯỜNG
{
    public class KetNoi
    {
        private string connectionString = @"Server=HIENCUONG2401\MSSQLSERVER01;Database=QLSANPHAM;Integrated Security=true;";
        private SqlConnection connection;

        public KetNoi()
        {
            connection = new SqlConnection(connectionString);
        }

        public SqlConnection GetConnection()
        {
            return connection;
        }

        public bool OpenConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
                return false;
            }
        }

        public bool CloseConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi đóng kết nối: " + ex.Message);
                return false;
            }
        }

        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message);
                return null;
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool ExecuteNonQuery(string query)
        {
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message);
                return false;
            }
            finally
            {
                CloseConnection();
            }
        }

        public object ExecuteScalar(string query)
        {
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, connection);
                return cmd.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return null;
            }
            finally
            {
                CloseConnection();
            }
        }
    }
}