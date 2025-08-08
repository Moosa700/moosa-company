using Microsoft.EntityFrameworkCore;
using projectmusa.Models;

namespace projectmusa.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Reg> Register { get; set; }
    }
}
