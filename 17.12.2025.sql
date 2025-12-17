CREATE DATABASE PizzaStoreDB;
GO

USE PizzaStoreDB;
GO

CREATE TABLE Menu (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    Price DECIMAL(5,2) NOT NULL,
    IngredientCount INT NOT NULL
);
GO
select * from Menu
