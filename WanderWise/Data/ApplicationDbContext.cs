using Microsoft.EntityFrameworkCore;
using WanderWise.Models;

namespace WanderWise.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Place> Places { get; set; }
    }
}
