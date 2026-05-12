using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using AuctionServer.Models;
using AuctionServer.Utils;
using Microsoft.EntityFrameworkCore;

namespace AuctionServer.Network
{
    public class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly TcpServerManager _serverManager;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;
        
        public int? UserId { get; private set; }
        private static readonly object _bidLock = new object();

        public ClientHandler(TcpClient client, TcpServerManager serverManager)
        {
            _client = client;
            _serverManager = serverManager;
        }

        public void Start()
        {
            Task.Run(async () => await HandleClientAsync());
        }

        private async Task HandleClientAsync()
        {
            try
            {
                _stream = _client.GetStream();
                _reader = new StreamReader(_stream);
                _writer = new StreamWriter(_stream) { AutoFlush = true };

                while (true)
                {
                    string message = await _reader.ReadLineAsync();
                    if (message == null) break;

                    try {
                        ProcessMessage(message);
                    } catch (Exception ex) {
                        Console.WriteLine($"[CRITICAL ERROR] ProcessMessage: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT DISCONNECTED] {ex.Message}");
            }
            finally
            {
                _serverManager.RemoveClient(this);
                _client.Close();
            }
        }

        public void SendMessage(string message)
        {
            try
            {
                if (_writer != null) _writer.WriteLine(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SEND ERROR] {ex.Message}");
            }
        }

        private void ProcessMessage(string message)
        {
            string[] parts = message.Split(Protocol.SEPARATOR);
            if (parts.Length == 0) return;

            string command = parts[0];
            Console.WriteLine($"[RECV] Command: {command} from User: {UserId ?? -1}");

            switch (command)
            {
                case Protocol.LOGIN: HandleLogin(parts); break;
                case Protocol.REGISTER: HandleRegister(parts); break;
                case Protocol.GET_ROOMS: HandleGetRooms(); break;
                case Protocol.CREATE_ROOM: HandleCreateRoom(parts); break;
                case Protocol.ADD_ITEM: HandleAddItem(parts); break;
                case Protocol.JOIN_ROOM: HandleJoinRoom(parts); break;
                case Protocol.LEAVE_ROOM: HandleLeaveRoom(parts); break;
                case Protocol.BID: HandleBid(parts); break;
                case Protocol.BUY_NOW: HandleBuyNow(parts); break;
                case Protocol.GET_MY_ITEMS: HandleGetMyItems(); break;
                case Protocol.GET_MY_HISTORY: HandleGetMyHistory(); break;
                default: SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Unknown command: {command}"); break;
            }
        }

        private void HandleGetMyItems()
        {
            if (UserId == null) return;
            try
            {
                using (var db = new AuctionDbContext())
                {
                    var items = db.Items.Include(i => i.Room)
                        .Where(i => i.SellerId == UserId.Value)
                        .OrderByDescending(i => i.Id)
                        .ToList();

                    string itemData = string.Join(";", items.Select(i => 
                        $"{i.Id},{i.Name},{i.Room?.Name ?? "N/A"},{i.StartingPrice.ToString(CultureInfo.InvariantCulture)},{i.CurrentPrice.ToString(CultureInfo.InvariantCulture)},{i.Status}"));
                    
                    SendMessage($"{Protocol.RES_MY_ITEMS}{Protocol.SEPARATOR}{itemData}");
                }
            }
            catch (Exception ex) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi tải hàng đang bán: {ex.Message}"); }
        }

        private void HandleGetMyHistory()
        {
            if (UserId == null) return;
            try
            {
                using (var db = new AuctionDbContext())
                {
                    var items = db.Items.Include(i => i.Room)
                        .Where(i => i.WinnerId == UserId.Value && i.Status == 2)
                        .OrderByDescending(i => i.Id)
                        .ToList();

                    string historyData = string.Join(";", items.Select(i => 
                        $"{i.Id},{i.Name},{i.Room?.Name ?? "N/A"},{i.CurrentPrice.ToString(CultureInfo.InvariantCulture)},{i.Status}"));
                    
                    SendMessage($"{Protocol.RES_MY_HISTORY}{Protocol.SEPARATOR}{historyData}");
                }
            }
            catch (Exception ex) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi tải lịch sử: {ex.Message}"); }
        }

        private void HandleLogin(string[] parts)
        {
            try {
                if (parts.Length < 3) return;
                string username = parts[1];
                string password = parts[2];

                using (var db = new AuctionDbContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
                    if (user != null)
                    {
                        UserId = user.Id;
                        _serverManager.AddOnlineClient(user.Id, this);
                        SendMessage($"{Protocol.RES_LOGIN}{Protocol.SEPARATOR}SUCCESS{Protocol.SEPARATOR}{user.Id}{Protocol.SEPARATOR}{user.FullName}{Protocol.SEPARATOR}{user.PhoneNumber}");
                        Console.WriteLine($"[LOGIN] User {user.Username} logged in successfully.");
                    }
                    else
                    {
                        SendMessage($"{Protocol.RES_LOGIN}{Protocol.SEPARATOR}FAILED{Protocol.SEPARATOR}Sai tài khoản hoặc mật khẩu");
                    }
                }
            } catch (Exception ex) {
                Console.WriteLine($"[LOGIN ERROR] {ex.Message}\n{ex.StackTrace}");
                SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Login internal error.");
            }
        }

        private void HandleRegister(string[] parts)
        {
            try {
                if (parts.Length < 5) return;
                string username = parts[1];
                string password = parts[2];
                string fullName = parts[3];
                string phone = parts[4];

                using (var db = new AuctionDbContext())
                {
                    if (db.Users.Any(u => u.Username == username))
                    {
                        SendMessage($"{Protocol.RES_REGISTER}{Protocol.SEPARATOR}FAILED{Protocol.SEPARATOR}Tên đăng nhập đã tồn tại");
                        return;
                    }

                    var user = new User { Username = username, Password = password, FullName = fullName, PhoneNumber = phone, CreatedAt = DateTime.UtcNow };
                    db.Users.Add(user);
                    db.SaveChanges();
                    SendMessage($"{Protocol.RES_REGISTER}{Protocol.SEPARATOR}SUCCESS");
                }
            } catch (Exception ex) {
                Console.WriteLine($"[REG ERROR] {ex.Message}");
                SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Register error: {ex.Message}");
            }
        }

        private void HandleCreateRoom(string[] parts)
        {
            if (UserId == null) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Chưa đăng nhập."); return; }
            if (parts.Length < 3) return;
            
            string roomName = parts[1];
            if (!DateTime.TryParseExact(parts[2], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTime))
            {
                SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Định dạng ngày sai.");
                return;
            }

            try
            {
                using (var db = new AuctionDbContext())
                {
                    var room = new Room { Name = roomName, CreatorId = UserId.Value, StartTime = startTime, Status = 0, CreatedAt = DateTime.Now };
                    db.Rooms.Add(room);
                    db.SaveChanges();
                    Console.WriteLine($"[ROOM] Created ID: {room.Id} by User: {UserId}");
                    SendMessage($"{Protocol.RES_CREATE_ROOM}{Protocol.SEPARATOR}SUCCESS{Protocol.SEPARATOR}{room.Id}");
                }
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"[DB ERROR] CreateRoom: {msg}");
                SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi DB: {msg}");
            }
        }

        private void HandleAddItem(string[] parts)
        {
            if (UserId == null || parts.Length < 7) return;
            try
            {
                int roomId = int.Parse(parts[1]);
                decimal startPrice = decimal.Parse(parts[5], CultureInfo.InvariantCulture);
                decimal? buyNow = string.IsNullOrEmpty(parts[6]) ? null : (decimal?)decimal.Parse(parts[6], CultureInfo.InvariantCulture);

                using (var db = new AuctionDbContext())
                {
                    int maxOrder = db.Items.Where(i => i.RoomId == roomId).Select(i => (int?)i.QueueOrder).Max() ?? 0;
                    var item = new Item { RoomId = roomId, SellerId = UserId.Value, Name = parts[2], Description = parts[3], ImageUrl = parts[4], StartingPrice = startPrice, CurrentPrice = startPrice, BuyNowPrice = buyNow, Status = 0, QueueOrder = maxOrder + 1 };
                    db.Items.Add(item);
                    db.SaveChanges();
                    SendMessage($"{Protocol.RES_ADD_ITEM}{Protocol.SEPARATOR}SUCCESS");
                }
            }
            catch (Exception ex) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi thêm vật phẩm: {ex.Message}"); }
        }

        private void HandleBuyNow(string[] parts)
        {
            if (UserId == null || parts.Length < 2) return;
            lock (_bidLock)
            {
                try {
                    using (var db = new AuctionDbContext())
                    {
                        var item = db.Items.Include(i => i.Room).FirstOrDefault(i => i.Id == int.Parse(parts[1]));
                        if (item == null || item.Status != 1 || item.BuyNowPrice == null) return;

                        // THỰC HIỆN YÊU CẦU: Không thể mua ngay sản phẩm của chính mình
                        if (item.SellerId == UserId)
                        {
                            SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Bạn không thể mua ngay sản phẩm của chính mình.");
                            return;
                        }

                        item.CurrentPrice = item.BuyNowPrice.Value;
                        item.WinnerId = UserId;
                        item.Status = 2; // Sold
                        db.Bids.Add(new Bid { ItemId = item.Id, UserId = UserId.Value, Amount = item.BuyNowPrice.Value, Timestamp = DateTime.UtcNow });
                        db.SaveChanges();

                        _serverManager.BroadcastToRoom(item.RoomId, $"{Protocol.BRC_SOLD}{Protocol.SEPARATOR}{item.RoomId}{Protocol.SEPARATOR}{item.Id}{Protocol.SEPARATOR}{UserId}{Protocol.SEPARATOR}{item.CurrentPrice.ToString(CultureInfo.InvariantCulture)}");
                        _serverManager.NotifyItemSold(item.RoomId);
                    }
                } catch (Exception ex) { Console.WriteLine($"[BUY NOW ERROR] {ex.Message}"); }
            }
        }

        private void HandleJoinRoom(string[] parts)
        {
            if (parts.Length < 2) return;
            int roomId = int.Parse(parts[1]);

            // Mỗi người chỉ tham gia 1 phòng
            _serverManager.LeaveAllRooms(this);
            _serverManager.JoinRoom(roomId, this);

            try {
                using (var db = new AuctionDbContext())
                {
                    var activeItem = db.Items.FirstOrDefault(i => i.RoomId == roomId && i.Status == 1);
                    if (activeItem != null)
                    {
                        var seller = db.Users.Find(activeItem.SellerId);
                        // Định dạng: RES_ITEM_INFO|roomId|itemId|name|price|seller|buyNow|description
                        SendMessage($"{Protocol.RES_ITEM_INFO}{Protocol.SEPARATOR}{roomId}{Protocol.SEPARATOR}{activeItem.Id}{Protocol.SEPARATOR}{activeItem.Name}{Protocol.SEPARATOR}{activeItem.CurrentPrice.ToString(CultureInfo.InvariantCulture)}{Protocol.SEPARATOR}{seller?.FullName}{Protocol.SEPARATOR}{(activeItem.BuyNowPrice?.ToString(CultureInfo.InvariantCulture) ?? "")}{Protocol.SEPARATOR}{activeItem.Description}");
                    }
                    else
                    {
                        SendMessage($"{Protocol.RES_ITEM_INFO}{Protocol.SEPARATOR}{roomId}{Protocol.SEPARATOR}0{Protocol.SEPARATOR}Đang chờ vật phẩm hoặc phiên chưa bắt đầu...{Protocol.SEPARATOR}0{Protocol.SEPARATOR}-{Protocol.SEPARATOR}{Protocol.SEPARATOR}");
                    }

                    var queueItems = db.Items.Where(i => i.RoomId == roomId).OrderBy(i => i.QueueOrder).ToList();
                    string queueData = string.Join(";", queueItems.Select(i => $"{i.Name},{(i.Status == 1 ? "LIVE" : (i.Status == 2 ? "SOLD" : "Wait"))}"));
                    SendMessage($"{Protocol.RES_ITEM_QUEUE}{Protocol.SEPARATOR}{roomId}{Protocol.SEPARATOR}{queueData}");

                    // 3. Gửi lịch sử đặt giá của vật phẩm hiện tại (nếu có)
                    if (activeItem != null)
                    {
                        var history = db.Bids.Include(b => b.User)
                            .Where(b => b.ItemId == activeItem.Id)
                            .OrderBy(b => b.Timestamp)
                            .ToList();
                        
                        // Định dạng: RES_BID_HISTORY|roomId|time,fullName,amount;...
                        string historyData = string.Join(";", history.Select(b => 
                            $"{b.Timestamp:HH:mm:ss},{b.User.FullName},{b.Amount.ToString(CultureInfo.InvariantCulture)}"));
                        
                        SendMessage($"{Protocol.RES_BID_HISTORY}{Protocol.SEPARATOR}{roomId}{Protocol.SEPARATOR}{historyData}");
                    }
                }
            } catch (Exception ex) { Console.WriteLine($"[JOIN ROOM ERROR] {ex.Message}"); }
            Console.WriteLine($"User {UserId} joined room {roomId}");
        }

        private void HandleLeaveRoom(string[] parts)
        {
            if (parts.Length < 2) return;
            _serverManager.LeaveRoom(int.Parse(parts[1]), this);
        }

        private void HandleBid(string[] parts)
        {
            if (UserId == null || parts.Length < 3) return;
            lock (_bidLock)
            {
                try {
                    int itemId = int.Parse(parts[1]);
                    decimal amount = decimal.Parse(parts[2], CultureInfo.InvariantCulture);
                    using (var db = new AuctionDbContext())
                    {
                        var item = db.Items.Find(itemId);
                        if (item == null || item.Status != 1) return;

                        decimal minBid = item.CurrentPrice + 100000;
                        if (amount < minBid)
                        {
                            SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Giá đặt tối thiểu phải là: {minBid.ToString(CultureInfo.InvariantCulture)} VNĐ");
                            return;
                        }

                        if (item.SellerId == UserId)
                        {
                            SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Không thể đấu giá hàng của mình.");
                            return;
                        }

                        item.CurrentPrice = amount;
                        item.WinnerId = UserId;
                        db.Bids.Add(new Bid { ItemId = itemId, UserId = UserId.Value, Amount = amount, Timestamp = DateTime.UtcNow });
                        db.SaveChanges();
                        // BRC_NEW_BID|roomId|itemId|amount|userId
                        _serverManager.BroadcastNewBid(item.RoomId, $"{Protocol.BRC_NEW_BID}{Protocol.SEPARATOR}{item.RoomId}{Protocol.SEPARATOR}{itemId}{Protocol.SEPARATOR}{amount.ToString(CultureInfo.InvariantCulture)}{Protocol.SEPARATOR}{UserId}");
                    }
                } catch (Exception ex) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi đặt giá: {ex.Message}"); }
            }
        }

        private void HandleGetRooms()
        {
            try {
                using (var db = new AuctionDbContext())
                {
                    var rooms = db.Rooms.Include(r => r.Creator).ToList();
                    string roomData = string.Join(";", rooms.Select(r => $"{r.Id},{r.Name},{r.Status},{r.StartTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)},{r.Creator?.FullName}"));
                    SendMessage($"{Protocol.RES_ROOMS}{Protocol.SEPARATOR}{roomData}");
                }
            } catch (Exception ex) { SendMessage($"{Protocol.ERROR}{Protocol.SEPARATOR}Lỗi tải danh sách: {ex.Message}"); }
        }
    }
}