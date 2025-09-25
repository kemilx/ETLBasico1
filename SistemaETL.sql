CREATE DATABASE etl_ventas;
GO
USE etl_ventas;
GO

CREATE TABLE Clientes (
    CustomerID INT PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    City NVARCHAR(50),
    Country NVARCHAR(50)
);

CREATE TABLE Productos (
    ProductID INT PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50),
    Price DECIMAL(10,2) NOT NULL,
    Stock INT
);

CREATE TABLE Ordenes (
    OrderID INT PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATE NOT NULL,
    Status NVARCHAR(20),
    FOREIGN KEY (CustomerID) REFERENCES Clientes(CustomerID)
);

CREATE TABLE DetalleOrden (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Ordenes(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Productos(ProductID)
);

DELETE FROM Clientes;

DELETE FROM Custome;


ALTER TABLE Clientes
ALTER COLUMN Phone NVARCHAR(50);

ALTER TABLE Clientes
ALTER COLUMN Country NVARCHAR(100);
ALTER TABLE Clientes
ALTER COLUMN City NVARCHAR(100);
ALTER TABLE Clientes
ALTER COLUMN Phone NVARCHAR(50);