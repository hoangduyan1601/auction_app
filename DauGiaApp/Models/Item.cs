using System.Collections.Generic;

namespace AuctionServer.Models
{
    public class Item
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public virtual Room Room { get; set; }

        public int SellerId { get; set; }
        public virtual User Seller { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal StartingPrice { get; set; }
        public decimal? BuyNowPrice { get; set; }
        public decimal CurrentPrice { get; set; }

        public int? WinnerId { get; set; }
        public virtual User Winner { get; set; }

        public int Status { get; set; } // 0: Pending, 1: Active, 2: Sold, 3: Unsold
        public int QueueOrder { get; set; }

        public virtual ICollection<Bid> Bids { get; set; }
    }
}