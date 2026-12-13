using Microsoft.EntityFrameworkCore;
using Rectangles.Models;

namespace Rectangles
{
    public class RectanglesDbContext : DbContext
    {
        public RectanglesDbContext(DbContextOptions<RectanglesDbContext> options) : base(options)
        {
        }

        public DbSet<Rectangle> Rectangles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Supports the bounding-box pre-filter in IntersectionService.
            modelBuilder.Entity<Rectangle>()
                .HasIndex(r => new { r.X, r.Y });
        }
    }
}
