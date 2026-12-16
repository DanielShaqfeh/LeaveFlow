namespace LeaveFlow.Web.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int LeaveBalance { get; set; } = 21;

    // Foreign key column + the related Department object
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    // One employee has many leave requests
    public List<LeaveRequest> LeaveRequests { get; set; } = new();
}
