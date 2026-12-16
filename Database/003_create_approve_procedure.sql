-- 003_create_approve_procedure.sql
-- Approves a pending leave request and deducts days from the employee's
-- balance (Annual leave only), all inside one transaction.

USE LeaveFlowDb;
GO

CREATE PROCEDURE usp_ApproveLeaveRequest
    @RequestId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;   -- any error rolls the whole transaction back

    DECLARE @EmployeeId INT,
            @Days       INT,
            @Status     NVARCHAR(20),
            @IsAnnual   BIT;

    SELECT @EmployeeId = r.EmployeeId,
           @Days       = DATEDIFF(DAY, r.StartDate, r.EndDate) + 1,
           @Status     = r.Status,
           @IsAnnual   = CASE WHEN lt.Name = N'Annual' THEN 1 ELSE 0 END
    FROM LeaveRequests r
    INNER JOIN LeaveTypes lt ON lt.Id = r.LeaveTypeId
    WHERE r.Id = @RequestId;

    IF @EmployeeId IS NULL
        THROW 50001, N'Leave request not found.', 1;

    IF @Status <> N'Pending'
        THROW 50002, N'Only pending requests can be approved.', 1;

    BEGIN TRANSACTION;

        IF @IsAnnual = 1
        BEGIN
            UPDATE Employees
            SET LeaveBalance = LeaveBalance - @Days
            WHERE Id = @EmployeeId
              AND LeaveBalance >= @Days;

            IF @@ROWCOUNT = 0
                THROW 50003, N'Insufficient leave balance.', 1;
        END

        UPDATE LeaveRequests
        SET Status = N'Approved'
        WHERE Id = @RequestId;

    COMMIT TRANSACTION;
END
GO
