-- 001_create_schema.sql
-- Creates the LeaveFlow database, tables, and sample data.

IF DB_ID(N'LeaveFlowDb') IS NULL
    CREATE DATABASE LeaveFlowDb;
GO

USE LeaveFlowDb;
GO

CREATE TABLE Departments (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Employees (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(150) NOT NULL,
    Email        NVARCHAR(150) NOT NULL UNIQUE,
    DepartmentId INT NOT NULL,
    LeaveBalance INT NOT NULL DEFAULT 21,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);
GO

CREATE TABLE LeaveTypes (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE LeaveRequests (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId  INT NOT NULL,
    LeaveTypeId INT NOT NULL,
    StartDate   DATE NOT NULL,
    EndDate     DATE NOT NULL,
    Status      NVARCHAR(20) NOT NULL DEFAULT N'Pending',
    CreatedAt   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_LeaveRequests_Employees  FOREIGN KEY (EmployeeId)  REFERENCES Employees(Id),
    CONSTRAINT FK_LeaveRequests_LeaveTypes FOREIGN KEY (LeaveTypeId) REFERENCES LeaveTypes(Id),
    CONSTRAINT CK_LeaveRequests_Dates  CHECK (EndDate >= StartDate),
    CONSTRAINT CK_LeaveRequests_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected'))
);
GO

-- Sample data
INSERT INTO Departments (Name) VALUES (N'Engineering'), (N'HR'), (N'Finance');

INSERT INTO Employees (FullName, Email, DepartmentId)
VALUES (N'Sara Ahmad', N'sara@leaveflow.test', 1),
       (N'Omar Khalil', N'omar@leaveflow.test', 2),
       (N'Lina Haddad', N'lina@leaveflow.test', 3);

INSERT INTO LeaveTypes (Name) VALUES (N'Annual'), (N'Sick'), (N'Unpaid');

INSERT INTO LeaveRequests (EmployeeId, LeaveTypeId, StartDate, EndDate)
VALUES (1, 1, '2026-12-20', '2026-12-24'),
       (2, 2, '2026-12-18', '2026-12-18'),
       (3, 1, '2027-01-05', '2027-01-09');
GO
