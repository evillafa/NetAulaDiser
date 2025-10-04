using Microsoft.EntityFrameworkCore;

namespace InvestigadoresAPI.Models
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Investigador> Investigadores { get; set; }

    }
}
