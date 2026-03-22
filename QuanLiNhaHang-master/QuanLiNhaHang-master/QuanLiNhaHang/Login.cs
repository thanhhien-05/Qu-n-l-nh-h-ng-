using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace QuanLiNhaHang
{
    public partial class Login : Form
    {
        private string currentUserRole;

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e) { }

        // 🔵 XỬ LÝ ĐĂNG NHẬP
        private void LoginButton_Click(object sender, EventArgs e)
        {
            string userVal = Username.Text.Trim();
            string passVal = Password.Text.Trim();

            if (string.IsNullOrEmpty(userVal) || string.IsNullOrEmpty(passVal))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!");
                return;
            }

            try
            {
                string sql = "SELECT role FROM users WHERE username = @user AND password = @pass";
                var parameters = new Dictionary<string, object>
                {
                    { "@user", userVal },
                    { "@pass", passVal }
                };

                object roleObj = Database.ExecuteScalar(sql, parameters);

                if (roleObj != null)
                {
                    string role = roleObj.ToString(); // admin | staff

                    MessageBox.Show($"Đăng nhập thành công! Quyền: {role}");

                    this.Hide();

                    // ✅ Phân quyền mở form theo role
                    if (role == "admin")
                    {
                        // Admin → Mở Main.cs
                        Main mainForm = new Main(userVal, role);
                        mainForm.Show();
                        mainForm.FormClosed += (s, args) => this.Close();
                    }
                    else if (role == "staff")
                    {
                        // Truyền thêm userVal và role vào đây
                        Staff staffForm = new Staff(userVal, role);
                        staffForm.Show();
                        staffForm.FormClosed += (s, args) => this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Quyền không hợp lệ!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi MySQL: " + ex.Message);
            }
        }


        // 🔵 XỬ LÝ ĐĂNG KÝ
        private void Register_Click(object sender, EventArgs e)
        {
            string userVal = Username.Text.Trim();
            string passVal = Password.Text.Trim();


            if (string.IsNullOrEmpty(userVal) || string.IsNullOrEmpty(passVal))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = "INSERT INTO users (username, password) VALUES (@user, @pass)";
                var parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    { "@user", userVal },
                    { "@pass", passVal }
                };

                int rowsAffected = Database.ExecuteNonQuery(sql, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa nội dung TextBox
                    Username.Clear();
                    Password.Clear();
                    Username.Focus();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // Trùng username
                {
                    MessageBox.Show("Tên đăng nhập '" + userVal + "' đã tồn tại. Vui lòng chọn tên khác!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
