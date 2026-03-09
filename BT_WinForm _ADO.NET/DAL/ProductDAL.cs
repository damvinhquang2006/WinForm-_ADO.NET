using System;
using System.Data;
using System.Data.SqlClient;

namespace BT_WinForm__ADO.NET
{
    public class ProductDAL
    {
        string connectionString = "Data Source=DESKTOP-74S139L;Initial Catalog=QuanLyThamMy;Integrated Security=True;TrustServerCertificate=True";

        // Hàm này bốc đúng 50 dòng theo trang, chạy cực nhanh dù có 100 triệu dòng
        public DataTable SearchByPage(string name, int pageNumber, int pageSize)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Sử dụng OFFSET FETCH - Kỹ thuật phân trang chuẩn của SQL Server
                string query = @"SELECT Id, ProductName, Category, Price, Quantity 
                                FROM Products 
                                WHERE ProductName LIKE @name 
                                ORDER BY Id 
                                OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                cmd.Parameters.AddWithValue("@Skip", (pageNumber - 1) * pageSize);
                cmd.Parameters.AddWithValue("@Take", pageSize);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Hàm đếm tổng số để bạn làm thanh phân trang (ví dụ: Trang 1 / 22000)
        public int GetTotalCount(string name)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Products WHERE ProductName LIKE @name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}