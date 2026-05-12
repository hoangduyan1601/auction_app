using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionServer.Models
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        public int ItemId { get; set; }
        [ForeignKey("ItemId")] public virtual Item Item { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")] public virtual User User { get; set; }

        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}