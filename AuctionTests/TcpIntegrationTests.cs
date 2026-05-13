using AuctionServer.Models;
using AuctionServer.Network;
using AuctionServer.Utils;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AuctionTests
{
    [TestFixture]
    public class TcpIntegrationTests
    {
        private TcpServerManager _server;
        private const int Port = 8889;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            AppDbContext.UseInMemory = true;
            // Đảm bảo DB trống cho integration tests
            using var db = new AppDbContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            _server = new TcpServerManager(Port);
            Task.Run(() => _server.StartAsync());
            Thread.Sleep(1000); // Đợi server khởi động
        }

        [Test]
        public async Task Test_TcpLogin_Communication()
        {
            using var client = new TcpClient("127.0.0.1", Port);
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            // Thêm user vào DB để test login
            using (var db = new AppDbContext())
            {
                db.Users.Add(new User { Username = "tcpuser", Password = "123", FullName = "TCP User" });
                db.SaveChanges();
            }

            await writer.WriteLineAsync($"{Protocol.LOGIN}{Protocol.SEPARATOR}tcpuser{Protocol.SEPARATOR}123");
            string response = await reader.ReadLineAsync();

            Assert.That(response, Is.Not.Null);
            Assert.That(response.StartsWith(Protocol.RES_LOGIN), Is.True);
            Assert.That(response.Contains("SUCCESS"), Is.True);
        }

        [Test]
        public async Task Test_TcpBroadcast_OnNewBid()
        {
            // Client 1: Join room
            using var client1 = new TcpClient("127.0.0.1", Port);
            var stream1 = client1.GetStream();
            var reader1 = new StreamReader(stream1);
            var writer1 = new StreamWriter(stream1) { AutoFlush = true };

            // Client 2: Join room and Bid
            using var client2 = new TcpClient("127.0.0.1", Port);
            var stream2 = client2.GetStream();
            var reader2 = new StreamReader(stream2);
            var writer2 = new StreamWriter(stream2) { AutoFlush = true };

            // Setup data: Room and Item
            int roomId, itemId;
            using (var db = new AppDbContext())
            {
                var seller = new User { Username = "seller_tcp", Password = "123", FullName = "Seller" };
                var bidder = new User { Username = "bidder_tcp", Password = "123", FullName = "Bidder" };
                db.Users.AddRange(seller, bidder);
                db.SaveChanges();

                var room = new Room { Name = "TCP Room", CreatorId = seller.Id, StartTime = DateTime.Now.AddMinutes(-1), Status = 1 };
                db.Rooms.Add(room);
                db.SaveChanges();
                roomId = room.Id;

                var item = new Item { RoomId = room.Id, SellerId = seller.Id, Name = "TCP Item", StartingPrice = 1000000, CurrentPrice = 1000000, Status = 1 };
                db.Items.Add(item);
                db.SaveChanges();
                itemId = item.Id;
            }

            // Login both
            await writer1.WriteLineAsync($"{Protocol.LOGIN}{Protocol.SEPARATOR}bidder_tcp{Protocol.SEPARATOR}123");
            await reader1.ReadLineAsync();
            await writer2.WriteLineAsync($"{Protocol.LOGIN}{Protocol.SEPARATOR}seller_tcp{Protocol.SEPARATOR}123");
            await reader2.ReadLineAsync();

            // Client 1 joins room
            await writer1.WriteLineAsync($"{Protocol.JOIN_ROOM}{Protocol.SEPARATOR}{roomId}");
            
            // Client 2 bids WITHOUT joining (to verify it works as long as logged in)
            // BUT wait, ClientHandler might need context. Let's make Client 2 join too.
            await writer2.WriteLineAsync($"{Protocol.JOIN_ROOM}{Protocol.SEPARATOR}{roomId}");
            
            // Wait for both to clear join messages
            Thread.Sleep(500);
            while(client1.Available > 0) await reader1.ReadLineAsync();
            while(client2.Available > 0) await reader2.ReadLineAsync();

            await writer1.WriteLineAsync($"{Protocol.BID}{Protocol.SEPARATOR}{itemId}{Protocol.SEPARATOR}1500000");

            // Client 1 should receive BRC_NEW_BID
            string broadcast = null;
            Console.WriteLine("--- Client 1 starting to read broadcasts ---");
            using var cts = new CancellationTokenSource(10000);
            try {
                for(int i=0; i<30; i++)
                {
                    var line = await reader1.ReadLineAsync(cts.Token);
                    Console.WriteLine($"[Client 1 RECV] {line}");
                    if (line != null && line.StartsWith(Protocol.BRC_NEW_BID))
                    {
                        broadcast = line;
                        break;
                    }
                }
            } catch (OperationCanceledException) {
                Console.WriteLine("Read timed out!");
            }

            Assert.That(broadcast, Is.Not.Null, "Client 1 should have received the bid broadcast");
            Assert.That(broadcast.Contains("1500000"), Is.True);
        }
    }
}
