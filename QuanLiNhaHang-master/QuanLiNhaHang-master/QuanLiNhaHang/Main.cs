using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;

namespace QuanLiNhaHang
{
    public partial class Main : Form
    {
        private Button? selectedTable = null;
        private Button? selectedDish = null;
        private string _username = "";
        private string _role = "";

        public Main()
        {
            InitializeComponent();
            this.Load += Main_Load;
        }

        public Main(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;
            this.Load += Main_Load;
        }

        // CHỈ CÓ 1 MAIN_LOAD DUY NHẤT
        private void Main_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_username))
            {
                this.Text = $"Quản lý nhà hàng - Xin chào {_username}";
            }

            LoadTablesFromDatabase();
            LoadDishesFromDatabase();
            if (!string.IsNullOrEmpty(_username))
            {
                this.Text = $"Quản lý nhà hàng - Xin chào {_username} ({_role})";
            }

            LoadTablesFromDatabase();
            LoadDishesFromDatabase();

            ApplyRolePermission(); // 🔐

        }

        // ==================== QUẢN LÝ BÀN ====================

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
                newTable.FlatAppearance.BorderColor = Color.Blue;
                newTable.BackColor = Color.LightBlue;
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

        private void AddTableButton_Click(object sender, EventArgs e)
        {
            string tableName = ThemBaninput.Text.Trim();
            string location = Locationinput.Text.Trim();

            if (string.IsNullOrEmpty(tableName))
            {
                MessageBox.Show("Vui lòng nhập tên bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ThemBaninput.Focus();
                return;
            }

            try
            {
                string query = "INSERT INTO tables (table_name, location, has_customer) VALUES (@tableName, @location, 0)";
                var parameters = new Dictionary<string, object>
                {
                    { "@tableName", tableName },
                    { "@location", string.IsNullOrEmpty(location) ? (object)DBNull.Value : location }
                };

                Database.ExecuteNonQuery(query, parameters);

                string getIdQuery = "SELECT LAST_INSERT_ID()";
                int newTableId = Convert.ToInt32(Database.ExecuteScalar(getIdQuery));

                CreateTableButton(newTableId, tableName, location, false);

                MessageBox.Show("Thêm bàn thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ThemBaninput.Clear();
                Locationinput.Clear();
                ThemBaninput.Focus();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Tên bàn đã tồn tại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Lỗi khi thêm bàn: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteTableButton_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa {selectedTable.Text} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int tableId = (int)selectedTable.Tag;

                    string query = "DELETE FROM tables WHERE table_id = @tableId";
                    var parameters = new Dictionary<string, object>
                    {
                        { "@tableId", tableId }
                    };

                    Database.ExecuteNonQuery(query, parameters);

                    flowLayoutPanel1.Controls.Remove(selectedTable);
                    selectedTable.Dispose();
                    selectedTable = null;

                    MessageBox.Show("Đã xóa bàn thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa bàn: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== QUẢN LÝ MÓN ĂN ====================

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

            newDish.Tag = dishId;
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

        private void ThemMonButton_Click(object sender, EventArgs e)
        {
            string dishName = ThemMoninput.Text.Trim();
            string priceText = Priceinput.Text.Trim();

            if (string.IsNullOrEmpty(dishName))
            {
                MessageBox.Show("Vui lòng nhập tên món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ThemMoninput.Focus();
                return;
            }

            if (string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("Vui lòng nhập giá món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Priceinput.Focus();
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá không hợp lệ! Vui lòng nhập số dương.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Priceinput.Focus();
                return;
            }

            try
            {
                string query = "INSERT INTO dish (dish_name, price) VALUES (@dishName, @price)";
                var parameters = new Dictionary<string, object>
                {
                    { "@dishName", dishName },
                    { "@price", price }
                };

                Database.ExecuteNonQuery(query, parameters);

                string getIdQuery = "SELECT LAST_INSERT_ID()";
                int newDishId = Convert.ToInt32(Database.ExecuteScalar(getIdQuery));

                CreateDishButton(newDishId, dishName, price);

                MessageBox.Show("Thêm món thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ThemMoninput.Clear();
                Priceinput.Clear();
                ThemMoninput.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm món: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaMonButton_Click(object sender, EventArgs e)
        {
            if (selectedDish == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa {selectedDish.Text} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int dishId = (int)selectedDish.Tag;

                    string query = "DELETE FROM dish WHERE id = @dishId";
                    var parameters = new Dictionary<string, object>
                    {
                        { "@dishId", dishId }
                    };

                    Database.ExecuteNonQuery(query, parameters);

                    flowLayoutPanel2.Controls.Remove(selectedDish);
                    selectedDish.Dispose();
                    selectedDish = null;

                    MessageBox.Show("Đã xóa món thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa món: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ApplyRolePermission()
        {
            if (_role == "staff")
            {
                // ❌ Staff KHÔNG được:
                AddTableButton.Enabled = false;
                DeleteTableButton.Enabled = false;

                ThemMonButton.Enabled = true;
                XoaMonButton.Enabled = true;

                // Nếu muốn ẩn luôn:
                // AddTableButton.Visible = false;
                // DeleteTableButton.Visible = false;
            }

            if (_role == "admin")
            {
                //
            }
        }

        // ==================== CÁC EVENT KHÁC ====================
        private void maskedThemBaninput_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void maskedThemViTriinput_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }
        private void XuatDoanhThu_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
            SELECT 
                b.bill_id        AS ID,
                t.table_name     AS Ban,
                b.staff_username AS NhanVien,
                b.created_at     AS NgayGio,
                bd.dish_name     AS TenMon,
                bd.price         AS DonGia,
                bd.quantity      AS SL,
                bd.total         AS ThanhTien
            FROM bills b
            JOIN bill_details bd ON b.bill_id = bd.bill_id
            JOIN tables t ON b.table_id = t.table_id
            ORDER BY b.created_at DESC, b.bill_id DESC;
        ";

                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel File (*.xlsx)|*.xlsx";
                saveFile.FileName = $"ChiTietDoanhThu_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (saveFile.ShowDialog() != DialogResult.OK)
                    return;

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Chi tiết doanh thu");

                    // ===== HEADER =====
                    string[] headers = {
                "Mã HD", "Bàn", "Nhân viên", "Ngày giờ",
                "Tên món", "Đơn giá", "SL", "Thành tiền"
            };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cell(1, i + 1).Value = headers[i];
                        ws.Cell(1, i + 1).Style.Font.Bold = true;
                        ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                        ws.Cell(1, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    // ===== DATA =====
                    int row = 2;
                    decimal tongDoanhThu = 0;

                    using (MySqlDataReader reader = Database.ExecuteReader(query))
                    {
                        while (reader.Read())
                        {
                            ws.Cell(row, 1).Value = reader.GetInt32("ID");
                            ws.Cell(row, 2).Value = reader.IsDBNull(reader.GetOrdinal("Ban"))
                                                    ? "" : reader.GetString("Ban");
                            ws.Cell(row, 3).Value = reader.IsDBNull(reader.GetOrdinal("NhanVien"))
                                                    ? "" : reader.GetString("NhanVien");
                            ws.Cell(row, 4).Value = reader.GetDateTime("NgayGio")
                                                         .ToString("dd/MM/yyyy HH:mm");
                            ws.Cell(row, 5).Value = reader.GetString("TenMon");
                            ws.Cell(row, 6).Value = reader.GetDecimal("DonGia");
                            ws.Cell(row, 7).Value = reader.GetInt32("SL");

                            decimal thanhTien = reader.GetDecimal("ThanhTien");
                            ws.Cell(row, 8).Value = thanhTien;
                            tongDoanhThu += thanhTien;

                            row++;
                        }
                    }

                    // ===== TỔNG DOANH THU =====
                    if (row > 2) // Có dữ liệu
                    {
                        ws.Cell(row, 7).Value = "TỔNG:";
                        ws.Cell(row, 7).Style.Font.Bold = true;
                        ws.Cell(row, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(row, 8).Value = tongDoanhThu;
                        ws.Cell(row, 8).Style.Font.Bold = true;
                        ws.Cell(row, 8).Style.Fill.BackgroundColor = XLColor.LightYellow;
                    }

                    // ===== FORMAT =====
                    ws.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Column(6).Style.NumberFormat.Format = "#,##0đ";
                    ws.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Column(8).Style.NumberFormat.Format = "#,##0đ";

                    // Border cho toàn bộ bảng
                    var dataRange = ws.Range(1, 1, row - 1, 8);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Columns().AdjustToContents();
                    workbook.SaveAs(saveFile.FileName);
                }

                MessageBox.Show(
                    "Xuất chi tiết doanh thu thành công!",
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xuất file:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
