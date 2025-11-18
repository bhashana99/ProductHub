CREATE DATABASE ProductDB;
GO

USE ProductDB;

CREATE TABLE Products (
    Id INT IDENTITY PRIMARY KEY,
    Name VARCHAR(100),
    Price DECIMAL(10,2),
    Quantity INT
);