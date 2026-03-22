
namespace QuanLiNhaHang
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new FlowLayoutPanel();
            AddTableButton = new Button();
            DeleteTableButton = new Button();
            ThemBaninput = new MaskedTextBox();
            Locationinput = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            ThemMonButton = new Button();
            XoaMonButton = new Button();
            ThemMoninput = new MaskedTextBox();
            label3 = new Label();
            label4 = new Label();
            Priceinput = new TextBox();
            XuatDoanhThu = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = SystemColors.GradientInactiveCaption;
            flowLayoutPanel1.Location = new Point(12, 156);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(325, 725);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // AddTableButton
            // 
            AddTableButton.BackColor = Color.LawnGreen;
            AddTableButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            AddTableButton.Location = new Point(12, 85);
            AddTableButton.Name = "AddTableButton";
            AddTableButton.Size = new Size(142, 63);
            AddTableButton.TabIndex = 3;
            AddTableButton.Text = "Thêm bàn";
            AddTableButton.UseVisualStyleBackColor = false;
            AddTableButton.Click += AddTableButton_Click;
            // 
            // DeleteTableButton
            // 
            DeleteTableButton.BackColor = Color.LawnGreen;
            DeleteTableButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DeleteTableButton.Location = new Point(182, 85);
            DeleteTableButton.Name = "DeleteTableButton";
            DeleteTableButton.Size = new Size(155, 64);
            DeleteTableButton.TabIndex = 5;
            DeleteTableButton.Text = "Xóa Bàn";
            DeleteTableButton.UseVisualStyleBackColor = false;
            DeleteTableButton.Click += DeleteTableButton_Click;
            // 
            // ThemBaninput
            // 
            ThemBaninput.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ThemBaninput.Location = new Point(12, 37);
            ThemBaninput.Name = "ThemBaninput";
            ThemBaninput.Size = new Size(142, 43);
            ThemBaninput.TabIndex = 10;
            ThemBaninput.MaskInputRejected += maskedThemBaninput_MaskInputRejected;
            // 
            // Locationinput
            // 
            Locationinput.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Locationinput.Location = new Point(182, 37);
            Locationinput.Name = "Locationinput";
            Locationinput.Size = new Size(155, 43);
            Locationinput.TabIndex = 11;
            Locationinput.MaskInputRejected += maskedThemViTriinput_MaskInputRejected;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(26, 3);
            label1.Name = "label1";
            label1.Size = new Size(98, 31);
            label1.TabIndex = 12;
            label1.Text = "Tên Bàn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(205, 3);
            label2.Name = "label2";
            label2.Size = new Size(69, 31);
            label2.TabIndex = 13;
            label2.Text = "Vị Trí";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.BackColor = SystemColors.GradientInactiveCaption;
            flowLayoutPanel2.Location = new Point(401, 156);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(325, 725);
            flowLayoutPanel2.TabIndex = 3;
            // 
            // ThemMonButton
            // 
            ThemMonButton.BackColor = Color.LawnGreen;
            ThemMonButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ThemMonButton.Location = new Point(401, 86);
            ThemMonButton.Name = "ThemMonButton";
            ThemMonButton.Size = new Size(142, 64);
            ThemMonButton.TabIndex = 14;
            ThemMonButton.Text = "Thêm món";
            ThemMonButton.UseVisualStyleBackColor = false;
            ThemMonButton.Click += ThemMonButton_Click;
            // 
            // XoaMonButton
            // 
            XoaMonButton.BackColor = Color.LawnGreen;
            XoaMonButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            XoaMonButton.Location = new Point(571, 86);
            XoaMonButton.Name = "XoaMonButton";
            XoaMonButton.Size = new Size(155, 64);
            XoaMonButton.TabIndex = 15;
            XoaMonButton.Text = "Xóa Món";
            XoaMonButton.UseVisualStyleBackColor = false;
            XoaMonButton.Click += XoaMonButton_Click;
            // 
            // ThemMoninput
            // 
            ThemMoninput.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ThemMoninput.Location = new Point(401, 37);
            ThemMoninput.Name = "ThemMoninput";
            ThemMoninput.Size = new Size(142, 43);
            ThemMoninput.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(425, 3);
            label3.Name = "label3";
            label3.Size = new Size(107, 31);
            label3.TabIndex = 18;
            label3.Text = "Tên Món";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(593, 3);
            label4.Name = "label4";
            label4.Size = new Size(101, 31);
            label4.TabIndex = 19;
            label4.Text = "Giá Tiền";
            // 
            // Priceinput
            // 
            Priceinput.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Priceinput.Location = new Point(571, 37);
            Priceinput.Name = "Priceinput";
            Priceinput.Size = new Size(155, 43);
            Priceinput.TabIndex = 20;
            // 
            // XuatDoanhThu
            // 
            XuatDoanhThu.BackColor = Color.FromArgb(255, 255, 128);
            XuatDoanhThu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            XuatDoanhThu.Location = new Point(732, 156);
            XuatDoanhThu.Name = "XuatDoanhThu";
            XuatDoanhThu.Size = new Size(155, 64);
            XuatDoanhThu.TabIndex = 21;
            XuatDoanhThu.Text = "Xuất Doanh Thu";
            XuatDoanhThu.UseVisualStyleBackColor = false;
            XuatDoanhThu.Click += XuatDoanhThu_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 255, 128);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Location = new Point(732, 247);
            button1.Name = "button1";
            button1.Size = new Size(155, 64);
            button1.TabIndex = 22;
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 255, 128);
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.Location = new Point(732, 348);
            button2.Name = "button2";
            button2.Size = new Size(155, 64);
            button2.TabIndex = 23;
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 128);
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button3.Location = new Point(732, 445);
            button3.Name = "button3";
            button3.Size = new Size(155, 64);
            button3.TabIndex = 24;
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 255, 128);
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button4.Location = new Point(732, 551);
            button4.Name = "button4";
            button4.Size = new Size(155, 64);
            button4.TabIndex = 25;
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 255, 128);
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button5.Location = new Point(732, 656);
            button5.Name = "button5";
            button5.Size = new Size(155, 64);
            button5.TabIndex = 26;
            button5.UseVisualStyleBackColor = false;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(894, 893);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(XuatDoanhThu);
            Controls.Add(Priceinput);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(ThemMoninput);
            Controls.Add(XoaMonButton);
            Controls.Add(ThemMonButton);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Locationinput);
            Controls.Add(AddTableButton);
            Controls.Add(ThemBaninput);
            Controls.Add(DeleteTableButton);
            Controls.Add(flowLayoutPanel1);
            MaximizeBox = false;
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private Button AddTableButton;
        private Button DeleteTableButton;
        private MaskedTextBox ThemBaninput;
        private MaskedTextBox Locationinput;
        private Label label1;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button ThemMonButton;
        private Button XoaMonButton;
        private MaskedTextBox ThemMoninput;
        private Label label3;
        private Label label4;
        private TextBox Priceinput;
        private Button XuatDoanhThu;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}

﻿
