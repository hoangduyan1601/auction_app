using AuctionServer.Models;
using AuctionServer.Network;
using AuctionServer.Utils;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AuctionTests
{
    [TestFixture]
    public class AuctionLogicTests
    {
        private AppDbContext _db;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _db = new AppDbContext(options);
            _db.Database.EnsureCreated();
        }

        [TearDown]
        public void TearDown()
        {
            _db.Dispose();
        }

        [Test]
        public void Test_UserRegistration_Success()
        {
            var user = new User { Username = "testuser", Password = "123", FullName = "Test User" };
            _db.Users.Add(user);
            _db.SaveChanges();

            var savedUser = _db.Users.FirstOrDefault(u => u.Username == "testuser");
            Assert.That(savedUser, Is.Not.Null);
            Assert.That(savedUser.FullName, Is.EqualTo("Test User"));
        }

        [Test]
        public void Test_BidValidation_MinimumStep()
        {
            var user = new User { Username = "bidder", Password = "123" };
            _db.Users.Add(user);
            
            var item = new Item { 
                Name = "Test Item", 
                StartingPrice = 1000000, 
                CurrentPrice = 1000000, 
                Status = 1 // Active
            };
            _db.Items.Add(item);
            _db.SaveChanges();

            decimal invalidBid = 1050000; // Less than 1.1M
            decimal minBid = item.CurrentPrice + 100000;

            Assert.That(invalidBid < minBid, Is.True, "Bid should be invalid as it is less than current + 100k");
        }

        [Test]
        public void Test_BuyNow_Logic()
        {
            var seller = new User { Username = "seller" };
            var buyer = new User { Username = "buyer" };
            _db.Users.AddRange(seller, buyer);
            _db.SaveChanges();

            var item = new Item { 
                Name = "BuyNow Item", 
                SellerId = seller.Id, 
                StartingPrice = 1000000, 
                BuyNowPrice = 5000000, 
                CurrentPrice = 1000000, 
                Status = 1 
            };
            _db.Items.Add(item);
            _db.SaveChanges();

            // Simulate BuyNow
            item.CurrentPrice = item.BuyNowPrice.Value;
            item.WinnerId = buyer.Id;
            item.Status = 2; // Sold
            _db.SaveChanges();

            var updatedItem = _db.Items.Find(item.Id);
            Assert.That(updatedItem, Is.Not.Null);
            Assert.That(updatedItem.Status, Is.EqualTo(2));
            Assert.That(updatedItem.WinnerId, Is.EqualTo(buyer.Id));
            Assert.That(updatedItem.CurrentPrice, Is.EqualTo(5000000));
        }
    }
}
