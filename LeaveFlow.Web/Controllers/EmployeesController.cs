using LeaveFlow.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Web.Controllers;

public class EmployeesController : Controller
{
    private readonly AppDbContext _db;

    // ASP.NET passes the AppDbContext in (dependency injection)
    public EmployeesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Employees
    public async Task<IActionResult> Index()
    {
        var employees = await _db.Employees
            .Include(e => e.Department)   // JOIN the Departments table
            .OrderBy(e => e.FullName)
            .ToListAsync();

        return View(employees);
    }
}
