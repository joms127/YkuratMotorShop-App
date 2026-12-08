IF DB_ID(N'YkuratMotorShopDB') IS NULL
    CREATE DATABASE YkuratMotorShopDB;
GO

USE YkuratMotorShopDB;
GO

/* ---------- USERS ---------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  VARCHAR(64)   NOT NULL,          -- SHA-256 hex (uppercase)
    FullName      NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL
                  CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Cashier')),
    IsActive      BIT           NOT NULL DEFAULT 1,
    CreatedAt     DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

/* ---------- CATEGORIES ---------- */
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
    CategoryId    INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName  NVARCHAR(60)  NOT NULL UNIQUE,
    Description   NVARCHAR(200) NULL
);
GO

/* ---------- SUPPLIERS ---------- */
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
CREATE TABLE dbo.Suppliers (
    SupplierId    INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName  NVARCHAR(100) NOT NULL,
    ContactNo     NVARCHAR(30)  NULL,
    Address       NVARCHAR(200) NULL,
    IsActive      BIT           NOT NULL DEFAULT 1
);
GO

/* ---------- PRODUCTS ---------- */
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
    ProductId     INT IDENTITY(1,1) PRIMARY KEY,
    SKU           NVARCHAR(30)  NOT NULL UNIQUE,
    ProductName   NVARCHAR(120) NOT NULL,
    CategoryId    INT           NOT NULL
                  CONSTRAINT FK_Products_Categories REFERENCES dbo.Categories(CategoryId),
    Brand         NVARCHAR(60)  NULL,
    CostPrice     DECIMAL(10,2) NOT NULL DEFAULT 0 CONSTRAINT CK_Products_Cost  CHECK (CostPrice >= 0),
    UnitPrice     DECIMAL(10,2) NOT NULL           CONSTRAINT CK_Products_Price CHECK (UnitPrice >= 0),
    StockQty      INT           NOT NULL DEFAULT 0 CONSTRAINT CK_Products_Stock CHECK (StockQty >= 0),
    ReorderLevel  INT           NOT NULL DEFAULT 5,
    IsActive      BIT           NOT NULL DEFAULT 1
);
GO

/* ---------- CUSTOMERS ---------- */
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    CustomerId      INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(100) NOT NULL,
    ContactNo       NVARCHAR(30)  NULL,
    Address         NVARCHAR(200) NULL,
    MotorcycleModel NVARCHAR(80)  NULL,
    PlateNo         NVARCHAR(20)  NULL,
    CreatedAt       DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

/* ---------- SALES (POS header) ---------- */
IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
CREATE TABLE dbo.Sales (
    SaleId        INT IDENTITY(1,1) PRIMARY KEY,
    SaleDate      DATETIME      NOT NULL DEFAULT GETDATE(),
    CustomerId    INT           NULL
                  CONSTRAINT FK_Sales_Customers REFERENCES dbo.Customers(CustomerId),  -- NULL = walk-in
    UserId        INT           NOT NULL
                  CONSTRAINT FK_Sales_Users REFERENCES dbo.Users(UserId),              -- cashier
    Discount      DECIMAL(10,2) NOT NULL DEFAULT 0,
    TotalAmount   DECIMAL(12,2) NOT NULL,
    AmountPaid    DECIMAL(12,2) NOT NULL,
    ChangeAmount  DECIMAL(12,2) NOT NULL DEFAULT 0,
    PaymentMethod NVARCHAR(20)  NOT NULL DEFAULT N'Cash'
                  CONSTRAINT CK_Sales_Payment CHECK (PaymentMethod IN (N'Cash', N'GCash', N'Card'))
);
GO

/* ---------- SALE ITEMS (POS lines) ---------- */
IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
CREATE TABLE dbo.SaleItems (
    SaleItemId    INT IDENTITY(1,1) PRIMARY KEY,
    SaleId        INT           NOT NULL
                  CONSTRAINT FK_SaleItems_Sales REFERENCES dbo.Sales(SaleId) ON DELETE CASCADE,
    ProductId     INT           NOT NULL
                  CONSTRAINT FK_SaleItems_Products REFERENCES dbo.Products(ProductId),
    Quantity      INT           NOT NULL CONSTRAINT CK_SaleItems_Qty CHECK (Quantity > 0),
    UnitPrice     DECIMAL(10,2) NOT NULL,        -- price at time of sale
    LineTotal     AS (Quantity * UnitPrice) PERSISTED
);
GO

