-- ============================================================
-- Order Management System Database
-- SQL Server Script
-- ============================================================

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'OrderDB')
BEGIN
    CREATE DATABASE OrderDB;
END
GO

USE OrderDB;
GO

-- ============================================================
-- DROP TABLES (in reverse FK dependency order)
-- ============================================================
IF OBJECT_ID('dbo.OrderDetail', 'U') IS NOT NULL DROP TABLE dbo.OrderDetail;
IF OBJECT_ID('dbo.[Order]', 'U') IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Item', 'U') IS NOT NULL DROP TABLE dbo.Item;
IF OBJECT_ID('dbo.Agent', 'U') IS NOT NULL DROP TABLE dbo.Agent;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- ============================================================
-- CREATE TABLES
-- ============================================================

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    UserName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Password NVARCHAR(100) NOT NULL,
    IsLocked BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Item (
    ItemID INT PRIMARY KEY IDENTITY(1,1),
    ItemName NVARCHAR(100) NOT NULL,
    Size NVARCHAR(50),
    Price DECIMAL(18,2) NOT NULL
);
GO

CREATE TABLE Agent (
    AgentID INT PRIMARY KEY IDENTITY(1,1),
    AgentName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200)
);
GO

CREATE TABLE [Order] (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    OrderDate DATE NOT NULL,
    AgentID INT NOT NULL,
    CONSTRAINT FK_Order_Agent FOREIGN KEY (AgentID) REFERENCES Agent(AgentID)
);
GO

CREATE TABLE OrderDetail (
    ID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitAmount DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderDetail_Order FOREIGN KEY (OrderID) REFERENCES [Order](OrderID),
    CONSTRAINT FK_OrderDetail_Item FOREIGN KEY (ItemID) REFERENCES Item(ItemID)
);
GO

-- ============================================================
-- INSERT DATA: Users (15 rows)
-- ============================================================
INSERT INTO Users (UserName, Email, Password, IsLocked) VALUES
(N'admin',          N'admin@orderms.vn',          N'admin123',        0),
(N'nguyen_van_an',  N'vanan@gmail.com',            N'Pass@1234',       0),
(N'tran_thi_bich',  N'bich.tran@yahoo.com',        N'Bich#5678',       0),
(N'le_minh_duc',    N'minhduc@outlook.com',        N'Duc!9012',        0),
(N'pham_thu_ha',    N'thuha.pham@gmail.com',       N'Ha@3456',         0),
(N'hoang_quoc_bao', N'quocbao@company.vn',         N'Bao$7890',        1),
(N'vo_thi_cam',     N'camvo@hotmail.com',           N'Cam#1122',        0),
(N'dang_viet_hung', N'viethung@gmail.com',          N'Hung@3344',       1),
(N'bui_ngoc_lan',   N'ngoclan.bui@outlook.com',    N'Lan!5566',        0),
(N'do_thanh_long',  N'thanhlong@gmail.com',         N'Long$7788',       0),
(N'ngo_thi_mai',    N'mai.ngo@yahoo.com',           N'Mai#9900',        1),
(N'ly_van_nam',     N'vannam@company.vn',           N'Nam@1234',        0),
(N'truong_thi_oanh',N'oanh.truong@gmail.com',      N'Oanh!5678',       0),
(N'dinh_van_phuc',  N'vanphuc@outlook.com',         N'Phuc$9012',       1),
(N'ha_thi_quynh',   N'quynh.ha@gmail.com',          N'Quynh#3456',      0);
GO

-- ============================================================
-- INSERT DATA: Item (18 rows) - Clothing/Fashion items
-- ============================================================
INSERT INTO Item (ItemName, Size, Price) VALUES
(N'Áo thun nam basic',          N'S',   95000.00),
(N'Áo thun nam basic',          N'M',   95000.00),
(N'Áo thun nam basic',          N'L',   95000.00),
(N'Áo thun nữ dáng rộng',       N'S',   110000.00),
(N'Áo thun nữ dáng rộng',       N'M',   110000.00),
(N'Quần jean nam slim fit',      N'M',   350000.00),
(N'Quần jean nam slim fit',      N'L',   350000.00),
(N'Quần jean nữ ống đứng',       N'S',   320000.00),
(N'Quần jean nữ ống đứng',       N'M',   320000.00),
(N'Áo polo nam',                 N'M',   185000.00),
(N'Áo polo nam',                 N'XL',  185000.00),
(N'Váy midi nữ hoa nhí',         N'S',   275000.00),
(N'Váy midi nữ hoa nhí',         N'M',   275000.00),
(N'Áo khoác dù unisex',          N'L',   480000.00),
(N'Áo khoác dù unisex',          N'XL',  480000.00),
(N'Áo sơ mi nam công sở',        N'M',   220000.00),
(N'Áo sơ mi nam công sở',        N'L',   220000.00),
(N'Quần short kaki nam',         N'M',   155000.00);
GO

