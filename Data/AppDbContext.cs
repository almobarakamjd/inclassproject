using AspProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace AspProject.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<AspProject.Models.Category> Categories {get; set;}
        public DbSet<employee> Employees { get; set; }

    }
}