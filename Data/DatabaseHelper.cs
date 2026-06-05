using System;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;

namespace AnimalShelter.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; } =
            "Server=(localdb)\\MSSQLLocalDB;Database=AnimalShelterDB;Trusted_Connection=True;MultipleActiveResultSets=true;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static async Task InitializeDatabase()
        {
            // if database exists, nothing to do
            try
            {
                using var conn = new SqlConnection(ConnectionString.Replace("Database=AnimalShelterDB;", ""));
                await conn.OpenAsync();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "IF DB_ID('AnimalShelterDB') IS NULL CREATE DATABASE AnimalShelterDB";
                await cmd.ExecuteNonQueryAsync();

                using var connToDb = new SqlConnection(ConnectionString);
                await connToDb.OpenAsync();
                var cmdInit = connToDb.CreateCommand();
                cmdInit.CommandText = GetInitializationScript();
                await cmdInit.ExecuteNonQueryAsync();
            }
            catch
            {
                // for initial scaffolding we just rethrow
                throw;
            }
        }

        private static string GetInitializationScript()
        {
            return @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Animals')
                BEGIN
                    CREATE TABLE Animals (
                        IdAnimal INT PRIMARY KEY IDENTITY(1,1),
                        Nume NVARCHAR(100) NOT NULL,
                        Specie NVARCHAR(50) NOT NULL,
                        Rasa NVARCHAR(100),
                        Varsta INT,
                        StatusAdoptie NVARCHAR(50) DEFAULT 'Disponibil'
                    )
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Adoptatori')
                BEGIN
                    CREATE TABLE Adoptatori (
                        IdAdoptator INT PRIMARY KEY IDENTITY(1,1),
                        Nume NVARCHAR(100) NOT NULL,
                        Prenume NVARCHAR(100) NOT NULL,
                        Telefon NVARCHAR(20),
                        Email NVARCHAR(100) UNIQUE
                    )
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Adoptii')
                BEGIN
                    CREATE TABLE Adoptii (
                        IdAdoptie INT PRIMARY KEY IDENTITY(1,1),
                        IdAnimal INT NOT NULL FOREIGN KEY REFERENCES Animals(IdAnimal),
                        IdAdoptator INT NOT NULL FOREIGN KEY REFERENCES Adoptatori(IdAdoptator),
                        DataAdoptie DATETIME DEFAULT GETDATE(),
                        TaxaAchitata DECIMAL(10,2)
                    )
                END

                IF (SELECT COUNT(*) FROM Animals) = 0
                BEGIN
                    INSERT INTO Animals (Nume, Specie, Rasa, Varsta, StatusAdoptie) VALUES
                    ('Rex', 'Câine', 'Labrador', 3, 'Disponibil'),
                    ('Miau', 'Pisică', 'Persan', 2, 'Disponibil'),
                    ('Zorro', 'Câine', 'German Shepherd', 5, 'Disponibil'),
                    ('Pui', 'Pasăre', 'Papagal', 1, 'Disponibil'),
                    ('Fluffy', 'Pisică', 'Maine Coon', 4, 'Disponibil'),
                    ('Max', 'Câine', 'Beagle', 6, 'Disponibil'),
                    ('Garfield', 'Pisică', 'Orange Tabby', 3, 'Disponibil'),
                    ('Birdie', 'Pasăre', 'Canary', 2, 'Disponibil')
                END

                IF (SELECT COUNT(*) FROM Adoptatori) = 0
                BEGIN
                    INSERT INTO Adoptatori (Nume, Prenume, Telefon, Email) VALUES
                    ('Popescu', 'Ion', '0721111111', 'ion.popescu@email.com'),
                    ('Ionescu', 'Maria', '0722222222', 'maria.ionescu@email.com'),
                    ('Vasilescu', 'Andrei', '0723333333', 'andrei.vasilescu@email.com'),
                    ('Georgescu', 'Elena', '0724444444', 'elena.georgescu@email.com'),
                    ('Mihai', 'Ovidiu', '0725555555', 'ovidiu.mihai@email.com'),
                    ('Dimitriu', 'Cristina', '0726666666', 'cristina.dimitriu@email.com'),
                    ('Moraru', 'Bogdan', '0727777777', 'bogdan.moraru@email.com'),
                    ('Sirbu', 'Ana', '0728888888', 'ana.sirbu@email.com')
                END

                IF (SELECT COUNT(*) FROM Adoptii) = 0
                BEGIN
                    INSERT INTO Adoptii (IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata) VALUES
                    (1, 1, '2024-01-15', 150.00),
                    (2, 2, '2024-02-20', 100.00),
                    (3, 3, '2024-03-10', 200.00),
                    (4, 4, '2024-04-05', 50.00),
                    (5, 5, '2024-05-12', 120.00),
                    (6, 6, '2024-06-18', 180.00),
                    (7, 7, '2024-07-22', 110.00),
                    (8, 8, '2024-08-30', 80.00)
                END
            ";
        }
    }
}
