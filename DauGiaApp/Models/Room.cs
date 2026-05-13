using System;
using System.Collections.Generic;

namespace AuctionServer.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CreatorId { get; set; }
        public virtual User Creator { get; set; }

        public DateTime StartTime { get; set; }
        public int Status { get; set; } // 0: Pending, 1: Active, 2: Closed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Item> Items { get; set; }
    }
}