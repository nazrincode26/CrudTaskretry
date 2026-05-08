using CrudTaskretry.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudTaskretry.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Slider> Sliders { get; set; }

        public DbSet<Review> Reviews { get; set; }
    }
}
