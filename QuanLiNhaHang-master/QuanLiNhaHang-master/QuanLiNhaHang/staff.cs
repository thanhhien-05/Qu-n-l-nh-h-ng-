using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace QuanLiNhaHang
{
    public partial class Staff : Form
    {
        private string _username = "";
        private string _role = "";
        private Button? selectedTable = null;
        private Button? selectedDish = null;
        private int currentTableId = -1;

        // Constructor mặc định (giữ lại cho designer)
        public Staff()
        {
            InitializeComponent();
        }

        // Constructor nhận username và role
        public Staff(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            this.Text = $"Nhân viên - Xin chào {username}";
            this.Load += Staff_Load;
        }

        private void Staff_Load(object sender, EventArgs e)
        {
            LoadTablesFromDatabase();
            LoadDishesFromDatabase();

            // Gắn sự kiện cho các button
            AddOrderButton.Click += AddOrderButton_Click;
            RemoveOrderButton.Click += RemoveOrderButton_Click;
            CheckoutButton.Click += CheckoutButton_Click;
        }

        // ==================== LOAD BÀN (GIỐNG MAIN) ====================

        private void LoadTablesFromDatabase()
        {
            try
            {
                string query = "SELECT table_id, table_name, location, has_customer FROM tables ORDER BY table_id";

                using (MySqlDataReader reader = Database.ExecuteReader(query))
                {
                    flowLayoutPanel1.Controls.Clear();

                    while (reader.Read())
                    {
                        int tableId = reader.GetInt32("table_id");
                        string tableName = reader.GetString("table_name");
                        string location = reader.IsDBNull(reader.GetOrdinal("location")) ? "" : reader.GetString("location");
                        bool hasCustomer = reader.GetBoolean("has_customer");

                        CreateTableButton(tableId, tableName, location, hasCustomer);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateTableButton(int tableId, string tableName, string location, bool hasCustomer)
        {
            Button newTable = new Button();

            if (!string.IsNullOrEmpty(location))
            {
                newTable.Text = $"{tableName}\n({location})";
            }
            else
            {
                newTable.Text = tableName;
            }

            newTable.Tag = tableId;
            newTable.Size = new Size(120, 80);
            newTable.FlatStyle = FlatStyle.Flat;
            newTable.FlatAppearance.BorderSize = 2;
            newTable.Margin = new Padding(10);
            newTable.Font = new Font(newTable.Font.FontFamily, 9);

            if (hasCustomer)
            {
                newTable.BackColor = Color.LightCoral;
                newTable.FlatAppearance.BorderColor = Color.Red;
            }
            else
            {
                newTable.BackColor = Color.White;
                newTable.FlatAppearance.BorderColor = Color.Gray;
            }

            newTable.Click += (s, ev) =>
            {
                foreach (Control ctrl in flowLayoutPanel1.Controls)
                {
                    if (ctrl is Button btn && btn != newTable)
                    {
                        int btnTableId = (int)btn.Tag;
                        bool isOccupied = GetTableStatus(btnTableId);
                        btn.FlatAppearance.BorderColor = isOccupied ? Color.Red : Color.Gray;
                        btn.BackColor = isOccupied ? Color.LightCoral : Color.White;
                    }
                }

                selectedTable = newTable;
                currentTableId = tableId;
                newTable.FlatAppearance.BorderColor = Color.Blue;
                newTable.BackColor = Color.LightBlue;

                LoadOrderForTable(tableId);
            };

            flowLayoutPanel1.Controls.Add(newTable);
        }

        private bool GetTableStatus(int tableId)
        {
            try
            {
                string query = "SELECT has_customer FROM tables WHERE table_id = @tableId";
                var parameters = new Dictionary<string, object>
                {
                    { "@tableId", tableId }
                };

                object result = Database.ExecuteScalar(query, parameters);
                return result != null && Convert.ToBoolean(result);
            }
            catch
            {
                return false;
            }
        }

        // ==================== LOAD MÓN ĂN (GIỐNG MAIN) ====================

        private void LoadDishesFromDatabase()
        {
            try
            {
                string query = "SELECT id, dish_name, price FROM dish ORDER BY id";

                using (MySqlDataReader reader = Database.ExecuteReader(query))
                {
                    flowLayoutPanel2.Controls.Clear();

                    while (reader.Read())
                    {
                        int dishId = reader.GetInt32("id");
                        string dishName = reader.GetString("dish_name");
                        decimal price = reader.GetDecimal("price");

                        CreateDishButton(dishId, dishName, price);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách món ăn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateDishButton(int dishId, string dishName, decimal price)
        {
            Button newDish = new Button();

            newDish.Text = $"{dishName}\n{price:N0}đ";
            newDish.Tag = new { DishId = dishId, DishName = dishName, Price = price };
            newDish.Size = new Size(120, 80);
            newDish.FlatStyle = FlatStyle.Flat;
            newDish.FlatAppearance.BorderSize = 2;
            newDish.FlatAppearance.BorderColor = Color.DarkOrange;
            newDish.BackColor = Color.LightYellow;
            newDish.Margin = new Padding(10);
            newDish.Font = new Font(newDish.Font.FontFamily, 9, FontStyle.Bold);

            newDish.Click += (s, ev) =>
            {
                foreach (Control ctrl in flowLayoutPanel2.Controls)
                {
                    if (ctrl is Button btn && btn != newDish)
                    {
                        btn.FlatAppearance.BorderColor = Color.DarkOrange;
                        btn.BackColor = Color.LightYellow;
                    }
                }

                selectedDish = newDish;
                newDish.FlatAppearance.BorderColor = Color.Green;
                newDish.BackColor = Color.LightGreen;
            };

            flowLayoutPanel2.Controls.Add(newDish);
        }

        // ==================== QUẢN LÝ ORDER ====================

        private void LoadOrderForTable(int tableId)
        {
            try
            {
                string query = @"SELECT o.id, d.dish_name, o.quantity, d.price, (o.quantity * d.price) as total
                                FROM orders o
                                JOIN dish d ON o.dish_id = d.id
                                WHERE o.table_id = @tableId";

                var parameters = new Dictionary<string, object>
                {
                    { "@tableId", tableId }
                };

                OrderListView.Items.Clear();
                decimal grandTotal = 0;

                using (MySqlDataReader reader = Database.ExecuteReader(query, parameters))
                {
                    while (reader.Read())
                    {
                        string dishName = reader.GetString("dish_name");
                        int quantity = reader.GetInt32("quantity");
                        decimal price = reader.GetDecimal("price");
                        decimal total = reader.GetDecimal("total");

                        ListViewItem item = new ListViewItem(dishName);
                        item.SubItems.Add(quantity.ToString());
                        item.SubItems.Add($"{price:N0}đ");
                        item.SubItems.Add($"{total:N0}đ");
                        item.Tag = reader.GetInt32("id");

                        OrderListView.Items.Add(item);
                        grandTotal += total;
                    }
                }

                TotalLabel.Text = $"Tổng: {grandTotal:N0}đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải order: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOrderButton_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedDish == null)
            {
                MessageBox.Show("Vui lòng chọn món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dynamic dishData = selectedDish.Tag;
                int dishId = dishData.DishId;
                int quantity = (int)QuantityInput.Value;

                string query = @"INSERT INTO orders (table_id, dish_id, quantity) 
                                VALUES (@tableId, @dishId, @quantity)
                                ON DUPLICATE KEY UPDATE quantity = quantity + @quantity";

                var parameters = new Dictionary<string, object>
                {
                    { "@tableId", currentTableId },
                    { "@dishId", dishId },
                    { "@quantity", quantity }
                };

                Database.ExecuteNonQuery(query, parameters);

                // ✅ Cập nhật trạng thái bàn có khách
                string updateTable = "UPDATE tables SET has_customer = 1 WHERE table_id = @tableId";
                var updateParams = new Dictionary<string, object>
                {
                    { "@tableId", currentTableId }
                };
                Database.ExecuteNonQuery(updateTable, updateParams);

                // ✅ Thay đổi border bàn thành đỏ ngay lập tức
                if (selectedTable != null)
                {
                    selectedTable.BackColor = Color.LightCoral;
                    selectedTable.FlatAppearance.BorderColor = Color.Red;
                }

                LoadOrderForTable(currentTableId);

                MessageBox.Show("Thêm món thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                QuantityInput.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm món: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveOrderButton_Click(object sender, EventArgs e)
        {
            if (OrderListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa món này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int orderId = (int)OrderListView.SelectedItems[0].Tag;

                    string query = "DELETE FROM orders WHERE id = @orderId";
                    var parameters = new Dictionary<string, object>
                    {
                        { "@orderId", orderId }
                    };

                    Database.ExecuteNonQuery(query, parameters);

                    // Kiểm tra xem còn order nào không
                    string checkQuery = "SELECT COUNT(*) FROM orders WHERE table_id = @tableId";
                    var checkParams = new Dictionary<string, object>
                    {
                        { "@tableId", currentTableId }
                    };
                    int remainingOrders = Convert.ToInt32(Database.ExecuteScalar(checkQuery, checkParams));

                    // Nếu không còn order nào, đổi bàn về trắng
                    if (remainingOrders == 0)
                    {
                        string updateTable = "UPDATE tables SET has_customer = 0 WHERE table_id = @tableId";
                        var updateParams = new Dictionary<string, object>
                        {
                            { "@tableId", currentTableId }
                        };
                        Database.ExecuteNonQuery(updateTable, updateParams);

                        if (selectedTable != null)
                        {
                            selectedTable.BackColor = Color.White;
                            selectedTable.FlatAppearance.BorderColor = Color.Gray;
                        }
                    }

                    LoadOrderForTable(currentTableId);

                    MessageBox.Show("Xóa món thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa món: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CheckoutButton_Click(object sender, EventArgs e)
        {
            if (currentTableId == -1 || OrderListView.Items.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để thanh toán!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show($"Xác nhận thanh toán {TotalLabel.Text}?", "Thanh toán", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                // 1. Tính tổng tiền từ Label (loại bỏ chữ "Tổng: " và "đ")
                decimal grandTotal = 0;
                string cleanAmount = TotalLabel.Text.Replace("Tổng: ", "").Replace("đ", "").Replace(",", "").Trim();
                decimal.TryParse(cleanAmount, out grandTotal);

                // 2. Lưu vào bảng bills
                string insertBillQuery = "INSERT INTO bills (table_id, staff_username, total_amount) VALUES (@tableId, @staff, @total)";
                var billParams = new Dictionary<string, object>
        {
            { "@tableId", currentTableId },
            { "@staff", _username },
            { "@total", grandTotal }
        };
                Database.ExecuteNonQuery(insertBillQuery, billParams);

                // 3. Lấy ID của bill vừa tạo
                int lastBillId = Convert.ToInt32(Database.ExecuteScalar("SELECT LAST_INSERT_ID()"));

                // 4. Lưu chi tiết vào bill_details từ OrderListView
                foreach (ListViewItem item in OrderListView.Items)
                {
                    string insertDetailQuery = @"INSERT INTO bill_details (bill_id, dish_name, price, quantity, total) 
                                        VALUES (@billId, @name, @price, @qty, @total)";

                    // Lấy giá trị từ các cột của ListView
                    string dishName = item.Text;
                    int qty = int.Parse(item.SubItems[1].Text);
                    decimal price = decimal.Parse(item.SubItems[2].Text.Replace("đ", "").Replace(",", ""));
                    decimal total = decimal.Parse(item.SubItems[3].Text.Replace("đ", "").Replace(",", ""));

                    var detailParams = new Dictionary<string, object>
            {
                { "@billId", lastBillId },
                { "@name", dishName },
                { "@price", price },
                { "@qty", qty },
                { "@total", total }
            };
                    Database.ExecuteNonQuery(insertDetailQuery, detailParams);
                }

                // 5. Xóa orders cũ và cập nhật bàn
                Database.ExecuteNonQuery("DELETE FROM orders WHERE table_id = @tableId", new Dictionary<string, object> { { "@tableId", currentTableId } });
                Database.ExecuteNonQuery("UPDATE tables SET has_customer = 0 WHERE table_id = @tableId", new Dictionary<string, object> { { "@tableId", currentTableId } });

                // Làm mới giao diện
                if (selectedTable != null)
                {
                    selectedTable.BackColor = Color.White;
                    selectedTable.FlatAppearance.BorderColor = Color.Gray;
                }
                OrderListView.Items.Clear();
                TotalLabel.Text = "Tổng: 0đ";

                MessageBox.Show("Thanh toán và lưu hóa đơn thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu hóa đơn: {ex.Message}", "Lỗi");
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e) 
        { 
        }
        private void OrderListView_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
