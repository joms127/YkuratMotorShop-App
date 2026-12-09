using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace YkuratMotorShop
{
    /// <summary>
    /// All database access goes through this class.
    /// The database is a single SQLite file stored in the user's
    /// LocalAppData folder and is created automatically on first run
    /// (or by the installer, via:  YkuratMotorShop.exe --init-db).
    /// NuGet needed: Microsoft.Data.Sqlite
    /// </summary>
    public static class DbHelper
    {
        public static readonly string DbFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YkuratMotorShop");

        public static readonly string DbPath = Path.Combine(DbFolder, "YkuratMotorShop.db");

        // Foreign Keys=True turns on FK enforcement for every connection.
        public static readonly string ConnectionString =
            "Data Source=" + DbPath + ";Foreign Keys=True";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        /// <summary>SELECT -> DataTable (use for grids and lookups).</summary>
        public static DataTable GetTable(string sql, params SqliteParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                var table = new DataTable();
                using (var reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
                return table;
            }
        }

        /// <summary>INSERT / UPDATE / DELETE -> rows affected.</summary>
        public static int Execute(string sql, params SqliteParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Returns the first column of the first row (COUNT, SUM, new ID...).</summary>
        public static object Scalar(string sql, params SqliteParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Quick check used on startup.</summary>
        public static bool CanConnect(out string error)
        {
            try
            {
                EnsureDatabase();
                using (var conn = GetConnection())
                {
                    conn.Open();
                    error = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Creates the database file, all tables and the sample data
        /// if they do not exist yet. Safe to call every time the app starts.
        /// </summary>
        public static void EnsureDatabase()
        {
            Directory.CreateDirectory(DbFolder);

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqliteCommand(Schema, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                SeedIfEmpty(conn);
            }
        }

        private static void SeedIfEmpty(SqliteConnection conn)
        {
            if (Count(conn, "Users") == 0)
            {
                Run(conn,
                    "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES " +
                    "('admin',   '" + PasswordHelper.Hash("admin123") + "', 'Shop Administrator', 'Admin')," +
                    "('cashier', '" + PasswordHelper.Hash("cashier123") + "', 'Shop Cashier',       'Cashier');");
            }

            if (Count(conn, "Categories") == 0)
            {
                Run(conn, @"
INSERT INTO Categories (CategoryName, Description) VALUES
 ('Engine Parts',  'Pistons, gaskets, spark plugs, filters'),
 ('Oils & Fluids', 'Engine oil, brake fluid, coolant'),
 ('Tires & Tubes', 'Tires, inner tubes, valves'),
 ('Brakes',        'Brake pads, shoes, discs'),
 ('Electrical',    'Batteries, bulbs, fuses, wiring'),
 ('Accessories',   'Helmets, mirrors, grips, covers');");
            }

            if (Count(conn, "Suppliers") == 0)
            {
                Run(conn, @"
INSERT INTO Suppliers (SupplierName, ContactNo, Address) VALUES
 ('Sample Moto Parts Trading', '09170000001', 'Cebu City'),
 ('Sample Lubricants Depot',   '09170000002', 'Mandaue City');");
            }

            if (Count(conn, "Products") == 0)
            {
                Run(conn, @"
INSERT INTO Products (SKU, ProductName, CategoryId, Brand, CostPrice, UnitPrice, StockQty, ReorderLevel) VALUES
 ('ENG-001', 'Spark Plug',             1, 'NGK',      90.00,  130.00, 40, 10),
 ('OIL-001', 'Engine Oil 1L 10W-40',   2, 'Motul',   380.00,  480.00, 25, 10),
 ('TIR-001', 'Tire 80/90-17 Tubeless', 3, 'Michelin',1250.00,1550.00, 12,  4),
 ('BRK-001', 'Brake Pad Set (Front)',  4, 'Daytona', 180.00,  260.00, 20,  6),
 ('ELC-001', 'Motorcycle Battery 12V', 5, 'Motolite',850.00, 1100.00,  8,  3),
 ('ACC-001', 'Side Mirror (Pair)',     6, 'Generic', 150.00,  250.00, 15,  5);");
            }

            if (Count(conn, "Customers") == 0)
            {
                Run(conn, @"
INSERT INTO Customers (FullName, ContactNo, Address, MotorcycleModel, PlateNo) VALUES
 ('Juan Dela Cruz', '09171234567', 'Cebu City', 'Honda Click 125', 'ABC 1234');");
            }
        }

        private static long Count(SqliteConnection conn, string table)
        {
            using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM " + table, conn))
            {
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static void Run(SqliteConnection conn, string sql)
        {
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------
        //  SCHEMA (SQLite). IF NOT EXISTS makes it safe to run every time.
        // ------------------------------------------------------------
        private const string Schema = @"
CREATE TABLE IF NOT EXISTS Users (
    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    FullName     TEXT NOT NULL,
    Role         TEXT NOT NULL CHECK (Role IN ('Admin','Cashier')),
    IsActive     INTEGER NOT NULL DEFAULT 1,
    CreatedAt    TEXT NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE TABLE IF NOT EXISTS Categories (
    CategoryId   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT NOT NULL UNIQUE,
    Description  TEXT NULL
);

CREATE TABLE IF NOT EXISTS Suppliers (
    SupplierId   INTEGER PRIMARY KEY AUTOINCREMENT,
    SupplierName TEXT NOT NULL,
    ContactNo    TEXT NULL,
    Address      TEXT NULL,
    IsActive     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Products (
    ProductId    INTEGER PRIMARY KEY AUTOINCREMENT,
    SKU          TEXT NOT NULL UNIQUE,
    ProductName  TEXT NOT NULL,
    CategoryId   INTEGER NOT NULL REFERENCES Categories(CategoryId),
    Brand        TEXT NULL,
    CostPrice    REAL NOT NULL DEFAULT 0 CHECK (CostPrice >= 0),
    UnitPrice    REAL NOT NULL CHECK (UnitPrice >= 0),
    StockQty     INTEGER NOT NULL DEFAULT 0 CHECK (StockQty >= 0),
    ReorderLevel INTEGER NOT NULL DEFAULT 5,
    IsActive     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Customers (
    CustomerId      INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName        TEXT NOT NULL,
    ContactNo       TEXT NULL,
    Address         TEXT NULL,
    MotorcycleModel TEXT NULL,
    PlateNo         TEXT NULL,
    CreatedAt       TEXT NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE TABLE IF NOT EXISTS Sales (
    SaleId        INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleDate      TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    CustomerId    INTEGER NULL REFERENCES Customers(CustomerId),
    UserId        INTEGER NOT NULL REFERENCES Users(UserId),
    Discount      REAL NOT NULL DEFAULT 0,
    TotalAmount   REAL NOT NULL,
    AmountPaid    REAL NOT NULL,
    ChangeAmount  REAL NOT NULL DEFAULT 0,
    PaymentMethod TEXT NOT NULL DEFAULT 'Cash' CHECK (PaymentMethod IN ('Cash','GCash','Card'))
);

CREATE TABLE IF NOT EXISTS SaleItems (
    SaleItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId     INTEGER NOT NULL REFERENCES Sales(SaleId) ON DELETE CASCADE,
    ProductId  INTEGER NOT NULL REFERENCES Products(ProductId),
    Quantity   INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice  REAL NOT NULL,
    LineTotal  REAL GENERATED ALWAYS AS (Quantity * UnitPrice) STORED
);

CREATE TABLE IF NOT EXISTS StockIn (
    StockInId    INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId    INTEGER NOT NULL REFERENCES Products(ProductId),
    SupplierId   INTEGER NULL REFERENCES Suppliers(SupplierId),
    UserId       INTEGER NOT NULL REFERENCES Users(UserId),
    Quantity     INTEGER NOT NULL CHECK (Quantity > 0),
    UnitCost     REAL NOT NULL,
    DateReceived TEXT NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE INDEX IF NOT EXISTS IX_Sales_SaleDate    ON Sales(SaleDate);
CREATE INDEX IF NOT EXISTS IX_SaleItems_SaleId  ON SaleItems(SaleId);

CREATE VIEW IF NOT EXISTS vw_LowStock AS
SELECT p.ProductId, p.SKU, p.ProductName, c.CategoryName, p.StockQty, p.ReorderLevel
FROM Products p
JOIN Categories c ON c.CategoryId = p.CategoryId
WHERE p.IsActive = 1 AND p.StockQty <= p.ReorderLevel;

CREATE VIEW IF NOT EXISTS vw_DailySales AS
SELECT date(SaleDate)  AS SaleDay,
       COUNT(*)        AS TransactionCount,
       SUM(TotalAmount) AS TotalSales
FROM Sales
GROUP BY date(SaleDate);
";
    }

    /// <summary>SHA-256 hex (UPPERCASE).</summary>
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes); // uppercase hex
        }
    }

    /// <summary>Who is logged in right now.</summary>
    public static class Session
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; } = "";
        public static string Role { get; set; } = "";
        public static bool IsAdmin => Role == "Admin";
    }
}