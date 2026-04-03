using Microsoft.EntityFrameworkCore;
using WebApplication1ASP.NET.Models;

namespace WebApplication1ASP.NET.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
    }
}