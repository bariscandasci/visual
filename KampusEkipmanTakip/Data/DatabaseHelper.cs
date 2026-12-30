using Microsoft.Data.Sqlite;
using KampusEkipmanTakip.Models;

namespace KampusEkipmanTakip.Data
{
    /// <summary>
    /// SQLite veritabanı bağlantısını, tablo oluşturmayı ve tüm CRUD (Ekle, Oku, Güncelle, Sil)
    /// işlemlerini yöneten yardımcı sınıf.
    /// </summary>
    public static class DatabaseHelper
    {
        // Veritabanı dosyası uygulamanın çalıştığı klasörde otomatik oluşur
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kampus_ekipman.db");
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        // Oturum açan aktif kullanıcıyı tutar
        public static User? CurrentUser { get; set; }

        private static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            // SQLite'da Foreign Key (Yabancı Anahtar) desteğini aktif et
            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return conn;
        }

        /// <summary>
        /// 4 ilişkisel tabloyu oluşturur ve tablo boşsa örnek başlangıç verilerini ekler.
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = conn.CreateCommand();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        FullName TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Categories (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CategoryName TEXT NOT NULL UNIQUE
                    );

                    CREATE TABLE IF NOT EXISTS Equipments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EquipmentName TEXT NOT NULL,
                        CategoryId INTEGER NOT NULL,
                        Condition TEXT NOT NULL,
                        IsAvailable INTEGER NOT NULL DEFAULT 1,
                        DailyFee REAL NOT NULL DEFAULT 0,
                        FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS Borrowings (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EquipmentId INTEGER NOT NULL,
                        BorrowerName TEXT NOT NULL,
                        BorrowerPhone TEXT NOT NULL,
                        BorrowDate TEXT NOT NULL,
                        DueDate TEXT NOT NULL,
                        IsReturned INTEGER NOT NULL DEFAULT 0,
                        TotalCost REAL NOT NULL DEFAULT 0,
                        CreatedByUserId INTEGER NOT NULL,
                        FOREIGN KEY (EquipmentId) REFERENCES Equipments(Id) ON DELETE CASCADE,
                        FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id) ON DELETE RESTRICT
                    );
                ";
                cmd.ExecuteNonQuery();

                SeedInitialData(conn);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı başlatılırken hata oluştu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SeedInitialData(SqliteConnection conn)
        {
            using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Users;";
            long userCount = (long)(checkCmd.ExecuteScalar() ?? 0L);

            if (userCount > 0) return; // Zaten veri varsa tekrar ekleme

            using var seedCmd = conn.CreateCommand();
            seedCmd.CommandText = @"
                INSERT INTO Users (Username, Password, FullName, Role) VALUES
                ('admin', '1234', 'Emirhan Yılmaz (Başkan)', 'Admin'),
                ('gorevli', '1234', 'Ayşe Demir (Görevli)', 'Staff');

                INSERT INTO Categories (CategoryName) VALUES
                ('Kamera & Video'),
                ('Ses Sistemi'),
                ('Kamp & Doğa'),
                ('Robotik & Sunum');

                INSERT INTO Equipments (EquipmentName, CategoryId, Condition, IsAvailable, DailyFee) VALUES
                ('Canon EOS M50 Kamera', 1, 'İyi', 0, 50),
                ('Manfrotto Tripod', 1, 'Yeni', 1, 20),
                ('Rode Wireless Mikrofon', 2, 'İyi', 1, 35),
                ('3 Kişilik Kamp Çadırı', 3, 'Orta', 0, 40),
                ('Arduino Başlangıç Seti', 4, 'Yeni', 1, 15),
                ('Epson Projektör', 4, 'İyi', 1, 60);

                INSERT INTO Borrowings (EquipmentId, BorrowerName, BorrowerPhone, BorrowDate, DueDate, IsReturned, TotalCost, CreatedByUserId) VALUES
                (1, 'Mehmet Kaya', '0532 111 2233', '2026-12-14', '2026-12-17', 0, 150, 1),
                (4, 'Zeynep Aksoy', '0544 222 3344', '2026-12-15', '2026-12-18', 0, 120, 2),
                (2, 'Can Öztürk', '0555 333 4455', '2026-12-10', '2026-12-12', 1, 40, 1);
            ";
            seedCmd.ExecuteNonQuery();
        }

        // ==================== 1. KULLANICI / GİRİŞ İŞLEMLERİ ====================

        public static User? AuthenticateUser(string username, string password)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Password, FullName, Role FROM Users WHERE Username = @u AND Password = @p;";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Password = reader.GetString(2),
                    FullName = reader.GetString(3),
                    Role = reader.GetString(4)
                };
            }
            return null;
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Password, FullName, Role FROM Users ORDER BY Id;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Password = reader.GetString(2),
                    FullName = reader.GetString(3),
                    Role = reader.GetString(4)
                });
            }
            return list;
        }

        public static void AddUser(User user)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@u, @p, @f, @r);";
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@p", user.Password);
            cmd.Parameters.AddWithValue("@f", user.FullName);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== 2. KATEGORİ İŞLEMLERİ ====================

        public static List<Category> GetAllCategories()
        {
            var list = new List<Category>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, CategoryName FROM Categories ORDER BY CategoryName;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    CategoryName = reader.GetString(1)
                });
            }
            return list;
        }

        public static void AddCategory(string categoryName)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Categories (CategoryName) VALUES (@name);";
            cmd.Parameters.AddWithValue("@name", categoryName);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteCategory(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Categories WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== 3. EKİPMAN CRUD İŞLEMLERİ ====================

        public static List<Equipment> GetAllEquipments(string searchText = "", int? categoryId = null, bool onlyAvailable = false)
        {
            var list = new List<Equipment>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();

            string sql = @"
                SELECT e.Id, e.EquipmentName, e.CategoryId, c.CategoryName, e.Condition, e.IsAvailable, e.DailyFee
                FROM Equipments e
                INNER JOIN Categories c ON e.CategoryId = c.Id
                WHERE 1=1 ";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                sql += " AND e.EquipmentName LIKE @search ";
                cmd.Parameters.AddWithValue("@search", $"%{searchText.Trim()}%");
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                sql += " AND e.CategoryId = @catId ";
                cmd.Parameters.AddWithValue("@catId", categoryId.Value);
            }
            if (onlyAvailable)
            {
                sql += " AND e.IsAvailable = 1 ";
            }

            sql += " ORDER BY e.Id DESC;";
            cmd.CommandText = sql;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Equipment
                {
                    Id = reader.GetInt32(0),
                    EquipmentName = reader.GetString(1),
                    CategoryId = reader.GetInt32(2),
                    CategoryName = reader.GetString(3),
                    Condition = reader.GetString(4),
                    IsAvailable = reader.GetInt32(5) == 1,
                    DailyFee = reader.GetDecimal(6)
                });
            }
            return list;
        }

        public static void AddEquipment(Equipment eq)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Equipments (EquipmentName, CategoryId, Condition, IsAvailable, DailyFee)
                VALUES (@name, @catId, @cond, @avail, @fee);";
            cmd.Parameters.AddWithValue("@name", eq.EquipmentName);
            cmd.Parameters.AddWithValue("@catId", eq.CategoryId);
            cmd.Parameters.AddWithValue("@cond", eq.Condition);
            cmd.Parameters.AddWithValue("@avail", eq.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@fee", eq.DailyFee);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateEquipment(Equipment eq)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Equipments
                SET EquipmentName = @name, CategoryId = @catId, Condition = @cond, IsAvailable = @avail, DailyFee = @fee
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@name", eq.EquipmentName);
            cmd.Parameters.AddWithValue("@catId", eq.CategoryId);
            cmd.Parameters.AddWithValue("@cond", eq.Condition);
            cmd.Parameters.AddWithValue("@avail", eq.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@fee", eq.DailyFee);
            cmd.Parameters.AddWithValue("@id", eq.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteEquipment(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Equipments WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== 4. ÖDÜNÇ & İADE İŞLEMLERİ ====================

        public static List<Borrowing> GetAllBorrowings(string filterMode = "All")
        {
            var list = new List<Borrowing>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();

            string sql = @"
                SELECT b.Id, b.EquipmentId, e.EquipmentName, b.BorrowerName, b.BorrowerPhone,
                       b.BorrowDate, b.DueDate, b.IsReturned, b.TotalCost, b.CreatedByUserId, u.Username
                FROM Borrowings b
                INNER JOIN Equipments e ON b.EquipmentId = e.Id
                INNER JOIN Users u ON b.CreatedByUserId = u.Id
                WHERE 1=1 ";

            if (filterMode == "Active")
                sql += " AND b.IsReturned = 0 ";
            else if (filterMode == "Returned")
                sql += " AND b.IsReturned = 1 ";

            sql += " ORDER BY b.Id DESC;";
            cmd.CommandText = sql;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Borrowing
                {
                    Id = reader.GetInt32(0),
                    EquipmentId = reader.GetInt32(1),
                    EquipmentName = reader.GetString(2),
                    BorrowerName = reader.GetString(3),
                    BorrowerPhone = reader.GetString(4),
                    BorrowDate = DateTime.Parse(reader.GetString(5)),
                    DueDate = DateTime.Parse(reader.GetString(6)),
                    IsReturned = reader.GetInt32(7) == 1,
                    TotalCost = reader.GetDecimal(8),
                    CreatedByUserId = reader.GetInt32(9),
                    CreatedByUsername = reader.GetString(10)
                });
            }
            return list;
        }

        public static void CreateBorrowing(Borrowing b)
        {
            using var conn = GetConnection();
            using var trans = conn.BeginTransaction();

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = trans;
                cmd.CommandText = @"
                    INSERT INTO Borrowings (EquipmentId, BorrowerName, BorrowerPhone, BorrowDate, DueDate, IsReturned, TotalCost, CreatedByUserId)
                    VALUES (@eqId, @bName, @bPhone, @bDate, @dDate, 0, @cost, @userId);";
                cmd.Parameters.AddWithValue("@eqId", b.EquipmentId);
                cmd.Parameters.AddWithValue("@bName", b.BorrowerName);
                cmd.Parameters.AddWithValue("@bPhone", b.BorrowerPhone);
                cmd.Parameters.AddWithValue("@bDate", b.BorrowDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@dDate", b.DueDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@cost", b.TotalCost);
                cmd.Parameters.AddWithValue("@userId", b.CreatedByUserId);
                cmd.ExecuteNonQuery();

                // Ekipmanı "Ödünçte" (IsAvailable = 0) olarak güncelle
                using var updateCmd = conn.CreateCommand();
                updateCmd.Transaction = trans;
                updateCmd.CommandText = "UPDATE Equipments SET IsAvailable = 0 WHERE Id = @eqId;";
                updateCmd.Parameters.AddWithValue("@eqId", b.EquipmentId);
                updateCmd.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public static void ReturnBorrowing(int borrowingId, int equipmentId)
        {
            using var conn = GetConnection();
            using var trans = conn.BeginTransaction();

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = trans;
                cmd.CommandText = "UPDATE Borrowings SET IsReturned = 1 WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", borrowingId);
                cmd.ExecuteNonQuery();

                // Ekipmanı tekrar "Müsait" (IsAvailable = 1) yap
                using var updateCmd = conn.CreateCommand();
                updateCmd.Transaction = trans;
                updateCmd.CommandText = "UPDATE Equipments SET IsAvailable = 1 WHERE Id = @eqId;";
                updateCmd.Parameters.AddWithValue("@eqId", equipmentId);
                updateCmd.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public static void DeleteBorrowing(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Borrowings WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ==================== 5. ÖZET VE RAPOR SORGULARI ====================

        public static (int TotalEquipments, int AvailableEquipments, int ActiveBorrowings, decimal TotalRevenue) GetDashboardStats()
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT COUNT(*) FROM Equipments;";
            int totalEq = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "SELECT COUNT(*) FROM Equipments WHERE IsAvailable = 1;";
            int availEq = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "SELECT COUNT(*) FROM Borrowings WHERE IsReturned = 0;";
            int activeBor = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "SELECT IFNULL(SUM(TotalCost), 0) FROM Borrowings;";
            decimal revenue = Convert.ToDecimal(cmd.ExecuteScalar());

            return (totalEq, availEq, activeBor, revenue);
        }

        public static List<CategoryReportRow> GetCategoryReport()
        {
            var list = new List<CategoryReportRow>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT c.CategoryName,
                       COUNT(DISTINCT e.Id) AS EkipmanSayisi,
                       COUNT(b.Id) AS OduncSayisi,
                       IFNULL(SUM(b.TotalCost), 0) AS ToplamGelir
                FROM Categories c
                LEFT JOIN Equipments e ON c.Id = e.CategoryId
                LEFT JOIN Borrowings b ON e.Id = b.EquipmentId
                GROUP BY c.Id, c.CategoryName
                ORDER BY OduncSayisi DESC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CategoryReportRow
                {
                    CategoryName = reader.GetString(0),
                    EquipmentCount = reader.GetInt32(1),
                    BorrowCount = reader.GetInt32(2),
                    TotalRevenue = reader.GetDecimal(3)
                });
            }
            return list;
        }
    }

    public class CategoryReportRow
    {
        public string CategoryName { get; set; } = string.Empty;
        public int EquipmentCount { get; set; }
        public int BorrowCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
