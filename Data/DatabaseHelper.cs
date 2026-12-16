using Microsoft.Data.Sqlite;
using SchoolClinicSystem.Models;

namespace SchoolClinicSystem.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ClinicRecords.db");
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Users table
            var createUsers = connection.CreateCommand();
            createUsers.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    FullName TEXT NOT NULL
                );";
            createUsers.ExecuteNonQuery();

            // Patients table
            var createPatients = connection.CreateCommand();
            createPatients.CommandText = @"
                CREATE TABLE IF NOT EXISTS Patients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientName TEXT NOT NULL,
                    Age INTEGER NOT NULL,
                    CourseOrPosition TEXT,
                    VisitDate TEXT NOT NULL,
                    VisitTime TEXT NOT NULL,
                    ChiefComplaint TEXT,
                    MedicineOrTreatment TEXT,
                    Remarks TEXT,
                    AttendedBy TEXT
                );";
            createPatients.ExecuteNonQuery();

            // Medicines table
            var createMedicines = connection.CreateCommand();
            createMedicines.CommandText = @"
                CREATE TABLE IF NOT EXISTS Medicines (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE,
                    Stock INTEGER NOT NULL DEFAULT 0
                );";
            createMedicines.ExecuteNonQuery();

            // Default admin
            var checkUser = connection.CreateCommand();
            checkUser.CommandText = "SELECT COUNT(*) FROM Users";
            if ((long)checkUser.ExecuteScalar()! == 0)
            {
                var insertAdmin = connection.CreateCommand();
                insertAdmin.CommandText = "INSERT INTO Users (Username, Password, FullName) VALUES ('admin', 'admin123', 'Clinic Administrator');";
                insertAdmin.ExecuteNonQuery();
            }

            // Default medicines
            var checkMed = connection.CreateCommand();
            checkMed.CommandText = "SELECT COUNT(*) FROM Medicines";
            if ((long)checkMed.ExecuteScalar()! == 0)
            {
                string[] meds = {
                    "Biogesic", "Paracetamol", "Amoxicillin", "Mefenamic Acid",
                    "Lagundi", "Neozep", "Bioflu", "Loperamide", "Antacid",
                    "Cetirizine", "Ibuprofen", "Vitamin C"
                };

                foreach (var med in meds)
                {
                    var insert = connection.CreateCommand();
                    insert.CommandText = "INSERT INTO Medicines (Name, Stock) VALUES ($name, 50);";
                    insert.Parameters.AddWithValue("$name", med);
                    insert.ExecuteNonQuery();
                }
            }
        }

        // ---------- USER ----------
        public User? Authenticate(string username, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, Password, FullName FROM Users WHERE Username = $u AND Password = $p";
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$p", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Password = reader.GetString(2),
                    FullName = reader.GetString(3)
                };
            }
            return null;
        }

        // ---------- MEDICINES ----------
        public List<(string Name, int Stock)> GetAllMedicines()
        {
            var list = new List<(string, int)>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Name, Stock FROM Medicines ORDER BY Name";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((reader.GetString(0), reader.GetInt32(1)));
            }
            return list;
        }

        public int GetMedicineStock(string name)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Stock FROM Medicines WHERE Name = $name";
            cmd.Parameters.AddWithValue("$name", name);

            var result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public void DecreaseStock(string name)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Medicines SET Stock = Stock - 1 WHERE Name = $name AND Stock > 0";
            cmd.Parameters.AddWithValue("$name", name);
            cmd.ExecuteNonQuery();
        }

        public void AddStock(string name, int quantity)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Medicines SET Stock = Stock + $qty WHERE Name = $name";
            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$qty", quantity);
            cmd.ExecuteNonQuery();
        }

        public void AddNewMedicine(string name, int stock)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT OR IGNORE INTO Medicines (Name, Stock) VALUES ($name, $stock)";
            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$stock", stock);
            cmd.ExecuteNonQuery();
        }

        // ---------- PATIENTS ----------
        public void AddPatient(Patient patient)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Patients 
                (PatientName, Age, CourseOrPosition, VisitDate, VisitTime, ChiefComplaint, MedicineOrTreatment, Remarks, AttendedBy)
                VALUES ($name, $age, $course, $date, $time, $complaint, $medicine, $remarks, $attended);";

            cmd.Parameters.AddWithValue("$name", patient.PatientName);
            cmd.Parameters.AddWithValue("$age", patient.Age);
            cmd.Parameters.AddWithValue("$course", patient.CourseOrPosition ?? "");
            cmd.Parameters.AddWithValue("$date", patient.VisitDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$time", patient.VisitTime);
            cmd.Parameters.AddWithValue("$complaint", patient.ChiefComplaint ?? "");
            cmd.Parameters.AddWithValue("$medicine", patient.MedicineOrTreatment ?? "");
            cmd.Parameters.AddWithValue("$remarks", patient.Remarks ?? "");
            cmd.Parameters.AddWithValue("$attended", patient.AttendedBy);

            cmd.ExecuteNonQuery();

            // Only decrease stock if a real medicine was selected
            if (!string.IsNullOrWhiteSpace(patient.MedicineOrTreatment) &&
                patient.MedicineOrTreatment != "None")
            {
                DecreaseStock(patient.MedicineOrTreatment);
            }
        }

        public void UpdatePatient(Patient patient)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Patients SET
                    PatientName = $name,
                    Age = $age,
                    CourseOrPosition = $course,
                    VisitDate = $date,
                    VisitTime = $time,
                    ChiefComplaint = $complaint,
                    MedicineOrTreatment = $medicine,
                    Remarks = $remarks,
                    AttendedBy = $attended
                WHERE Id = $id;";

            cmd.Parameters.AddWithValue("$id", patient.Id);
            cmd.Parameters.AddWithValue("$name", patient.PatientName);
            cmd.Parameters.AddWithValue("$age", patient.Age);
            cmd.Parameters.AddWithValue("$course", patient.CourseOrPosition ?? "");
            cmd.Parameters.AddWithValue("$date", patient.VisitDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$time", patient.VisitTime);
            cmd.Parameters.AddWithValue("$complaint", patient.ChiefComplaint ?? "");
            cmd.Parameters.AddWithValue("$medicine", patient.MedicineOrTreatment ?? "");
            cmd.Parameters.AddWithValue("$remarks", patient.Remarks ?? "");
            cmd.Parameters.AddWithValue("$attended", patient.AttendedBy);

            cmd.ExecuteNonQuery();
        }

        public void DeletePatient(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Patients WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Patient> GetAllPatients()
        {
            var list = new List<Patient>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Patients ORDER BY VisitDate DESC, VisitTime DESC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapPatient(reader));

            return list;
        }

        public List<Patient> SearchPatients(string keyword)
        {
            var list = new List<Patient>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Patients 
                WHERE PatientName LIKE $k OR CourseOrPosition LIKE $k OR ChiefComplaint LIKE $k
                ORDER BY VisitDate DESC";
            cmd.Parameters.AddWithValue("$k", $"%{keyword}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapPatient(reader));

            return list;
        }

        public List<Patient> GetPatientsByDate(DateTime date)
        {
            var list = new List<Patient>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Patients WHERE VisitDate = $date ORDER BY VisitTime";
            cmd.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapPatient(reader));

            return list;
        }

        private Patient MapPatient(SqliteDataReader reader)
        {
            return new Patient
            {
                Id = reader.GetInt32(0),
                PatientName = reader.GetString(1),
                Age = reader.GetInt32(2),
                CourseOrPosition = reader.IsDBNull(3) ? "" : reader.GetString(3),
                VisitDate = DateTime.Parse(reader.GetString(4)),
                VisitTime = reader.GetString(5),
                ChiefComplaint = reader.IsDBNull(6) ? "" : reader.GetString(6),
                MedicineOrTreatment = reader.IsDBNull(7) ? "" : reader.GetString(7),
                Remarks = reader.IsDBNull(8) ? "" : reader.GetString(8),
                AttendedBy = reader.IsDBNull(9) ? "" : reader.GetString(9)
            };
        }
    }
}