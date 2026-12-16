-- 002_create_view.sql
-- A view that joins leave requests with employee, department and leave type.

USE LeaveFlowDb;
GO

CREATE VIEW vw_LeaveRequestDetails AS
SELECT
    r.Id AS RequestId,
    e.Id AS EmployeeId,
    e.FullName,
    d.Name  AS Department,
    lt.Name AS LeaveType,
    r.StartDate,
    r.EndDate,
    DATEDIFF(DAY, r.StartDate, r.EndDate) + 1 AS Days,
    r.Status
FROM LeaveRequests r
INNER JOIN Employees   e  ON e.Id  = r.EmployeeId
INNER JOIN Departments d  ON d.Id  = e.DepartmentId
INNER JOIN LeaveTypes  lt ON lt.Id = r.LeaveTypeId;
GO

-- Test it:
SELECT * FROM vw_LeaveRequestDetails ORDER BY StartDate;
GO
