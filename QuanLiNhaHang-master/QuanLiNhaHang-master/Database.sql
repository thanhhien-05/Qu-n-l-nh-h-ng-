CREATE DATABASE IF NOT EXISTS standaran_db 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

USE standaran_db;

-- ================== USER TABLE ==================
CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL, 
    full_name VARCHAR(100),
    role ENUM('admin', 'staff') DEFAULT 'staff',
    status TINYINT(1) DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Create Account Admin
INSERT IGNORE INTO users (username, password, full_name, role) 
VALUES ('Toaz', 'Abc123', 'Chủ Cửa Hàng', 'admin');

-- ================== TABLES ==================
CREATE TABLE IF NOT EXISTS tables (
    table_id INT AUTO_INCREMENT PRIMARY KEY,
    table_name VARCHAR(50) NOT NULL UNIQUE,
    location VARCHAR(100),
    has_customer TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ================== DISH ==================
CREATE TABLE IF NOT EXISTS dish (
    id INT AUTO_INCREMENT PRIMARY KEY,
    dish_name VARCHAR(150) NOT NULL,
    price DECIMAL(10,2) NOT NULL
) ENGINE=InnoDB;

-- ================== ORDERS (QUAN TRỌNG) ==================
CREATE TABLE IF NOT EXISTS orders (
    id INT AUTO_INCREMENT PRIMARY KEY,
    table_id INT NOT NULL,
    dish_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,

    -- Khóa ngoại liên kết bàn
    CONSTRAINT fk_orders_table
        FOREIGN KEY (table_id)
        REFERENCES tables(table_id)
        ON DELETE CASCADE,

    -- Khóa ngoại liên kết món
    CONSTRAINT fk_orders_dish
        FOREIGN KEY (dish_id)
        REFERENCES dish(id)
        ON DELETE CASCADE,

    -- Mỗi bàn chỉ có 1 dòng cho mỗi món
    UNIQUE KEY unique_table_dish (table_id, dish_id)
) ENGINE=InnoDB;
CREATE TABLE bills (
    bill_id INT AUTO_INCREMENT PRIMARY KEY,
    table_id INT NOT NULL,
    staff_username VARCHAR(50),
    total_amount DECIMAL(12,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;
CREATE TABLE bill_details (
    id INT AUTO_INCREMENT PRIMARY KEY,
    bill_id INT NOT NULL,
    dish_name VARCHAR(150) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    quantity INT NOT NULL,
    total DECIMAL(12,2) NOT NULL,

    CONSTRAINT fk_bill_details_bill
        FOREIGN KEY (bill_id)
        REFERENCES bills(bill_id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

