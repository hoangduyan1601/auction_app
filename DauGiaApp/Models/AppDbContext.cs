using Microsoft.EntityFrameworkCore;

namespace AuctionServer.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Bid> Bids { get; set; }

        public static string ConnectionString { get; set; } = "Host=127.0.0.1;Database=auction_db;Username=postgres;Password=root";
        public static bool UseInMemory { get; set; } = true;

        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (UseInMemory)
                {
                    optionsBuilder.UseInMemoryDatabase("AuctionDb");
                }
                else
                {
                    optionsBuilder.UseNpgsql(ConnectionString);
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình quan hệ giữa User và Item (Seller)
            modelBuilder.Entity<Item>()
                .HasOne(i => i.Seller)
                .WithMany(u => u.SellingItems)
                .HasForeignKey(i => i.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ giữa User và Item (Winner)
            modelBuilder.Entity<Item>()
                .HasOne(i => i.Winner)
                .WithMany(u => u.WonItems)
                .HasForeignKey(i => i.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ giữa User và Bid
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bids)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Đảm bảo Username là duy nhất
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}
