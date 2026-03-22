namespace QuanLiNhaHang
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label1 = new Label();
            Username = new TextBox();
            label2 = new Label();
            Password = new TextBox();
            LoginButton = new Button();
            Register = new Button();
            button1 = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(46, 240);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 6;
            label1.Text = "Tài khoản";
            // 
            // Username
            // 
            Username.BackColor = Color.FromArgb(45, 66, 91);
            Username.BorderStyle = BorderStyle.None;
            Username.Font = new Font("Segoe UI", 12F);
            Username.ForeColor = Color.White;
            Username.Location = new Point(46, 280);
            Username.Margin = new Padding(3, 4, 3, 4);
            Username.Name = "Username";
            Username.Size = new Size(331, 27);
            Username.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label2.ForeColor = Color.Gainsboro;
            label2.Location = new Point(46, 353);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 5;
            label2.Text = "Mật khẩu";
            // 
            // Password
            // 
            Password.BackColor = Color.FromArgb(45, 66, 91);
            Password.BorderStyle = BorderStyle.None;
            Password.Font = new Font("Segoe UI", 12F);
            Password.ForeColor = Color.White;
            Password.Location = new Point(46, 393);
            Password.Margin = new Padding(3, 4, 3, 4);
            Password.Name = "Password";
            Password.PasswordChar = '●';
            Password.Size = new Size(331, 27);
            Password.TabIndex = 2;
            // 
            // LoginButton
            // 
            LoginButton.BackColor = Color.FromArgb(0, 174, 219);
            LoginButton.Cursor = Cursors.Hand;
            LoginButton.FlatAppearance.BorderSize = 0;
            LoginButton.FlatStyle = FlatStyle.Flat;
            LoginButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            LoginButton.ForeColor = Color.White;
            LoginButton.Location = new Point(46, 473);
            LoginButton.Margin = new Padding(3, 4, 3, 4);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(331, 60);
            LoginButton.TabIndex = 3;
            LoginButton.Text = "ĐĂNG NHẬP";
            LoginButton.UseVisualStyleBackColor = false;
            LoginButton.Click += LoginButton_Click;
            // 
            // Register
            // 
            Register.Cursor = Cursors.Hand;
            Register.FlatAppearance.BorderSize = 0;
            Register.FlatStyle = FlatStyle.Flat;
            Register.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            Register.ForeColor = Color.White;
            Register.Location = new Point(67, 541);
            Register.Margin = new Padding(3, 4, 3, 4);
            Register.Name = "Register";
            Register.Size = new Size(296, 40);
            Register.TabIndex = 4;
            Register.Text = "Chưa có tài khoản? Đăng ký";
            Register.UseVisualStyleBackColor = true;
            Register.Click += Register_Click;
            // 
            // button1
            // 
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(154, 53);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(114, 133);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Location = new Point(46, 313);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 1);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Location = new Point(46, 427);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(331, 1);
            panel2.TabIndex = 0;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 66, 91);
            ClientSize = new Size(434, 667);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(Register);
            Controls.Add(LoginButton);
            Controls.Add(Password);
            Controls.Add(label2);
            Controls.Add(Username);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Nhà Hàng";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Username;
        private Label label2;
        private TextBox Password;
        private Button LoginButton;
        private Button Register;
        private Button button1;
        private Panel panel1; // Đường kẻ trang trí
        private Panel panel2; // Đường kẻ trang trí
    }
}
