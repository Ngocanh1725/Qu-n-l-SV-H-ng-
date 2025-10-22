using Quản_lý_SV__Dũng_;
using Quản_lý_SV_Hưởng;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
 // Đảm bảo using này tồn tại để dùng PasswordHelper và CurrentUser


namespace QuanLySinhVien
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ================== SỬA LỖI ==================
                // 1. Mã hóa mật khẩu người dùng nhập vào
                string hashedPassword = PasswordHelper.HashPassword(password);
                // =============================================

                // 2. Sử dụng UserRepo để kiểm tra đăng nhập và lấy Role
                UserRepo userRepo = new UserRepo();
                // 3. Gửi mật khẩu đã mã hóa đi để so sánh
                string role = userRepo.validateLogin(username, hashedPassword);

                // 4. Kiểm tra kết quả
                if (!string.IsNullOrEmpty(role))
                {
                    // Đăng nhập thành công
                    // 5. Lưu thông tin người dùng vào lớp static
                    CurrentUser.Username = username;
                    CurrentUser.Role = role;

                    // (Tùy chọn: Lấy và lưu MaSV nếu cần)
                    // CurrentUser.MaSV = userRepo.GetMaSV(username); 

                    // 6. Hiển thị thông báo thành công với Role
                    MessageBox.Show($"Đăng nhập thành công - Role: {role}",
                                    "Đăng nhập thành công",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    this.Hide();
                    // 7. Truyền Role cho frmMain
                    frmMain mainForm = new frmMain(role);
                    mainForm.Show();

                    // Xóa mật khẩu khỏi textbox sau khi đăng nhập
                    txtPassword.Clear();
                }
                else
                {
                    // Đăng nhập thất bại
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Thêm xử lý lỗi nếu cột 'Role' không tồn tại trong CSDL
                if (ex.Message.ToLower().Contains("invalid column name 'role'"))
                {
                    MessageBox.Show("Lỗi: Không tìm thấy cột 'Role' trong bảng 'Users'. Vui lòng kiểm tra CSDL.", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // Xử lý lỗi nếu tên bảng 'Users' không đúng
                else if (ex.Message.ToLower().Contains("invalid object name 'users'"))
                {
                    MessageBox.Show("Lỗi: Không tìm thấy bảng 'Users'. Vui lòng kiểm tra CSDL.", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
