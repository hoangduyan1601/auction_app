using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AuctionServer.Models
{
    public static class DataStorage
    {
        // Trả về IQueryable để các query LINQ bên ngoài vẫn chạy được
        public static IQueryable<User> Users => new AppDbContext().Users;
        public static IQueryable<Room> Rooms => new AppDbContext().Rooms;
        public static IQueryable<Item> Items => new AppDbContext().Items;
        public static IQueryable<Bid> Bids => new AppDbContext().Bids;

        public static void AddUser(User user)
        {
            using var db = new AppDbContext();
            db.Users.Add(user);
            db.SaveChanges();
        }

        public static void AddRoom(Room room)
        {
            using var db = new AppDbContext();
            db.Rooms.Add(room);
            db.SaveChanges();
        }

        public static void AddItem(Item item)
        {
            using var db = new AppDbContext();
            db.Items.Add(item);
            db.SaveChanges();
        }

        public static void AddBid(Bid bid)
        {
            using var db = new AppDbContext();
            db.Bids.Add(bid);
            db.SaveChanges();
        }

        public static User GetUser(int id)
        {
            using var db = new AppDbContext();
            return db.Users.Find(id);
        }
        
        public static Room GetRoom(int id)
        {
            using var db = new AppDbContext();
            return db.Rooms
                .Include(r => r.Creator)
                .FirstOrDefault(r => r.Id == id);
        }

        public static Item GetItem(int id)
        {
            using var db = new AppDbContext();
            return db.Items
                .Include(i => i.Room)
                .Include(i => i.Seller)
                .Include(i => i.Winner)
                .FirstOrDefault(i => i.Id == id);
        }

        // Thêm phương thức để Update trạng thái (vì giờ dùng DB nên cần SaveChanges)
        public static void UpdateItem(Item item)
        {
            using var db = new AppDbContext();
            db.Items.Update(item);
            db.SaveChanges();
        }

        public static void UpdateRoom(Room room)
        {
            using var db = new AppDbContext();
            db.Rooms.Update(room);
            db.SaveChanges();
        }
    }
}
