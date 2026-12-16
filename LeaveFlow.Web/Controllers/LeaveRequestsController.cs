using LeaveFlow.Web.Data;
using LeaveFlow.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace LeaveFlow.Web.Controllers;

public class LeaveRequestsController : Controller
{
    private readonly AppDbContext _db;

    public LeaveRequestsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /LeaveRequests
    public async Task<IActionResult> Index()
    {
        var requests = await _db.LeaveRequests
            .Include(r => r.Employee)
                .ThenInclude(e => e.Department)
            .Include(r => r.LeaveType)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }
    
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View(new LeaveRequestFormViewModel());
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LeaveRequestFormViewModel model)
    {
        if(model.EndDate < model.StartDate)
        {
            ModelState.AddModelError(nameof(model.EndDate), "End date cannot be before start date");
        }

        if(!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(model);
        }

        var request = new LeaveRequest
        {
            EmployeeId = model.EmployeeId!.Value,
            LeaveTypeId = model.LeaveTypeId!.Value,
            StartDate = model.StartDate!.Value,
            EndDate = model.EndDate!.Value
        };

        _db.LeaveRequests.Add(request);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    private async Task LoadDropdownsAsync()
    {
        var employees = await _db.Employees.OrderBy(e => e.FullName).ToListAsync();
        ViewBag.Employees = new SelectList(employees, "Id", "FullName");

        var types = await _db.LeaveTypes.OrderBy(t => t.Name).ToListAsync();
        ViewBag.LeaveTypes = new SelectList(types, "Id", "Name");
    }
    
}
