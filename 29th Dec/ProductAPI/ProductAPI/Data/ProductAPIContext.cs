using Microsoft.EntityFrameworkCore;

namespace ProductAPI.Data
{
    public class ProductAPIContext(DbContextOptions<ProductAPIContext> options)
        : DbContext(options)
    {
        public DbSet<ProductAPI.Models.Product> Product { get; set; } = default!;
    }
}