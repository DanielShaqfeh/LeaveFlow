using LeaveFlow.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // One DbSet per table. The property name matches the table name.
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // CreatedAt is filled in by the database (DEFAULT SYSDATETIME()),
        // so EF should not send a value for it on insert.
        modelBuilder.Entity<LeaveRequest>()
            .Property(r => r.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");
    }
}
