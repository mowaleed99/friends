using System;
using System.Collections.Generic;
using System.IO;
using Friends.Models;
using Microsoft.Data.Sqlite;

namespace Friends.Services
{
    public static class DatabaseService
    {
        public static string DatabasePath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data", "Friends.db");

        private static string ConnectionString => $"Data Source={DatabasePath}";

        static DatabaseService()
        {
            InitializeDatabase();
        }

        public static void InitializeDatabase()
        {
            var dir = Path.GetDirectoryName(DatabasePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            if (File.Exists(DatabasePath))
            {
                try
                {
                    var backupDir = Path.Combine(dir!, "Backups");
                    Directory.CreateDirectory(backupDir);
                    var backupFile = Path.Combine(backupDir, $"Friends_{DateTime.Today:yyyyMMdd}.db");
                    if (!File.Exists(backupFile)) File.Copy(DatabasePath, backupFile, false);
                }
                catch { }
            }

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Items (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    BuyPrice REAL NOT NULL,
                    SellPrice REAL NOT NULL,
                    WholesalePrice REAL NOT NULL DEFAULT 0,
                    Qty REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Invoices (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerName TEXT NOT NULL,
                    Date TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    Total REAL NOT NULL,
                    Profit REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS CapitalEntries (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Description TEXT NOT NULL,
                    Date TEXT NOT NULL,
                    Amount REAL NOT NULL,
                    EntryType TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS FixedAssets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    PurchaseDate TEXT NOT NULL,
                    Cost REAL NOT NULL,
                    AnnualRate REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Expenses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Description TEXT NOT NULL,
                    Date TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Amount REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Suppliers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Balance REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Repairs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerName TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Device TEXT NOT NULL,
                    Issue TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    Cost REAL NOT NULL,
                    Date TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Partners (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    SharePercent REAL NOT NULL,
                    CapitalPaid REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Customers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Balance REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    BaseSalary REAL NOT NULL,
                    Bonus REAL NOT NULL,
                    Deductions REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Contracts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerName TEXT NOT NULL,
                    Title TEXT NOT NULL,
                    TotalAmount REAL NOT NULL,
                    PaidAmount REAL NOT NULL,
                    NextDueDate TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS AppSettings (
                    Key TEXT PRIMARY KEY,
                    Value TEXT NOT NULL
                );";
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                message = $"متصل بقاعدة البيانات المحلية:\n{DatabasePath}";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static List<InventoryItem> GetInventoryItems()
        {
            var list = new List<InventoryItem>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, Category, BuyPrice, SellPrice, Qty FROM Items ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new InventoryItem
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Category = r.GetString(2),
                    BuyPrice = Convert.ToDecimal(r.GetDouble(3)),
                    Price = Convert.ToDecimal(r.GetDouble(4)),
                    Qty = Convert.ToDecimal(r.GetDouble(5))
                });
            }
            return list;
        }

        public static void AddInventoryItem(InventoryItem item)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Items (Name, Category, BuyPrice, SellPrice, Qty) VALUES ($n, $c, $b, $s, $q)", conn);
            cmd.Parameters.AddWithValue("$n", item.Name);
            cmd.Parameters.AddWithValue("$c", item.Category);
            cmd.Parameters.AddWithValue("$b", (double)item.BuyPrice);
            cmd.Parameters.AddWithValue("$s", (double)item.Price);
            cmd.Parameters.AddWithValue("$q", (double)item.Qty);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<InvoiceRecord> GetRecentInvoices()
        {
            var list = new List<InvoiceRecord>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, CustomerName, Date, Type, Total, Profit FROM Invoices ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new InvoiceRecord
                {
                    Id = r.GetInt32(0),
                    CustomerName = r.GetString(1),
                    Date = DateTime.Parse(r.GetString(2)),
                    Type = r.GetString(3),
                    Total = Convert.ToDecimal(r.GetDouble(4)),
                    Profit = Convert.ToDecimal(r.GetDouble(5))
                });
            }
            return list;
        }

        public static void AddInvoice(InvoiceRecord inv)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Invoices (CustomerName, Date, Type, Total, Profit) VALUES ($c, $d, $t, $tot, $p)", conn);
            cmd.Parameters.AddWithValue("$c", inv.CustomerName);
            cmd.Parameters.AddWithValue("$d", inv.Date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$t", inv.Type);
            cmd.Parameters.AddWithValue("$tot", (double)inv.Total);
            cmd.Parameters.AddWithValue("$p", (double)inv.Profit);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<CapitalEntry> GetCapitalEntries()
        {
            var list = new List<CapitalEntry>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Description, Date, Amount, EntryType FROM CapitalEntries ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CapitalEntry
                {
                    Id = r.GetInt32(0),
                    Description = r.GetString(1),
                    Date = DateTime.Parse(r.GetString(2)),
                    Amount = Convert.ToDecimal(r.GetDouble(3)),
                    EntryType = r.GetString(4)
                });
            }
            return list;
        }

