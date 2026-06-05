-- SQL Server LocalDB initialization script for Animal Shelter (idempotent)
-- creates database, tables and seed data only if missing
IF DB_ID('AnimalShelterDB') IS NULL
BEGIN
	CREATE DATABASE AnimalShelterDB;
END

USE AnimalShelterDB;

IF OBJECT_ID('dbo.Animal') IS NULL
BEGIN
	CREATE TABLE Animal (
		IdAnimal INT IDENTITY(1,1) PRIMARY KEY,
		Nume NVARCHAR(100) NOT NULL,
		Specie NVARCHAR(50) NOT NULL,
		Rasa NVARCHAR(100) NULL,
		Varsta INT NULL,
		StatusAdoptie NVARCHAR(50) NOT NULL
	);
END

IF OBJECT_ID('dbo.Adoptator') IS NULL
BEGIN
	CREATE TABLE Adoptator (
		IdAdoptator INT IDENTITY(1,1) PRIMARY KEY,
		Nume NVARCHAR(100) NOT NULL,
		Prenume NVARCHAR(100) NOT NULL,
		Telefon NVARCHAR(20) NULL,
		Email NVARCHAR(200) NOT NULL
	);
	CREATE UNIQUE INDEX UX_Adoptator_Email ON Adoptator(Email);
END

IF OBJECT_ID('dbo.Adoptie') IS NULL
BEGIN
	CREATE TABLE Adoptie (
		IdAdoptie INT IDENTITY(1,1) PRIMARY KEY,
		IdAnimal INT NOT NULL,
		IdAdoptator INT NOT NULL,
		DataAdoptie DATETIME NOT NULL,
		TaxaAchitata DECIMAL(10,2) NOT NULL,
		CONSTRAINT FK_Adoptie_Animal FOREIGN KEY (IdAnimal) REFERENCES Animal(IdAnimal) ON DELETE CASCADE,
		CONSTRAINT FK_Adoptie_Adoptator FOREIGN KEY (IdAdoptator) REFERENCES Adoptator(IdAdoptator) ON DELETE CASCADE
	);
END

-- seed data only if tables empty
IF NOT EXISTS (SELECT 1 FROM Animal)
BEGIN
	INSERT INTO Animal (Nume, Specie, Rasa, Varsta, StatusAdoptie) VALUES
	('Max', 'Caine', 'Labrador', 3, 'Disponibil'),
	('Bella', 'Caine', 'Beagle', 2, 'Adoptat'),
	('Luna', 'Pisica', 'Siamese', 1, 'Disponibil'),
	('Milo', 'Caine', 'Metis', 4, 'Disponibil'),
	('Simba', 'Pisica', 'Persana', 5, 'Adoptat'),
	('Charlie', 'Caine', 'Bulldog', 6, 'Disponibil');
END

IF NOT EXISTS (SELECT 1 FROM Adoptator)
BEGIN
	INSERT INTO Adoptator (Nume, Prenume, Telefon, Email) VALUES
	('Ionescu', 'Andrei', '0712345678', 'andrei.ionescu@example.com'),
	('Popescu', 'Maria', '0723456789', 'maria.popescu@example.com'),
	('Vasilescu', 'Ion', '0734567890', 'ion.vasilescu@example.com'),
	('Georgescu', 'Ana', '0745678901', 'ana.georgescu@example.com'),
	('Stan', 'Mihai', '0756789012', 'mihai.stan@example.com'),
	('Dumitru', 'Elena', '0767890123', 'elena.dumitru@example.com');
END

IF NOT EXISTS (SELECT 1 FROM Adoptie)
BEGIN
	INSERT INTO Adoptie (IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata) VALUES
	(2, 1, DATEADD(day,-30,GETDATE()), 100.00),
	(5, 2, DATEADD(day,-10,GETDATE()), 120.00),
	(1, 3, DATEADD(day,-5,GETDATE()), 80.00),
	(3, 4, DATEADD(day,-3,GETDATE()), 50.00),
	(4, 5, DATEADD(day,-2,GETDATE()), 60.00),
	(6, 6, DATEADD(day,-1,GETDATE()), 90.00),
	(1, 2, DATEADD(day,-1,GETDATE()), 80.00),
	(4, 1, GETDATE(), 60.00);
END
