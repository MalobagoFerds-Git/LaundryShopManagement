-- LaundryShopDB: run this whole script in SSMS (safe to re-run)
IF DB_ID('LaundryShopDB') IS NULL CREATE DATABASE LaundryShopDB;
GO
USE LaundryShopDB;
GO

IF OBJECT_ID('dbo.Admins') IS NULL
CREATE TABLE dbo.Admins (
    AdminId      INT IDENTITY PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL
);

IF OBJECT_ID('dbo.Customers') IS NULL
CREATE TABLE dbo.Customers (
    CustomerId    INT IDENTITY PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    ContactNumber NVARCHAR(20)  NOT NULL UNIQUE
);

IF OBJECT_ID('dbo.Services') IS NULL
CREATE TABLE dbo.Services (
    ServiceId    INT IDENTITY PRIMARY KEY,
    ServiceName  NVARCHAR(50)  NOT NULL UNIQUE,
    PricePerKilo DECIMAL(10,2) NOT NULL CHECK (PricePerKilo >= 0)
);

IF OBJECT_ID('dbo.Orders') IS NULL
CREATE TABLE dbo.Orders (
    OrderId     INT IDENTITY PRIMARY KEY,
    CustomerId  INT NOT NULL REFERENCES dbo.Customers(CustomerId),
    ServiceId   INT NOT NULL REFERENCES dbo.Services(ServiceId),
    Kilos       DECIMAL(10,2) NOT NULL CHECK (Kilos > 0),
    TotalBill   DECIMAL(10,2) NOT NULL CHECK (TotalBill >= 0),
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                CHECK (Status IN ('Pending','Accepted','Declined','Ready','Claimed')),
    DateCreated DATETIME      NOT NULL DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.Payments') IS NULL
CREATE TABLE dbo.Payments (
    PaymentId   INT IDENTITY PRIMARY KEY,
    OrderId     INT NOT NULL REFERENCES dbo.Orders(OrderId),
    AmountPaid  DECIMAL(10,2) NOT NULL CHECK (AmountPaid > 0),
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Seed data (only if empty)
IF NOT EXISTS (SELECT 1 FROM dbo.Admins)
    INSERT INTO dbo.Admins (Username, PasswordHash)
    VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9'); -- admin123

IF NOT EXISTS (SELECT 1 FROM dbo.Services)
    INSERT INTO dbo.Services (ServiceName, PricePerKilo)
    VALUES ('Wash & Fold', 30), ('Wash, Dry & Fold', 40), ('Bedsheet / Comforter', 60);

-- Sample demo data (only if no orders yet)
IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    INSERT INTO dbo.Customers (FullName, ContactNumber) VALUES
        ('Juan Dela Cruz','09171234567'), ('Maria Santos','09181234567'),
        ('Pedro Reyes','09191234567'),    ('Ana Lopez','09201234567');

    INSERT INTO dbo.Orders (CustomerId, ServiceId, Kilos, TotalBill, Status, DateCreated) VALUES
        (1, 1, 5,   150, 'Claimed',  DATEADD(DAY,-3,GETDATE())),
        (2, 2, 4,   160, 'Ready',    DATEADD(DAY,-2,GETDATE())),
        (3, 3, 2,   120, 'Accepted', DATEADD(DAY,-1,GETDATE())),
        (4, 1, 3.5, 105, 'Pending',  GETDATE()),
        (1, 2, 6,   240, 'Declined', DATEADD(DAY,-1,GETDATE()));

    INSERT INTO dbo.Payments (OrderId, AmountPaid, PaymentDate) VALUES
        (1, 150, DATEADD(DAY,-3,GETDATE())),
        (2, 100, DATEADD(DAY,-1,GETDATE()));
END
GO
