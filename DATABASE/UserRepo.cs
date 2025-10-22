
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quản_lý_SV_Hưởng.Databases;

namespace Ứng_dụng_QLSV.Database
{
    internal class UserRepo
    {
        //Lấy ra cái role của users đăng nhập vào hệ thống
        // ================== SỬA LỖI ==================
        // Đổi tên tham số 'password' thành 'hashedPassword' để rõ nghĩa hơn
        public string validateLogin(string username = "", string hashedPassword = "")
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();//Mở kết nối

                // Sửa đổi truy vấn để lấy 'Role' từ bảng 'Users'
                // (Giả định bảng của bạn là 'Users' và có các cột 'Username', 'PasswordHash', 'Role', 'TrangThai')
                string sql = @"Select Role from Users where";

                // ================== SỬA LỖI ==================
                // So sánh 'PasswordHash' trong CSDL với '@hashedPassword' được truyền vào
                sql += @" Username = @username and PasswordHash = @hashedPassword and TrangThai = 1";
                // =============================================

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    // ================== SỬA LỖI ==================
                    // Gán giá trị cho tham số '@hashedPassword'
                    cmd.Parameters.AddWithValue("@hashedPassword", hashedPassword);
                    // =============================================
                    object result = cmd.ExecuteScalar();
                    return result?.ToString(); // Trả về Role (dưới dạng string) hoặc null nếu không tìm thấy
                }
            }
        }

        // (Tùy chọn) Bạn có thể thêm hàm này nếu cần lấy MaSV
        /*
        public string GetMaSV(string username)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                // Giả sử có cột 'MaSV' liên kết với 'Username' trong bảng 'Users'
                string sql = "SELECT MaSV FROM Users WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    object result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
        */
    }
}