/* ---------- STOCK IN (restocking) ---------- */
IF OBJECT_ID(N'dbo.StockIn', N'U') IS NULL
CREATE TABLE dbo.StockIn (
    StockInId     INT IDENTITY(1,1) PRIMARY KEY,
    ProductId     INT           NOT NULL
                  CONSTRAINT FK_StockIn_Products REFERENCES dbo.Products(ProductId),
    SupplierId    INT           NULL
                  CONSTRAINT FK_StockIn_Suppliers REFERENCES dbo.Suppliers(SupplierId),
    UserId        INT           NOT NULL
                  CONSTRAINT FK_StockIn_Users REFERENCES dbo.Users(UserId),
    Quantity      INT           NOT NULL CONSTRAINT CK_StockIn_Qty CHECK (Quantity > 0),
    UnitCost      DECIMAL(10,2) NOT NULL,
    DateReceived  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

/* ---------- INDEXES ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Sales_SaleDate')
    CREATE INDEX IX_Sales_SaleDate ON dbo.Sales(SaleDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SaleItems_SaleId')
    CREATE INDEX IX_SaleItems_SaleId ON dbo.SaleItems(SaleId);
GO

/* ---------- VIEW: low stock report ---------- */
CREATE OR ALTER VIEW dbo.vw_LowStock AS
SELECT p.ProductId, p.SKU, p.ProductName, c.CategoryName, p.StockQty, p.ReorderLevel
FROM dbo.Products p
JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
WHERE p.IsActive = 1 AND p.StockQty <= p.ReorderLevel;
GO

/* ---------- VIEW: daily sales report ---------- */
CREATE OR ALTER VIEW dbo.vw_DailySales AS
SELECT CAST(SaleDate AS DATE) AS SaleDay,
       COUNT(*)               AS TransactionCount,
       SUM(TotalAmount)       AS TotalSales
FROM dbo.Sales
GROUP BY CAST(SaleDate AS DATE);
GO

/* ============================================================
   SAMPLE DATA (only inserted when tables are empty)
   Default logins:  admin / admin123    cashier / cashier123
   Change these before the final demo!
   ============================================================ */
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role) VALUES
 (N'admin',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'),   2), N'Shop Administrator', N'Admin'),
 (N'cashier', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'cashier123'), 2), N'Shop Cashier',       N'Cashier');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
INSERT INTO dbo.Categories (CategoryName, Description) VALUES
 (N'Engine Parts',   N'Pistons, gaskets, spark plugs, filters'),
 (N'Oils & Fluids',  N'Engine oil, brake fluid, coolant'),
 (N'Tires & Tubes',  N'Tires, inner tubes, valves'),
 (N'Brakes',         N'Brake pads, shoes, discs'),
 (N'Electrical',     N'Batteries, bulbs, fuses, wiring'),
 (N'Accessories',    N'Helmets, mirrors, grips, covers');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers)
INSERT INTO dbo.Suppliers (SupplierName, ContactNo, Address) VALUES
 (N'Sample Moto Parts Trading', N'09170000001', N'Cebu City'),
 (N'Sample Lubricants Depot',   N'09170000002', N'Mandaue City');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
INSERT INTO dbo.Products (SKU, ProductName, CategoryId, Brand, CostPrice, UnitPrice, StockQty, ReorderLevel) VALUES
 (N'ENG-001', N'Spark Plug',            1, N'NGK',     90.00,  130.00, 40, 10),
 (N'OIL-001', N'Engine Oil 1L 10W-40',  2, N'Motul',  380.00,  480.00, 25, 10),
 (N'TIR-001', N'Tire 80/90-17 Tubeless',3, N'Michelin',1250.00,1550.00, 12,  4),
 (N'BRK-001', N'Brake Pad Set (Front)', 4, N'Daytona', 180.00,  260.00, 20,  6),
 (N'ELC-001', N'Motorcycle Battery 12V',5, N'Motolite',850.00, 1100.00,  8,  3),
 (N'ACC-001', N'Side Mirror (Pair)',    6, N'Generic', 150.00,  250.00, 15,  5);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
INSERT INTO dbo.Customers (FullName, ContactNo, Address, MotorcycleModel, PlateNo) VALUES
 (N'Juan Dela Cruz', N'09171234567', N'Cebu City', N'Honda Click 125', N'ABC 1234');
GO

PRINT 'YkuratMotorShopDB setup complete.';
GO