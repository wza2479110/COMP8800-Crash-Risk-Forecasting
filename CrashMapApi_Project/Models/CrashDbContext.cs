using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace CrashMapMvc.Models
{
    public class CrashDbContext : DbContext
    {
        public CrashDbContext(DbContextOptions<CrashDbContext> options) : base(options) { }

        public DbSet<Collision> Collisions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Collision>().HasKey(c => c.Id);
            modelBuilder.Entity<Collision>().Property(c => c.Geom).HasColumnType("geography");
        }
    }
}
