using Microsoft.EntityFrameworkCore;
using EfCategoriesAnalyticsApp.Models;

namespace EfCategoriesAnalyticsApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EfCategoriesAnalyticsDb;Trusted_Connection=True;");
        }
    }
}