using Image_Upload_taskk.Models;
using Microsoft.EntityFrameworkCore;

namespace Image_Upload_taskk.DAL.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Sliders>sliders { get; set; }
      
    }
}
