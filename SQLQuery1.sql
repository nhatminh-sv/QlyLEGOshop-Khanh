-- Tạo database
CREATE DATABASE LegoShop;
GO
USE LegoShop;
GO

-- Bảng Users (quản lý tài khoản)
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    Password NVARCHAR(50),
    FullName NVARCHAR(100)
);

-- Bảng Categories (danh mục LEGO)
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100)
);

-- Bảng Products (sản phẩm LEGO)
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100),
    Price DECIMAL(18,2),
    Quantity INT,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID)
);

-- Bảng Orders (đơn hàng)
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    OrderDate DATETIME DEFAULT GETDATE()
);

-- Dữ liệu mẫu
INSERT INTO Users (Username, Password, FullName) VALUES
('admin', '123', N'Quản trị viên'),
('key', '123', N'Người dùng thử');

INSERT INTO Categories (CategoryName) VALUES
(N'LEGO City'),
(N'LEGO Star Wars'),
(N'LEGO Technic');

INSERT INTO Products (ProductName, Price, Quantity, CategoryID) VALUES
(N'LEGO Police Station', 1500000, 10, 1),
(N'LEGO X-Wing Starfighter', 2500000, 5, 2),
(N'LEGO Bugatti Chiron', 9000000, 2, 3);
