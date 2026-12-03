using Blue.Hammerhead.Domain.Catalog;
using Blue.Hammerhead.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Blue.Hammerhead.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; }

        public DbSet<Rating> Ratings { get; set; }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            DbInitializer.Initialize(builder);

            builder.Entity<Rating>()
                .ToTable("Ratings");

            builder.Entity<Item>()
                .Property(item => item.Price)
                .HasColumnType("money");
        }
    }
}