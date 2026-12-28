using Microsoft.EntityFrameworkCore;

public class MvcProjectContext(DbContextOptions<MvcProjectContext> options) : DbContext(options)
{
    public DbSet<MvcProject.Models.Student> Student { get; set; } = default!;
}
