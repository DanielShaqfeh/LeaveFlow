-- 004_create_indexes.sql
-- Indexes for columns the app will filter and join on often.

USE LeaveFlowDb;
GO

-- "Show all requests for one employee"
CREATE INDEX IX_LeaveRequests_EmployeeId
    ON LeaveRequests (EmployeeId);
GO

-- "Show all pending requests" (manager screen)
CREATE INDEX IX_LeaveRequests_Status
    ON LeaveRequests (Status);
GO

-- "Show all employees in a department"
CREATE INDEX IX_Employees_DepartmentId
    ON Employees (DepartmentId);
GO
