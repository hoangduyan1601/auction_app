using System;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using AuctionClient.Utils;

namespace AuctionClient.Network
{
    public class TcpClientManager
    {
        private static TcpClientManager _instance;
        public static TcpClientManager Instance => _instance ??= new TcpClientManager();

        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);

        // Events cho UI đăng ký
        public event Action<string[]> OnLoginResponse;
        public event Action<string[]> OnRegisterResponse;
        public event Action<string[]> OnRoomsResponse;
        public event Action<string[]> OnCreateRoomResponse;
        public event Action<string[]> OnAddItemResponse;
        public event Action<string[]> OnItemInfoResponse;
        public event Action<string[]> OnItemQueueResponse;
        public event Action<string[]> OnBidHistoryResponse;
        public event Action<string[]> OnMyItemsResponse;
        public event Action<string[]> OnMyHistoryResponse;
        public event Action<string[]> OnNewBidBroadcast;
        public event Action<string[]> OnTimerBroadcast;
        public event Action<string[]> OnWarningBroadcast;
        public event Action<string[]> OnSoldBroadcast;
        public event Action<string> OnErrorMessage;
        public event Action OnDisconnected;

        private TcpClientManager() { }

        public async Task<bool> ConnectToServer(string ip, int port)
        {
            try
            {
                if (_client != null && _client.Connected) return true;

                _client = new TcpClient();
                await _client.ConnectAsync(ip, port);
                
                var stream = _client.GetStream();
                _reader = new StreamReader(stream);
                _writer = new StreamWriter(stream) { AutoFlush = true };

                // Chạy luồng lắng nghe server ngầm
                _ = Task.Run(ListenForMessages);
                return true;
            }
            catch (Exception ex)
            {
                OnErrorMessage?.Invoke($"Cannot connect to server: {ex.Message}");
                return false;
            }
        }

        private async Task ListenForMessages()
        {
            try
            {
                while (_client != null && _client.Connected)
                {
                    string message = await _reader.ReadLineAsync();
                    if (message == null) break;

                    ProcessMessage(message);
                }
            }
            catch (Exception ex)
            {
                OnErrorMessage?.Invoke($"Connection lost: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private void ProcessMessage(string message)
        {
            Console.WriteLine($"[RECEIVED] {message}");
            string[] parts = message.Split(Protocol.SEPARATOR);
            if (parts.Length == 0) return;

            string command = parts[0];
            switch (command)
            {
                case Protocol.RES_LOGIN: OnLoginResponse?.Invoke(parts); break;
                case Protocol.RES_REGISTER: OnRegisterResponse?.Invoke(parts); break;
                case Protocol.RES_ROOMS: OnRoomsResponse?.Invoke(parts); break;
                case Protocol.RES_CREATE_ROOM: OnCreateRoomResponse?.Invoke(parts); break;
                case Protocol.RES_ADD_ITEM: OnAddItemResponse?.Invoke(parts); break;
                case Protocol.RES_ITEM_QUEUE: OnItemQueueResponse?.Invoke(parts); break;
                case Protocol.RES_BID_HISTORY: OnBidHistoryResponse?.Invoke(parts); break;
                case Protocol.RES_MY_ITEMS: OnMyItemsResponse?.Invoke(parts); break;
                case Protocol.RES_MY_HISTORY: OnMyHistoryResponse?.Invoke(parts); break;
                case Protocol.BRC_NEW_BID: OnNewBidBroadcast?.Invoke(parts); break;
                case Protocol.BRC_TIMER: OnTimerBroadcast?.Invoke(parts); break;
                case Protocol.BRC_WARNING: OnWarningBroadcast?.Invoke(parts); break;
                case Protocol.BRC_SOLD: OnSoldBroadcast?.Invoke(parts); break;
                case Protocol.RES_ITEM_INFO: OnItemInfoResponse?.Invoke(parts); break;
                case Protocol.ERROR: OnErrorMessage?.Invoke(parts.Length > 1 ? parts[1] : "Unknown error"); break;
            }
        }

        public async Task SendMessage(string message)
        {
            await _sendLock.WaitAsync();
            try
            {
                if (_client == null || !_client.Connected || _writer == null)
                {
                    OnErrorMessage?.Invoke("Mất kết nối tới Server. Vui lòng đăng nhập lại.");
                    return;
                }
                await _writer.WriteLineAsync(message);
                Console.WriteLine($"[SENT] {message}");
            }
            catch (Exception ex)
            {
                OnErrorMessage?.Invoke($"Lỗi gửi dữ liệu: {ex.Message}");
            }
            finally
            {
                _sendLock.Release();
            }
        }

        // Helper methods gửi lệnh
        public async Task SendLogin(string username, string password) => 
            await SendMessage($"{Protocol.LOGIN}{Protocol.SEPARATOR}{username}{Protocol.SEPARATOR}{password}");

        public async Task SendRegister(string username, string password, string fullName, string phone) =>
            await SendMessage($"{Protocol.REGISTER}{Protocol.SEPARATOR}{username}{Protocol.SEPARATOR}{password}{Protocol.SEPARATOR}{fullName}{Protocol.SEPARATOR}{phone}");

        public async Task SendCreateRoom(string roomName, DateTime startTime) =>
            await SendMessage($"{Protocol.CREATE_ROOM}{Protocol.SEPARATOR}{roomName}{Protocol.SEPARATOR}{startTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");

        public async Task SendAddItem(int roomId, string name, string desc, string imgUrl, decimal startPrice, decimal? buyNow) =>
            await SendMessage($"{Protocol.ADD_ITEM}{Protocol.SEPARATOR}{roomId}{Protocol.SEPARATOR}{name}{Protocol.SEPARATOR}{desc}{Protocol.SEPARATOR}{imgUrl}{Protocol.SEPARATOR}{startPrice.ToString(CultureInfo.InvariantCulture)}{Protocol.SEPARATOR}{(buyNow?.ToString(CultureInfo.InvariantCulture) ?? "")}");

        public async Task SendGetRooms() => 
            await SendMessage(Protocol.GET_ROOMS);

        public async Task SendGetMyItems() =>
            await SendMessage(Protocol.GET_MY_ITEMS);

        public async Task SendGetMyHistory() =>
            await SendMessage(Protocol.GET_MY_HISTORY);

        public async Task SendJoinRoom(int roomId) => 
            await SendMessage($"{Protocol.JOIN_ROOM}{Protocol.SEPARATOR}{roomId}");

        public async Task SendLeaveRoom(int roomId) => 
            await SendMessage($"{Protocol.LEAVE_ROOM}{Protocol.SEPARATOR}{roomId}");

        public async Task SendBid(int itemId, decimal amount) => 
            await SendMessage($"{Protocol.BID}{Protocol.SEPARATOR}{itemId}{Protocol.SEPARATOR}{amount.ToString(CultureInfo.InvariantCulture)}");

        public async Task SendBuyNow(int itemId) =>
            await SendMessage($"{Protocol.BUY_NOW}{Protocol.SEPARATOR}{itemId}");

        public void Disconnect()
        {
            _reader?.Close();
            _writer?.Close();
            _client?.Close();
            OnDisconnected?.Invoke();
        }
    }
}