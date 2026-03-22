namespace QuanLiNhaHang
{
    partial class Staff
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
            flowLayoutPanel2 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            OrderListView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            AddOrderButton = new Button();
            RemoveOrderButton = new Button();
            CheckoutButton = new Button();
            TotalLabel = new Label();
            QuantityInput = new NumericUpDown();
            label4 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)QuantityInput).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = SystemColors.GradientInactiveCaption;
            flowLayoutPanel1.Location = new Point(12, 50);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(325, 500);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.BackColor = SystemColors.GradientInactiveCaption;
            flowLayoutPanel2.Location = new Point(355, 50);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(325, 500);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(95, 9);
            label1.Name = "label1";
            label1.Size = new Size(209, 38);
            label1.TabIndex = 2;
            label1.Text = "Danh sách bàn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(421, 9);
            label2.Name = "label2";
            label2.Size = new Size(220, 38);
            label2.TabIndex = 3;
            label2.Text = "Danh sách món";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(800, 9);
            label3.Name = "label3";
            label3.Size = new Size(199, 38);
            label3.TabIndex = 4;
            label3.Text = "Order hiện tại";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(OrderListView);
            groupBox1.Controls.Add(AddOrderButton);
            groupBox1.Controls.Add(RemoveOrderButton);
            groupBox1.Controls.Add(CheckoutButton);
            groupBox1.Controls.Add(TotalLabel);
            groupBox1.Controls.Add(QuantityInput);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(698, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(380, 650);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // OrderListView
            // 
            OrderListView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            OrderListView.FullRowSelect = true;
            OrderListView.GridLines = true;
            OrderListView.Location = new Point(15, 26);
            OrderListView.Name = "OrderListView";
            OrderListView.Size = new Size(350, 400);
            OrderListView.TabIndex = 0;
            OrderListView.UseCompatibleStateImageBehavior = false;
            OrderListView.View = View.Details;
            OrderListView.SelectedIndexChanged += OrderListView_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Món";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "SL";
            columnHeader2.Width = 50;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Giá";
            columnHeader3.Width = 80;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Tổng";
            columnHeader4.Width = 80;
            // 
            // AddOrderButton
            // 
            AddOrderButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            AddOrderButton.Location = new Point(15, 485);
            AddOrderButton.Name = "AddOrderButton";
            AddOrderButton.Size = new Size(165, 50);
            AddOrderButton.TabIndex = 1;
            AddOrderButton.Text = "Thêm món";
            AddOrderButton.UseVisualStyleBackColor = true;
            // 
            // RemoveOrderButton
            // 
            RemoveOrderButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            RemoveOrderButton.Location = new Point(200, 485);
            RemoveOrderButton.Name = "RemoveOrderButton";
            RemoveOrderButton.Size = new Size(165, 50);
            RemoveOrderButton.TabIndex = 2;
            RemoveOrderButton.Text = "Xóa món";
            RemoveOrderButton.UseVisualStyleBackColor = true;
            // 
            // CheckoutButton
            // 
            CheckoutButton.BackColor = Color.LimeGreen;
            CheckoutButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            CheckoutButton.ForeColor = Color.White;
            CheckoutButton.Location = new Point(15, 585);
            CheckoutButton.Name = "CheckoutButton";
            CheckoutButton.Size = new Size(350, 55);
            CheckoutButton.TabIndex = 3;
            CheckoutButton.Text = "Thanh toán";
            CheckoutButton.UseVisualStyleBackColor = false;
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            TotalLabel.ForeColor = Color.Red;
            TotalLabel.Location = new Point(15, 540);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(134, 38);
            TotalLabel.TabIndex = 4;
            TotalLabel.Text = "Tổng: 0đ";
            // 
            // QuantityInput
            // 
            QuantityInput.Font = new Font("Segoe UI", 14F);
            QuantityInput.Location = new Point(15, 442);
            QuantityInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            QuantityInput.Name = "QuantityInput";
            QuantityInput.Size = new Size(120, 39);
            QuantityInput.TabIndex = 5;
            QuantityInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(145, 447);
            label4.Name = "label4";
            label4.Size = new Size(97, 28);
            label4.TabIndex = 6;
            label4.Text = "Số lượng";
            // 
            // Staff
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1090, 712);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            MaximizeBox = false;
            Name = "Staff";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)QuantityInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private ListView OrderListView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private Button AddOrderButton;
        private Button RemoveOrderButton;
        private Button CheckoutButton;
        private Label TotalLabel;
        private NumericUpDown QuantityInput;
        private Label label4;
    }
}
