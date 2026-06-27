using ForasKhadra.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ForasKhadra.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Opportunity> Opportunities { get; set; }
    }
}