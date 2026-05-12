using Microsoft.EntityFrameworkCore;

namespace AuctionServer.Models
{
    public class AuctionDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Bid> Bids { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // PostgreSQL 16 thường dùng cổng 5432. 
            // Bật Switch để tương thích với cách xử lý Timestamp của Npgsql mới.
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            optionsBuilder.UseNpgsql("Host=127.0.0.1;Port=5433;Database=LiveAuctionDB;Username=postgres;Password=root");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>()
                .HasOne(i => i.Seller)
                .WithMany(u => u.SellingItems)
                .HasForeignKey(i => i.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Winner)
                .WithMany(u => u.WonItems)
                .HasForeignKey(i => i.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}