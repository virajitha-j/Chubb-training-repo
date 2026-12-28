using ApiDemo.Models;
using Microsoft.EntityFrameworkCore;

public class ApiDemoContext(DbContextOptions<ApiDemoContext> options) : DbContext(options)
{
    public DbSet<ApiDemo.Models.Student> Student { get; set; } = default!;
    public DbSet<Employee> Employee { get; set; }
}
