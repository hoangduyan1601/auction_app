using System;

namespace AuctionServer.Models
{
    public class Bid
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public virtual Item Item { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }

        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}