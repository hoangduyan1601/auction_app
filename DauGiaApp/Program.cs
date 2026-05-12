using System;
using System.Linq;
using System.Threading.Tasks;
using AuctionServer.Network;
using AuctionServer.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Collections.Generic;

namespace AuctionServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== LIVE AUCTION SERVER ===");
            SeedData();
            var server = new TcpServerManager(8888);
            await server.StartAsync();
        }

        static void SeedData()
        {
            using (var db = new AuctionDbContext())
            {
                Console.WriteLine("[DB] Đang kiểm tra kết nối tới PostgreSQL...");
                try {
                    db.Database.CanConnect();
                    db.Database.Migrate();
                } catch(Exception ex) {
                    Console.WriteLine("LỖI KẾT NỐI DATABASE: " + ex.Message);
                    return;
                }

                if (!db.Users.Any())
                {
                    Console.WriteLine("--- ĐANG KHỞI TẠO HỆ THỐNG DỮ LIỆU MẪU (MÔ PHỎNG 1 NĂM HOẠT ĐỘNG) ---");
                    try {
                        // 1. NGƯỜI DÙNG
                        var admin = new User { Username = "admin", Password = "123", FullName = "Quản trị viên Hệ thống", PhoneNumber = "0123456789", CreatedAt = DateTime.Now.AddYears(-1) };
                        var u1 = new User { Username = "khach1", Password = "123", FullName = "Nguyễn Hoàng Nam", PhoneNumber = "0901112223", CreatedAt = DateTime.Now.AddMonths(-10) };
                        var u2 = new User { Username = "khach2", Password = "123", FullName = "Trần Thị Lan", PhoneNumber = "0904445556", CreatedAt = DateTime.Now.AddMonths(-8) };
                        var u3 = new User { Username = "khach3", Password = "123", FullName = "Lê Văn Cường", PhoneNumber = "0907778889", CreatedAt = DateTime.Now.AddMonths(-6) };
                        db.Users.AddRange(admin, u1, u2, u3);
                        db.SaveChanges();

                        // 2. PHÒNG ĐÃ KẾT THÚC (Lịch sử)
                        var oldRoom = new Room { Name = "Đấu giá Đồ gia dụng Tháng 1", CreatorId = admin.Id, StartTime = DateTime.Now.AddMonths(-2), Status = 2, CreatedAt = DateTime.Now.AddMonths(-2) };
                        db.Rooms.Add(oldRoom);
                        db.SaveChanges();

                        var oldItem1 = new Item { RoomId = oldRoom.Id, SellerId = u1.Id, Name = "Tivi Sony 4K 65 inch", Description = "Hàng trưng bày, còn mới 95%.", StartingPrice = 5000000, CurrentPrice = 8500000, Status = 2, WinnerId = u2.Id, QueueOrder = 1 };
                        db.Items.Add(oldItem1);
                        db.SaveChanges();

                        // Thêm lịch sử đặt giá cho vật phẩm cũ
                        db.Bids.AddRange(
                            new Bid { ItemId = oldItem1.Id, UserId = u3.Id, Amount = 6000000, Timestamp = oldRoom.StartTime.AddMinutes(5) },
                            new Bid { ItemId = oldItem1.Id, UserId = u2.Id, Amount = 8500000, Timestamp = oldRoom.StartTime.AddMinutes(10) }
                        );

                        // 3. PHÒNG HIỆN TẠI (Đang LIVE)
                        var liveRoom = new Room { 
                            Name = "SÀN ĐẤU GIÁ VIP: SIÊU XE & TRANG SỨC", 
                            CreatorId = admin.Id, 
                            StartTime = DateTime.Now.AddSeconds(10), 
                            Status = 0, 
                            CreatedAt = DateTime.Now 
                        };
                        db.Rooms.Add(liveRoom);
                        db.SaveChanges();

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
                        db.Items.AddRange(items);
                        db.SaveChanges();

                        // Giả lập khach1 đã đặt 1 giá cho Ferrari
                        db.Bids.Add(new Bid { ItemId = items[0].Id, UserId = u1.Id, Amount = 10500000, Timestamp = DateTime.Now.AddSeconds(-2) });
                        db.SaveChanges();

                        // 4. PHÒNG TRONG TƯƠNG LAI (Pending)
                        var futureRoom = new Room { Name = "Sự kiện Đồ Gỗ Mỹ Nghệ", CreatorId = admin.Id, StartTime = DateTime.Now.AddDays(2), Status = 0, CreatedAt = DateTime.Now };
                        db.Rooms.Add(futureRoom);
                        db.SaveChanges();

                        db.Items.Add(new Item { RoomId = futureRoom.Id, SellerId = u2.Id, Name = "Bộ bàn ghế Gỗ Trắc", Description = "Chạm khắc rồng phượng tinh xảo.", StartingPrice = 30000000, CurrentPrice = 30000000, Status = 0, QueueOrder = 1 });
                        db.SaveChanges();

                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("MÔ PHỎNG DỮ LIỆU THÀNH CÔNG:");
                        Console.WriteLine("- 4 Người dùng với đầy đủ lịch sử.");
                        Console.WriteLine("- 1 Phòng đã đóng (Thấy được trong Tab Lịch sử của khach2).");
                        Console.WriteLine("- 1 Phòng đang mở (Với vật phẩm đã có người đặt giá).");
                        Console.WriteLine("- 1 Phòng sắp diễn ra (Trong Tab Sảnh chờ).");
                        Console.WriteLine("--------------------------------------------------");
                    } catch(Exception ex) {
                        Console.WriteLine("[DB ERROR] Lỗi nạp dữ liệu: " + ex.Message);
                    }
                }
            }
        }
    }
}