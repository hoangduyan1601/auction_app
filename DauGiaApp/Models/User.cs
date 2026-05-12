using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace AuctionServer.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
        [Required] public string FullName { get; set; }
        [Required] public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Room> CreatedRooms { get; set; }
        public virtual ICollection<Item> SellingItems { get; set; }
        public virtual ICollection<Item> WonItems { get; set; }
        public virtual ICollection<Bid> Bids { get; set; }
    }
}
