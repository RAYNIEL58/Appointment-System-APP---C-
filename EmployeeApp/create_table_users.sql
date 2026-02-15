-- Run this in MySQL Workbench to create the database and users table.
-- Then the C# login will validate against this table.
-- (Uses database "cud" to match your Properties.Settings.)

CREATE DATABASE IF NOT EXISTS cud;
USE cud;

CREATE TABLE IF NOT EXISTS users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password VARCHAR(255) NOT NULL,
  created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Default employee login (username: employee, password: employee)
INSERT INTO users (username, password) VALUES ('employee', 'employee')
ON DUPLICATE KEY UPDATE username = username;

-- Add more users as needed:
-- INSERT INTO users (username, password) VALUES ('admin', 'your_password');
