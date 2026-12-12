CREATE DATABASE RentACarDB;
GO

USE RentACarDB;
GO

CREATE TABLE Cars (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LicensePlate NVARCHAR(20) NOT NULL UNIQUE,
    BrandModel NVARCHAR(100) NOT NULL,
    DailyPrice DECIMAL(10,2) NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    DriverLicense NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Rentals (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    CarId INT NOT NULL,
    Days INT NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    RentDate DATETIME NOT NULL DEFAULT GETDATE(),
    IsReturned BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Rentals_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_Rentals_Cars FOREIGN KEY (CarId) REFERENCES Cars(Id)
);
GO

INSERT INTO Cars (LicensePlate, BrandModel, DailyPrice, IsAvailable)
VALUES 
    ('10-AA-001', 'Toyota Camry', 60.00, 1),
    ('99-BB-202', 'Hyundai Tucson', 75.00, 1),
    ('77-CC-303', 'Kia Sportage', 70.00, 1),
    ('10-DD-404', 'Mercedes E-Class', 120.00, 1);
GO

INSERT INTO Customers (FullName, Phone, DriverLicense)
VALUES
    ('Əli Məmmədov', '+994501234567', 'AZ123456'),
    ('Nigar Həsənova', '+994559876543', 'AZ654321');
GO