        public static void AddCapitalEntry(CapitalEntry entry)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO CapitalEntries (Description, Date, Amount, EntryType) VALUES ($d, $dt, $a, $t)", conn);
            cmd.Parameters.AddWithValue("$d", entry.Description);
            cmd.Parameters.AddWithValue("$dt", entry.Date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$a", (double)entry.Amount);
            cmd.Parameters.AddWithValue("$t", entry.EntryType);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<FixedAsset> GetFixedAssets()
        {
            var list = new List<FixedAsset>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, PurchaseDate, Cost, AnnualRate FROM FixedAssets ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new FixedAsset
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    PurchaseDate = DateTime.Parse(r.GetString(2)),
                    Cost = Convert.ToDecimal(r.GetDouble(3)),
                    AnnualRate = Convert.ToDecimal(r.GetDouble(4))
                });
            }
            return list;
        }

        public static void AddFixedAsset(FixedAsset asset)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO FixedAssets (Name, PurchaseDate, Cost, AnnualRate) VALUES ($n, $d, $c, $r)", conn);
            cmd.Parameters.AddWithValue("$n", asset.Name);
            cmd.Parameters.AddWithValue("$d", asset.PurchaseDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$c", (double)asset.Cost);
            cmd.Parameters.AddWithValue("$r", (double)asset.AnnualRate);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<ExpenseEntry> GetExpenses()
        {
            var list = new List<ExpenseEntry>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Description, Date, Category, Amount FROM Expenses ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ExpenseEntry
                {
                    Id = r.GetInt32(0),
                    Description = r.GetString(1),
                    Date = DateTime.Parse(r.GetString(2)),
                    Category = r.GetString(3),
                    Amount = Convert.ToDecimal(r.GetDouble(4))
                });
            }
            return list;
        }

        public static void AddExpense(ExpenseEntry exp)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Expenses (Description, Date, Category, Amount) VALUES ($d, $dt, $c, $a)", conn);
            cmd.Parameters.AddWithValue("$d", exp.Description);
            cmd.Parameters.AddWithValue("$dt", exp.Date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$c", exp.Category);
            cmd.Parameters.AddWithValue("$a", (double)exp.Amount);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<dynamic> GetAccounts()
        {
            var capital = GetCapitalEntries();
            var assets = GetFixedAssets();
            var invoices = GetRecentInvoices();
            var expenses = GetExpenses();

            decimal netCap = 0;
            foreach (var c in capital)
                netCap += c.EntryType.Contains("مسحوبات") ? -c.Amount : c.Amount;

            decimal assetsVal = 0;
            foreach (var a in assets) assetsVal += a.BookValue;

            decimal salesTotal = 0;
            foreach (var i in invoices) salesTotal += i.Total;

            decimal expTotal = 0;
            foreach (var e in expenses) expTotal += e.Amount;

            return new List<dynamic>
            {
                new { Id = 1101, Name = "رأس المال الصافي / Net Capital", Type = "حقوق ملكية / Equity", Balance = netCap },
                new { Id = 1201, Name = "الأصول الثابتة (بعد الإهلاك) / Fixed Assets", Type = "أصول / Assets", Balance = assetsVal },
                new { Id = 4101, Name = "إجمالي المبيعات / Total Sales", Type = "إيرادات / Revenue", Balance = salesTotal },
                new { Id = 5101, Name = "المصروفات / Expenses", Type = "مصروفات / Expenses", Balance = expTotal }
            };
        }

        public static List<Supplier> GetSuppliers()
        {
            var list = new List<Supplier>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, Phone, Balance FROM Suppliers ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Supplier
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Phone = r.GetString(2),
                    Balance = Convert.ToDecimal(r.GetDouble(3))
                });
            }
            return list;
        }

        public static void AddSupplier(Supplier s)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Suppliers (Name, Phone, Balance) VALUES ($n, $p, $b)", conn);
            cmd.Parameters.AddWithValue("$n", s.Name);
            cmd.Parameters.AddWithValue("$p", s.Phone);
            cmd.Parameters.AddWithValue("$b", (double)s.Balance);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static void DeductItemQty(int itemId, decimal qty)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("UPDATE Items SET Qty = MAX(0, Qty - $q) WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$q", (double)qty);
            cmd.Parameters.AddWithValue("$id", itemId);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static void AddItemQty(int itemId, decimal qty)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("UPDATE Items SET Qty = Qty + $q WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$q", (double)qty);
            cmd.Parameters.AddWithValue("$id", itemId);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<RepairTicket> GetRepairs()
        {
            var list = new List<RepairTicket>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, CustomerName, Phone, Device, Issue, Status, Cost, Date FROM Repairs ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new RepairTicket
                {
                    Id = r.GetInt32(0),
                    CustomerName = r.GetString(1),
                    Phone = r.GetString(2),
                    Device = r.GetString(3),
                    Issue = r.GetString(4),
                    Status = r.GetString(5),
                    Cost = Convert.ToDecimal(r.GetDouble(6)),
                    Date = DateTime.Parse(r.GetString(7))
                });
            }
            return list;
        }

        public static void AddRepair(RepairTicket t)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Repairs (CustomerName, Phone, Device, Issue, Status, Cost, Date) VALUES ($c, $p, $d, $i, $s, $cost, $dt)", conn);
            cmd.Parameters.AddWithValue("$c", t.CustomerName);
            cmd.Parameters.AddWithValue("$p", t.Phone);
            cmd.Parameters.AddWithValue("$d", t.Device);
            cmd.Parameters.AddWithValue("$i", t.Issue);
            cmd.Parameters.AddWithValue("$s", t.Status);
            cmd.Parameters.AddWithValue("$cost", (double)t.Cost);
            cmd.Parameters.AddWithValue("$dt", t.Date.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<Partner> GetPartners()
        {
            var list = new List<Partner>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, SharePercent, CapitalPaid FROM Partners ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Partner
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    SharePercent = Convert.ToDecimal(r.GetDouble(2)),
                    CapitalPaid = Convert.ToDecimal(r.GetDouble(3))
                });
            }
            return list;
        }

        public static void AddPartner(Partner p)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Partners (Name, SharePercent, CapitalPaid) VALUES ($n, $s, $c)", conn);
            cmd.Parameters.AddWithValue("$n", p.Name);
            cmd.Parameters.AddWithValue("$s", (double)p.SharePercent);
            cmd.Parameters.AddWithValue("$c", (double)p.CapitalPaid);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<Customer> GetCustomers()
        {
            var list = new List<Customer>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, Phone, Balance FROM Customers ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Customer
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Phone = r.GetString(2),
                    Balance = Convert.ToDecimal(r.GetDouble(3))
                });
            }
            return list;
        }

        public static void AddCustomer(Customer c)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Customers (Name, Phone, Balance) VALUES ($n, $p, $b)", conn);
            cmd.Parameters.AddWithValue("$n", c.Name);
            cmd.Parameters.AddWithValue("$p", c.Phone);
            cmd.Parameters.AddWithValue("$b", (double)c.Balance);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<Employee> GetEmployees()
        {
            var list = new List<Employee>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Name, Role, BaseSalary, Bonus, Deductions FROM Employees ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Employee
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Role = r.GetString(2),
                    BaseSalary = Convert.ToDecimal(r.GetDouble(3)),
                    Bonus = Convert.ToDecimal(r.GetDouble(4)),
                    Deductions = Convert.ToDecimal(r.GetDouble(5))
                });
            }
            return list;
        }

        public static void AddEmployee(Employee e)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Employees (Name, Role, BaseSalary, Bonus, Deductions) VALUES ($n, $r, $s, $b, $d)", conn);
            cmd.Parameters.AddWithValue("$n", e.Name);
            cmd.Parameters.AddWithValue("$r", e.Role);
            cmd.Parameters.AddWithValue("$s", (double)e.BaseSalary);
            cmd.Parameters.AddWithValue("$b", (double)e.Bonus);
            cmd.Parameters.AddWithValue("$d", (double)e.Deductions);
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static List<ContractRecord> GetContracts()
        {
            var list = new List<ContractRecord>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, CustomerName, Title, TotalAmount, PaidAmount, NextDueDate FROM Contracts ORDER BY Id DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ContractRecord
                {
                    Id = r.GetInt32(0),
                    CustomerName = r.GetString(1),
                    Title = r.GetString(2),
                    TotalAmount = Convert.ToDecimal(r.GetDouble(3)),
                    PaidAmount = Convert.ToDecimal(r.GetDouble(4)),
                    NextDueDate = DateTime.Parse(r.GetString(5))
                });
            }
            return list;
        }

        public static void AddContract(ContractRecord c)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Contracts (CustomerName, Title, TotalAmount, PaidAmount, NextDueDate) VALUES ($c, $t, $tot, $p, $dt)", conn);
            cmd.Parameters.AddWithValue("$c", c.CustomerName);
            cmd.Parameters.AddWithValue("$t", c.Title);
            cmd.Parameters.AddWithValue("$tot", (double)c.TotalAmount);
            cmd.Parameters.AddWithValue("$p", (double)c.PaidAmount);
            cmd.Parameters.AddWithValue("$dt", c.NextDueDate.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();

            try
            {
                using var alter = new SqliteCommand("ALTER TABLE Items ADD COLUMN WholesalePrice REAL NOT NULL DEFAULT 0;", conn);
                alter.ExecuteNonQuery();
            }
            catch { }
            try
            {
                using var alter2 = new SqliteCommand("ALTER TABLE Items ADD COLUMN Barcode TEXT NOT NULL DEFAULT '';", conn);
                alter2.ExecuteNonQuery();
            }
            catch { }
        }

        public static void DeleteById(string tableName, int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand($"DELETE FROM {tableName} WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateInventoryItem(InventoryItem item)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "UPDATE Items SET Name = $n, Category = $c, BuyPrice = $b, SellPrice = $s, WholesalePrice = $w, Qty = $q WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$n", item.Name);
            cmd.Parameters.AddWithValue("$c", item.Category);
            cmd.Parameters.AddWithValue("$b", (double)item.BuyPrice);
            cmd.Parameters.AddWithValue("$s", (double)item.Price);
            cmd.Parameters.AddWithValue("$w", (double)item.WholesalePrice);
            cmd.Parameters.AddWithValue("$q", (double)item.Qty);
            cmd.Parameters.AddWithValue("$id", item.Id);
            cmd.ExecuteNonQuery();
        }

        public static string GetSetting(string key, string defaultValue = "")
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Value FROM AppSettings WHERE Key = $k", conn);
            cmd.Parameters.AddWithValue("$k", key);
            var res = cmd.ExecuteScalar();
            return res?.ToString() ?? defaultValue;
        }

        public static void SaveSetting(string key, string value)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO AppSettings (Key, Value) VALUES ($k, $v) ON CONFLICT(Key) DO UPDATE SET Value = $v", conn);
            cmd.Parameters.AddWithValue("$k", key);
            cmd.Parameters.AddWithValue("$v", value);
            cmd.ExecuteNonQuery();
        }
    }
}
