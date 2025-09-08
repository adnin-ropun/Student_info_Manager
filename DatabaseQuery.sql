
CREATE DATABASE StudentDB;

USE StudentDB;

CREATE TABLE Students (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100),
    Dept NVARCHAR(50),
    Sex NVARCHAR(10),
    Country NVARCHAR(50)
);
