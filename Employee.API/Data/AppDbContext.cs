using Student.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Student.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }   
        public DbSet<Students> Employees { get; set; }
    }
}
