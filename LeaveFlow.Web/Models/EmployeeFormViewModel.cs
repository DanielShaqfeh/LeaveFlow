using System.ComponentModel.DataAnnotations;

namespace LeaveFlow.Web.Models;

// The data the "Add employee" form collects.
// It is separate from the Employee entity so users can only set these fields.
public class EmployeeFormViewModel
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose a department")]
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }
}
