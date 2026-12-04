IF DB_ID(N'CompanyDB') IS NULL
BEGIN
    CREATE DATABASE CompanyDB;
END
GO

USE CompanyDB;
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NOT NULL DROP TABLE dbo.Employees;
IF OBJECT_ID(N'dbo.Departments', N'U') IS NOT NULL DROP TABLE dbo.Departments;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Departments
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
    Name        NVARCHAR(100)     NOT NULL,
    Description NVARCHAR(500)     NULL
);
GO

CREATE TABLE dbo.Employees
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    Name         NVARCHAR(100)     NOT NULL,
    Email        NVARCHAR(150)     NOT NULL CONSTRAINT UQ_Employees_Email UNIQUE,
    Salary       DECIMAL(18, 2)    NOT NULL,
    DepartmentId INT               NOT NULL CONSTRAINT FK_Employees_Departments FOREIGN KEY REFERENCES dbo.Departments(Id)
);
GO

CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash NVARCHAR(255)     NOT NULL,
    Role         NVARCHAR(20)      NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
);
GO

-- Sample Departments
INSERT INTO dbo.Departments (Name, Description)
VALUES
    (N'Engineering', N'Software development and infrastructure'),
    (N'Human Resources', N'Recruitment, onboarding, and employee relations'),
    (N'Finance', N'Accounting, payroll, and budgeting');
GO

-- Sample Employees
INSERT INTO dbo.Employees (Name, Email, Salary, DepartmentId)
VALUES
    (N'Ahmed Hassan', N'ahmed.hassan@company.com', 18500.00, 1),
    (N'Sara Mohamed', N'sara.mohamed@company.com', 16000.00, 1),
    (N'Omar Ali', N'omar.ali@company.com', 12500.00, 2),
    (N'Nour Ibrahim', N'nour.ibrahim@company.com', 14000.00, 3);
GO

-- Sample Users (Passwords hashed with BCrypt: admin -> Admin@123, user -> User@123)
INSERT INTO dbo.Users (Username, PasswordHash, Role)
VALUES
    (N'admin', N'$2a$11$N9T8UC8R5ltQZWkhD0pdW.3d5Mv9F8P2ajdvP6Rg8QFM/aedeNE2y', N'Admin'),
    (N'user',  N'$2a$11$bsX6MJ.jwtmikF6NPdzjWOmiYFmVc5ttEssK/CTwvwU0UQHRFL2fy', N'User');
GO
