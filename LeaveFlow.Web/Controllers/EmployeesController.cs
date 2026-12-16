using LeaveFlow.Web.Data;
using LeaveFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

    // GET /Employees/Create  -> show the empty form
    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View(new EmployeeFormViewModel());
    }

    // POST /Employees/Create  -> the form was submitted
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeFormViewModel model)
    {
        // Business rule: emails must be unique
        if (await _db.Employees.AnyAsync(e => e.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "An employee with this email already exists");
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return View(model);   // show the form again with error messages
        }

        var employee = new Employee
        {
            FullName = model.FullName,
            Email = model.Email,
            DepartmentId = model.DepartmentId!.Value
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();   // runs the INSERT

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        bool hasRequests = await _db.LeaveRequests.AnyAsync(r => r.EmployeeId == id);
        if(hasRequests)
        {
            TempData["ErrorMessage"] = "Cannot delete employee with existing leave requests.";
            return RedirectToAction(nameof(Index));
        }

        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartmentsAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        ViewBag.Departments = new SelectList(departments, "Id", "Name");
    }
}
