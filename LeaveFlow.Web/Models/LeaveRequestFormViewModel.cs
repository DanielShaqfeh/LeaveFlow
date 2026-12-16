using System.ComponentModel.DataAnnotations;

namespace LeaveFlow.Web.Models;

public class LeaveRequestFormViewModel
{
    [Required(ErrorMessage = "Please choose an employee")]
    [Display(Name = "Employee")]
    public int? EmployeeId { get; set; }

    [Required(ErrorMessage = "Please choose a leave type")]
    [Display(Name = "Leave type")]
    public int? LeaveTypeId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [Display(Name = "Start date")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    [Display(Name = "End date")]
    public DateOnly? EndDate { get; set; }
}
