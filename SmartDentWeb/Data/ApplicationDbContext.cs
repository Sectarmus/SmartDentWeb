using Microsoft.EntityFrameworkCore;
using SmartDentWeb.Entity;

namespace SmartDentWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<XRayImage> XRayImages { get; set; }
    }
}