using IletisimFormu.Models; 
using Microsoft.EntityFrameworkCore;

namespace IletisimFormu
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}