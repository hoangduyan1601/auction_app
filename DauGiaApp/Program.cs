using System;
using System.Linq;
using System.Threading.Tasks;
using AuctionServer.Network;
using AuctionServer.Models;
using System.Globalization;
using System.Collections.Generic;

namespace AuctionServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== LIVE AUCTION SERVER ===");

            bool initialized = false;

            // Bước 1: Thử chạy với PostgreSQL nếu UseInMemory = false
            if (!AppDbContext.UseInMemory)
            {
                try
                {
                    using (var db = new AppDbContext())
                    {
                        Console.WriteLine("Đang kết nối PostgreSQL...");
                        db.Database.EnsureCreated();
                        if (!db.Users.Any()) SeedData();
                        initialized = true;
                        Console.WriteLine("[OK] Đã kết nối PostgreSQL thành công.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CẢNH BÁO] Lỗi kết nối PostgreSQL: {ex.Message}");
                    Console.WriteLine("Tự động chuyển sang chế độ In-Memory để đảm bảo hệ thống hoạt động...");
                    AppDbContext.UseInMemory = true;
                }
            }

            // Bước 2: Chạy In-Memory nếu UseInMemory = true (hoặc do fallback từ bước 1)
            if (AppDbContext.UseInMemory && !initialized)
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();
                    SeedData();
                    Console.WriteLine("[OK] Đã khởi tạo chế độ In-Memory (Dữ liệu tạm thời).");
                }
            }

            var server = new TcpServerManager(8888);
            await server.StartAsync();
        }

        static void SeedData()
        {
            Console.WriteLine("--- ĐANG KHỞI TẠO HỆ THỐNG DỮ LIỆU MẪU (IN-MEMORY) ---");
            try {
                // 1. NGƯỜI DÙNG
                var admin = new User { Username = "admin", Password = "123", FullName = "Quản trị viên Hệ thống", PhoneNumber = "0123456789", CreatedAt = DateTime.Now.AddYears(-1) };
                var u1 = new User { Username = "khach1", Password = "123", FullName = "Nguyễn Hoàng Nam", PhoneNumber = "0901112223", CreatedAt = DateTime.Now.AddMonths(-10) };
                var u2 = new User { Username = "khach2", Password = "123", FullName = "Trần Thị Lan", PhoneNumber = "0904445556", CreatedAt = DateTime.Now.AddMonths(-8) };
                var u3 = new User { Username = "khach3", Password = "123", FullName = "Lê Văn Cường", PhoneNumber = "0907778889", CreatedAt = DateTime.Now.AddMonths(-6) };
                var u4 = new User { Username = "user1", Password = "123", FullName = "Phạm Minh Tuấn", PhoneNumber = "0912333444", CreatedAt = DateTime.Now.AddMonths(-5) };
                var u5 = new User { Username = "user2", Password = "123", FullName = "Hoàng Mỹ Linh", PhoneNumber = "0915556667", CreatedAt = DateTime.Now.AddMonths(-4) };
                var u6 = new User { Username = "customer", Password = "123", FullName = "Khách Hàng VIP", PhoneNumber = "0988888999", CreatedAt = DateTime.Now.AddMonths(-2) };
                
                DataStorage.AddUser(admin);
                DataStorage.AddUser(u1);
                DataStorage.AddUser(u2);
                DataStorage.AddUser(u3);
                DataStorage.AddUser(u4);
                DataStorage.AddUser(u5);
                DataStorage.AddUser(u6);

                // 2. PHÒNG ĐÃ KẾT THÚC (Lịch sử)
                var oldRoom = new Room { Name = "Đấu giá Đồ gia dụng Tháng 1", CreatorId = admin.Id, StartTime = DateTime.Now.AddMonths(-2), Status = 2, CreatedAt = DateTime.Now.AddMonths(-2) };
                DataStorage.AddRoom(oldRoom);

                var oldItem1 = new Item { RoomId = oldRoom.Id, SellerId = u1.Id, Name = "Tivi Sony 4K 65 inch", Description = "Hàng trưng bày, còn mới 95%.", StartingPrice = 5000000, CurrentPrice = 8500000, Status = 2, WinnerId = u2.Id, QueueOrder = 1 };
                DataStorage.AddItem(oldItem1);

                // Thêm lịch sử đặt giá cho vật phẩm cũ
                DataStorage.AddBid(new Bid { ItemId = oldItem1.Id, UserId = u3.Id, Amount = 6000000, Timestamp = oldRoom.StartTime.AddMinutes(5) });
                DataStorage.AddBid(new Bid { ItemId = oldItem1.Id, UserId = u2.Id, Amount = 8500000, Timestamp = oldRoom.StartTime.AddMinutes(10) });

                // 3. PHÒNG HIỆN TẠI (Đang LIVE)
                var liveRoom = new Room { 
                    Name = "SÀN ĐẤU GIÁ VIP: SIÊU XE & TRANG SỨC", 
                    CreatorId = admin.Id, 
                    StartTime = DateTime.Now.AddSeconds(10), 
                    Status = 0, 
                    CreatedAt = DateTime.Now 
                };
                DataStorage.AddRoom(liveRoom);

                var items = new List<Item> {
                    new Item {
                        RoomId = liveRoom.Id, SellerId = admin.Id, Name = "Siêu xe Ferrari LaFerrari",
                        Description = "Động cơ V12 Hybrid, limited 499 chiếc.", StartingPrice = 10000000,
                        CurrentPrice = 10500000, BuyNowPrice = 50000000, Status = 0, QueueOrder = 1
                    },
                    new Item {
                        RoomId = liveRoom.Id, SellerId = admin.Id, Name = "Đồng hồ Patek Philippe Sky Moon",
                        Description = "Tuyệt tác cơ khí, vàng khối 18k.", StartingPrice = 2000000,
                        CurrentPrice = 2000000, BuyNowPrice = 10000000, Status = 0, QueueOrder = 2
                    }
                };
                foreach (var item in items) DataStorage.AddItem(item);

                // Giả lập khach1 đã đặt 1 giá cho Ferrari
                DataStorage.AddBid(new Bid { ItemId = items[0].Id, UserId = u1.Id, Amount = 10500000, Timestamp = DateTime.Now.AddSeconds(-2) });

                // 4. PHÒNG TRONG TƯƠNG LAI (Pending)
                var futureRoom = new Room { Name = "Sự kiện Đồ Gỗ Mỹ Nghệ", CreatorId = admin.Id, StartTime = DateTime.Now.AddDays(2), Status = 0, CreatedAt = DateTime.Now };
                DataStorage.AddRoom(futureRoom);

                DataStorage.AddItem(new Item { RoomId = futureRoom.Id, SellerId = u2.Id, Name = "Bộ bàn ghế Gỗ Trắc", Description = "Chạm khắc rồng phượng tinh xảo.", StartingPrice = 30000000, CurrentPrice = 30000000, Status = 0, QueueOrder = 1 });

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("MÔ PHỎNG DỮ LIỆU THÀNH CÔNG (IN-MEMORY):");
                Console.WriteLine("- 4 Người dùng với đầy đủ lịch sử.");
                Console.WriteLine("- 1 Phòng đã đóng.");
                Console.WriteLine("- 1 Phòng đang mở.");
                Console.WriteLine("- 1 Phòng sắp diễn ra.");
                Console.WriteLine("--------------------------------------------------");
            } catch(Exception ex) {
                Console.WriteLine("[ERROR] Lỗi nạp dữ liệu: " + ex.Message);
            }
        }
    }
}