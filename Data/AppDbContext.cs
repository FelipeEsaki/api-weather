using Microsoft.EntityFrameworkCore;
using Weather.Api.Data.Entities;

namespace Weather.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<FavoriteCity> FavoriteCities => Set<FavoriteCity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<FavoriteCity>()
                .HasIndex(x => new { x.UserId, x.NormalizedName })
                .IsUnique();

            modelBuilder.Entity<FavoriteCity>()
                .Property(x => x.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<FavoriteCity>()
                .Property(x => x.NormalizedName)
                .HasMaxLength(120);
        }
    }
}
