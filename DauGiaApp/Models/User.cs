using System;
using System.Collections.Generic;

namespace AuctionServer.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Room> CreatedRooms { get; set; }
        public virtual ICollection<Item> SellingItems { get; set; }
        public virtual ICollection<Item> WonItems { get; set; }
        public virtual ICollection<Bid> Bids { get; set; }
    }
}
