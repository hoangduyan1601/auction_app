using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using AuctionServer.Models;
using AuctionServer.Utils;
using Microsoft.EntityFrameworkCore;

namespace AuctionServer.Network
{
    public class TcpServerManager
    {
        private readonly TcpListener _listener;
        private readonly List<ClientHandler> _allClients = new List<ClientHandler>();
        private readonly ConcurrentDictionary<int, ClientHandler> _onlineUsers = new ConcurrentDictionary<int, ClientHandler>();
        private readonly ConcurrentDictionary<int, List<ClientHandler>> _roomClients = new ConcurrentDictionary<int, List<ClientHandler>>();
        private readonly object _clientsLock = new object();

        public TcpServerManager(int port = 8888)
        {
            _listener = new TcpListener(IPAddress.Any, port);
        }

        public async Task StartAsync()
        {
            _listener.Start();
            Console.WriteLine($"Server started on port 8888...");

            // Khởi động luồng đếm ngược
            _ = Task.Run(StartAuctionTimer);

            while (true)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    var handler = new ClientHandler(client, this);
                    
                    lock (_clientsLock)
                    {
                        _allClients.Add(handler);
                    }
                    
                    handler.Start();
                    Console.WriteLine("New client connected.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Accept error: {ex.Message}");
                }
            }
        }

        public void AddOnlineClient(int userId, ClientHandler handler)
        {
            _onlineUsers[userId] = handler;
        }

        public void RemoveClient(ClientHandler handler)
        {
            lock (_clientsLock)
            {
                _allClients.Remove(handler);
            }

            if (handler.UserId.HasValue)
            {
                _onlineUsers.TryRemove(handler.UserId.Value, out _);
            }

            // Xóa khỏi tất cả các phòng
            foreach (var room in _roomClients.Values)
            {
                lock (room)
                {
                    room.Remove(handler);
                }
            }
        }

        public void JoinRoom(int roomId, ClientHandler handler)
        {
            var clients = _roomClients.GetOrAdd(roomId, _ => new List<ClientHandler>());
            lock (clients)
            {
                if (!clients.Contains(handler))
                {
                    clients.Add(handler);
                }
            }
        }

        public void LeaveRoom(int roomId, ClientHandler handler)
        {
            if (_roomClients.TryGetValue(roomId, out var clients))
            {
                lock (clients)
                {
                    clients.Remove(handler);
                }
            }
        }

        public void LeaveAllRooms(ClientHandler handler)
        {
            foreach (var room in _roomClients.Values)
            {
                lock (room)
                {
                    room.Remove(handler);
                }
            }
        }

        public void BroadcastToRoom(int roomId, string message)
        {
            if (_roomClients.TryGetValue(roomId, out var clients))
            {
                List<ClientHandler> targets;
                lock (clients)
                {
                    targets = clients.ToList();
                }

                foreach (var client in targets)
                {
                    client.SendMessage(message);
                }
            }
        }

        private readonly ConcurrentDictionary<int, int> _roomTimers = new ConcurrentDictionary<int, int>();
        private readonly ConcurrentDictionary<int, int> _roomWarnings = new ConcurrentDictionary<int, int>();

        public void NotifyItemSold(int roomId)
        {
            // Reset timer to 0 to force next item lookup
            _roomTimers[roomId] = 0;
            _roomWarnings[roomId] = 0;
        }

        public void ResetTimer(int roomId)
        {
            _roomTimers[roomId] = 180; // Reset to 3 minutes
            _roomWarnings[roomId] = 0;
        }

        public void BroadcastNewBid(int roomId, string message)
        {
            ResetTimer(roomId);
            BroadcastToRoom(roomId, message);
        }

        private async Task StartAuctionTimer()
        {
            while (true)
            {
                try
                {
                    using (var db = new AuctionDbContext())
                    {
                        var activeRooms = db.Rooms.Where(r => r.Status == 1 || r.Status == 0).ToList();

                        foreach (var room in activeRooms)
                        {
                            // Nếu phòng đang Pending (Status 0) nhưng đã đến giờ StartTime -> Chuyển sang Active
                            if (room.Status == 0 && DateTime.Now >= room.StartTime)
                            {
                                room.Status = 1;
                                db.SaveChanges();
                                Console.WriteLine($"Room {room.Id} is now ACTIVE (Local Time Check).");
                                BroadcastAllRooms();
                            }

                            if (room.Status != 1) continue;

                            var activeItem = db.Items.FirstOrDefault(i => i.RoomId == room.Id && i.Status == 1);
                            
                            if (activeItem == null)
                            {
                                // Tìm vật phẩm tiếp theo trong hàng đợi
                                var nextItem = db.Items
                                    .Where(i => i.RoomId == room.Id && i.Status == 0)
                                    .OrderBy(i => i.QueueOrder)
                                    .FirstOrDefault();

                                if (nextItem != null)
                                {
                                    nextItem.Status = 1; // Lên sàn
                                    db.SaveChanges();
                                    
                                    _roomTimers[room.Id] = 180; // 3 phút
                                    _roomWarnings[room.Id] = 0;

                                    var seller = db.Users.Find(nextItem.SellerId);
                                    // Định dạng: RES_ITEM_INFO|roomId|itemId|name|price|seller|buyNow|description
                                    string itemInfo = $"{Protocol.RES_ITEM_INFO}{Protocol.SEPARATOR}{room.Id}{Protocol.SEPARATOR}{nextItem.Id}{Protocol.SEPARATOR}{nextItem.Name}{Protocol.SEPARATOR}{nextItem.CurrentPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)}{Protocol.SEPARATOR}{seller?.FullName}{Protocol.SEPARATOR}{(nextItem.BuyNowPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "")}{Protocol.SEPARATOR}{nextItem.Description}";
                                    BroadcastToRoom(room.Id, itemInfo);
                                    Console.WriteLine($"Room {room.Id}: Item {nextItem.Id} is now UP FOR AUCTION.");
                                }
                                else
                                {
                                    // Hết hàng trong phòng -> Đóng phòng
                                    room.Status = 2; // Closed
                                    db.SaveChanges();
                                    BroadcastToRoom(room.Id, $"{Protocol.ERROR}{Protocol.SEPARATOR}Phòng đã kết thúc do hết vật phẩm.");
                                    Console.WriteLine($"Room {room.Id} is now CLOSED (Empty Queue).");
                                    BroadcastAllRooms();
                                }
                                continue;
                            }

                            // Xử lý đếm ngược cho Active Item
                            int timeLeft = _roomTimers.GetOrAdd(room.Id, 180);
                            int warningLevel = _roomWarnings.GetOrAdd(room.Id, 0);

                            if (timeLeft > 0)
                            {
                                timeLeft--;
                                _roomTimers[room.Id] = timeLeft;
                                
                                // Broadcast timer mỗi giây
                                string timerMsg = $"{Protocol.BRC_TIMER}{Protocol.SEPARATOR}{room.Id}{Protocol.SEPARATOR}{timeLeft}";
                                BroadcastToRoom(room.Id, timerMsg);
                            }
                            else
                            {
                                // Hết thời gian chặng hiện tại -> Xử lý warning hoặc chốt
                                warningLevel++;
                                _roomWarnings[room.Id] = warningLevel;

                                if (warningLevel <= 3)
                                {
                                    // Gửi cảnh báo: BRC_WARNING|roomId|level|text
                                    string warnMsg = $"{Protocol.BRC_WARNING}{Protocol.SEPARATOR}{room.Id}{Protocol.SEPARATOR}{warningLevel}{Protocol.SEPARATOR}{(warningLevel == 1 ? "Lần thứ nhất!" : warningLevel == 2 ? "Lần thứ hai!" : "Lần cuối cùng!!!")}";
                                    BroadcastToRoom(room.Id, warnMsg);
                                    
                                    _roomTimers[room.Id] = 30; // Đợi 30s cho mỗi lần cảnh báo
                                    Console.WriteLine($"Room {room.Id}: Warning {warningLevel}");
                                }
                                else
                                {
                                    // Chốt phiên (Sold/Unsold)
                                    activeItem.Status = activeItem.WinnerId != null ? 2 : 3; // 2: Sold, 3: Unsold
                                    db.SaveChanges();

                                    // BRC_SOLD|roomId|itemId|winnerId|price
                                    string resultMsg = $"{Protocol.BRC_SOLD}{Protocol.SEPARATOR}{room.Id}{Protocol.SEPARATOR}{activeItem.Id}{Protocol.SEPARATOR}{(activeItem.WinnerId?.ToString() ?? "None")}{Protocol.SEPARATOR}{activeItem.CurrentPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                                    BroadcastToRoom(room.Id, resultMsg);
                                    Console.WriteLine($"Room {room.Id}: Item {activeItem.Id} SOLD to User {activeItem.WinnerId}");

                                    _roomTimers[room.Id] = 0; // Trigger tìm item tiếp theo ở vòng lặp sau
                                    _roomWarnings[room.Id] = 0;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Timer error: {ex.Message}");
                }

                await Task.Delay(1000);
            }
        }

        public void BroadcastAllRooms()
        {
            try
            {
                using (var db = new AuctionDbContext())
                {
                    var rooms = db.Rooms.Include(r => r.Creator).ToList();
                    string roomData = string.Join(";", rooms.Select(r => $"{r.Id},{r.Name},{r.Status},{r.StartTime.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)},{r.Creator?.FullName}"));
                    string message = $"{Protocol.RES_ROOMS}{Protocol.SEPARATOR}{roomData}";

                    List<ClientHandler> targets;
                    lock (_clientsLock)
                    {
                        targets = _allClients.ToList();
                    }

                    foreach (var client in targets)
                    {
                        client.SendMessage(message);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BROADCAST ROOMS ERROR] {ex.Message}");
            }
        }
    }
}