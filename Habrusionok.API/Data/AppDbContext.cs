using Microsoft.EntityFrameworkCore;
using Habrusionok.Domain.Entities;

namespace Habrusionok.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Category> Categories { get; set; }
}