-- ============================================================
-- INSERT DATA: Agent (15 rows) - Vietnamese business agents
-- ============================================================
INSERT INTO Agent (AgentName, Address) VALUES
(N'Công ty TNHH Thương Mại Phú Gia',        N'123 Nguyễn Huệ, Quận 1, TP.HCM'),
(N'Cửa hàng Thời Trang Minh Châu',          N'45 Lê Lợi, Quận 3, TP.HCM'),
(N'Đại lý Vải Sợi Bình Dương',              N'78 Trần Phú, TP. Thủ Dầu Một, Bình Dương'),
(N'Công ty CP May Mặc Việt Tiến',           N'200 Đường 3/2, Quận 10, TP.HCM'),
(N'Shop Thời Trang Online Fashion24H',      N'56 Hoàng Diệu, Quận 4, TP.HCM'),
(N'Đại lý Quần Áo Hà Nội Store',           N'99 Bà Triệu, Hoàn Kiếm, Hà Nội'),
(N'Công ty TNHH Xuất Nhập Khẩu An Khang',  N'32 Lý Thường Kiệt, Đà Nẵng'),
(N'Cửa Hàng Thể Thao Toàn Thắng',          N'15 Pasteur, Quận Bình Thạnh, TP.HCM'),
(N'Boutique Elegant Lady',                  N'28 Nguyễn Thị Minh Khai, Quận 1, TP.HCM'),
(N'Công ty May Đồng Phục Đức Phát',        N'110 Cộng Hòa, Quận Tân Bình, TP.HCM'),
(N'Đại lý Phân Phối Tiến Bộ',              N'67 Điện Biên Phủ, Quận Bình Thạnh, TP.HCM'),
(N'Chuỗi Thời Trang Tốc Độ',               N'22 Nguyễn Văn Linh, Quận 7, TP.HCM'),
(N'Công ty Dệt May Hải Phòng',             N'5 Lạch Tray, Ngô Quyền, Hải Phòng'),
(N'Shop Unisex Urban Style',               N'88 Sư Vạn Hạnh, Quận 10, TP.HCM'),
(N'Đại lý Hàng May Mặc Tiết Kiệm',        N'34 Quang Trung, Quận Gò Vấp, TP.HCM');
GO

-- ============================================================
-- INSERT DATA: Order (18 rows) - Dates spread 2024-2025
-- ============================================================
INSERT INTO [Order] (OrderDate, AgentID) VALUES
('2024-01-15', 1),
('2024-02-20', 3),
('2024-03-08', 5),
('2024-04-12', 2),
('2024-05-25', 7),
('2024-06-03', 4),
('2024-07-18', 9),
('2024-08-30', 6),
('2024-09-14', 11),
('2024-10-22', 8),
('2024-11-05', 12),
('2024-12-19', 10),
('2025-01-10', 13),
('2025-02-14', 1),
('2025-03-01', 15),
('2025-03-28', 14),
('2025-04-07', 2),
('2025-04-20', 5);
GO

-- ============================================================
-- INSERT DATA: OrderDetail (30 rows) - Multiple items per order
-- ============================================================
INSERT INTO OrderDetail (OrderID, ItemID, Quantity, UnitAmount) VALUES
-- Order 1
(1,  1,  50,  95000.00),
(1,  6,  30, 350000.00),
(1, 16,  20, 220000.00),
-- Order 2
(2,  4,  40, 110000.00),
(2,  8,  25, 320000.00),
(2, 12,  15, 275000.00),
-- Order 3
(3,  2,  60,  95000.00),
(3, 10,  35, 185000.00),
-- Order 4
(4,  5,  45, 110000.00),
(4,  9,  30, 320000.00),
(4, 18,  50, 155000.00),
-- Order 5
(5, 14, 20, 480000.00),
(5,  7, 40, 350000.00),
-- Order 6
(6,  3,  80,  95000.00),
(6, 17,  25, 220000.00),
-- Order 7
(7, 13,  30, 275000.00),
(7, 11,  20, 185000.00),
(7,  6,  15, 350000.00),
-- Order 8
(8,  1,  70,  95000.00),
(8, 15,  10, 480000.00),
-- Order 9
(9,  4,  55, 110000.00),
(9, 18,  60, 155000.00),
-- Order 10
(10, 8,  35, 320000.00),
(10,16,  20, 220000.00),
-- Order 11
(11, 2,  90,  95000.00),
(11,12,  25, 275000.00),
-- Order 12
(12, 5,  40, 110000.00),
(12,10,  30, 185000.00),
(12,14,  12, 480000.00),
-- Order 13
(13, 7,  50, 350000.00);
GO

-- ============================================================
-- Verification Queries
-- ============================================================
SELECT 'Users'       AS TableName, COUNT(*) AS RowCount FROM Users
UNION ALL
SELECT 'Item',        COUNT(*) FROM Item
UNION ALL
SELECT '[Order]',     COUNT(*) FROM [Order]
UNION ALL
SELECT 'Agent',       COUNT(*) FROM Agent
UNION ALL
SELECT 'OrderDetail', COUNT(*) FROM OrderDetail;
GO
