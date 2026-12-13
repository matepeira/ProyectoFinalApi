using Microsoft.EntityFrameworkCore;
using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Restaurant> Restaurants { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<RestaurantVisit> RestaurantVisits { get; set; } = null!;
    }
}
