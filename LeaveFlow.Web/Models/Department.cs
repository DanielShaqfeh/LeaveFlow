namespace LeaveFlow.Web.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // One department has many employees
    public List<Employee> Employees { get; set; } = new();
}
