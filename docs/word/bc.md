# BÁO CÁO BÀI TẬP LỚN: LẬP TRÌNH MẠNG
## ĐỀ TÀI: XÂY DỰNG HỆ THỐNG ĐẤU GIÁ TRỰC TUYẾN (LIVE AUCTION SYSTEM)

---

## PHẦN GIỚI THIỆU

### 1. Đặt vấn đề
Trong bối cảnh chuyển đổi số mạnh mẽ, thương mại điện tử không chỉ dừng lại ở việc mua bán cố định giá mà còn mở rộng sang các hình thức tương tác cao như đấu giá trực tuyến. Đấu giá trực tuyến mang lại giá trị tối ưu cho cả người bán (thu được mức giá cao nhất có thể) và người mua (có cơ hội sở hữu vật phẩm quý hiếm với mức giá cạnh tranh). 

Tuy nhiên, thách thức lớn nhất của các hệ thống đấu giá "Live" (trực tiếp) là yêu cầu khắt khe về mặt thời gian thực (Real-time). Một độ trễ mạng dù chỉ vài giây cũng có thể làm sai lệch kết quả đấu giá, gây mất công bằng cho người tham gia. Do đó, việc nghiên cứu các giao thức mạng, cơ chế xử lý đồng bộ và quản lý kết nối đồng thời là cực kỳ quan trọng.

### 2. Mục tiêu của đề tài
Đề tài này được thực hiện nhằm giải quyết các mục tiêu sau:
- **Về lý thuyết**: Hệ thống hóa kiến thức về mô hình Client-Server, giao thức TCP/IP, lập trình Socket và xử lý đa luồng (Multi-threading).
- **Về thực hành**: Xây dựng thành công một hệ thống đấu giá hoàn chỉnh gồm Server quản lý tập trung và Client giao diện đồ họa.
- **Về kỹ năng**: Thành thạo việc thiết kế giao thức truyền tin (Custom Protocol), xử lý bất đồng bộ (Asynchronous Programming) và quản lý dữ liệu với ORM (Entity Framework Core).

### 3. Đối tượng và Phạm vi nghiên cứu
- **Đối tượng**: Các kỹ thuật lập trình mạng trên nền tảng .NET.
- **Phạm vi**: 
    - Xây dựng Server dựa trên Console để tối ưu hiệu suất xử lý logic.
    - Xây dựng Client dựa trên Windows Forms để tạo trải nghiệm người dùng trực quan.
    - Giao tiếp thông qua mạng LAN/Internet bằng địa chỉ IP và Port.
    - Giới hạn trong quy mô đồ án môn học với cơ chế lưu trữ In-Memory/Database đơn giản.

---

## CHƯƠNG I: CƠ SỞ LÝ THUYẾT

### 1. Mô hình tham chiếu OSI và Giao thức TCP/IP
#### 1.1. Mô hình OSI
Mô hình OSI (Open Systems Interconnection) gồm 7 lớp. Trong đồ án này, chúng ta tập trung vào:
- **Lớp 4 (Transport Layer)**: Nơi giao thức TCP hoạt động, đảm bảo truyền tải dữ liệu tin cậy.
- **Lớp 7 (Application Layer)**: Nơi chúng ta định nghĩa giao thức đấu giá (Protocol) để Client và Server hiểu nhau.

#### 1.2. Tại sao chọn TCP thay vì UDP?
Trong hệ thống đấu giá, tính toàn vẹn của dữ liệu là ưu tiên hàng đầu.
- **TCP (Transmission Control Protocol)**: Đảm bảo dữ liệu đến đúng thứ tự, không mất gói tin (Packet). Nếu một lệnh đặt giá (BID) bị mất trên đường truyền, TCP sẽ tự động gửi lại. Điều này là bắt buộc để đảm bảo tính công bằng.
- **UDP (User Datagram Protocol)**: Dù nhanh hơn nhưng không đảm bảo độ tin cậy. Nếu dùng UDP, một người dùng có thể đặt giá nhưng Server không nhận được, dẫn đến tranh chấp.

### 2. Lập trình Socket trong .NET
.NET cung cấp các lớp trừu tượng hóa cao giúp việc lập trình Socket trở nên dễ dàng hơn:

#### 2.1. Lớp TcpListener (Server Side)
Đảm nhiệm vai trò lắng nghe các yêu cầu kết nối.
- `TcpListener(IPAddress, Port)`: Khởi tạo listener.
- `Start()`: Bắt đầu lắng nghe.
- `AcceptTcpClientAsync()`: Chấp nhận một kết nối mới từ Client một cách bất đồng bộ, trả về đối tượng `TcpClient`.

#### 2.2. Lớp TcpClient (Client Side & Connection Representation)
Đại diện cho một kết nối Socket.
- `ConnectAsync(IP, Port)`: Thiết lập kết nối tới Server.
- `GetStream()`: Lấy đối tượng `NetworkStream` để thực hiện đọc/ghi dữ liệu.

#### 2.3. NetworkStream, StreamReader và StreamWriter
Dữ liệu truyền qua Socket là mảng Byte. Để làm việc với dữ liệu văn bản (Text-based Protocol) một cách thuận tiện, chúng ta sử dụng:
- `StreamReader`: Để đọc dữ liệu dòng theo dòng (`ReadLine`).
- `StreamWriter`: Để gửi dữ liệu và tự động xóa bộ đệm (`WriteLine` với `AutoFlush = true`).

### 3. Xử lý đa luồng và Bất đồng bộ (Async/Await)
Hệ thống đấu giá cần xử lý hàng trăm kết nối cùng lúc.
- **Multi-threading**: Mỗi Client được xử lý trong một Task riêng biệt để tránh làm nghẽn Server.
- **Concurrent Collections**: Sử dụng `ConcurrentDictionary` để quản lý danh sách người dùng online và các phòng đấu giá, đảm bảo an toàn khi nhiều luồng cùng truy cập (Thread-safety).

### 4. Thuật toán xử lý Đấu giá Trực tiếp
Thuật toán cốt lõi của Server bao gồm các bước:
1. **Quản lý phiên (Session)**: Mỗi phòng có trạng thái (Pending, Active, Closed).
2. **Quản lý vật phẩm (Queue)**: Các vật phẩm được xếp hàng. Khi vật phẩm 1 kết thúc, vật phẩm 2 tự động lên sàn.
3. **Cơ chế Đếm ngược (Count-down Timer)**:
    - Khi vật phẩm lên sàn: Bắt đầu đếm ngược (ví dụ 60 giây).
    - Khi có người đặt giá mới: Nếu thời gian còn lại < 10 giây, reset về 10 giây để tạo cơ hội cạnh tranh.
    - Khi hết giờ: Thực hiện 3 lần cảnh báo (Lần thứ nhất, Lần thứ hai, Lần cuối cùng).
    - Kết thúc: Chốt người thắng cuộc và cập nhật Database.

---

## CHƯƠNG II: LẬP TRÌNH XÂY DỰNG ỨNG DỤNG

### 1. Kiến trúc Hệ thống (Architectural Design)
Hệ thống được thiết kế theo mô hình 3 lớp (3-Tier Architecture) thu nhỏ:
- **Presentation Layer**: AuctionClient (WinForms).
- **Business Logic Layer**: AuctionServer (Logic xử lý đấu giá, Timer).
- **Data Access Layer**: EF Core + DataStorage (Quản lý dữ liệu).

### 2. Thiết kế Cơ sở dữ liệu (Database Schema)
Sử dụng Entity Framework Core với các thực thể chính:
- **User**: `Id, Username, Password, FullName, PhoneNumber, Balance`.
- **Room**: `Id, Name, CreatorId, StartTime, Status` (0: Chờ, 1: Đang diễn ra, 2: Kết thúc).
- **Item**: `Id, RoomId, SellerId, Name, Description, StartingPrice, CurrentPrice, BuyNowPrice, WinnerId, Status, QueueOrder`.
- **Bid**: `Id, ItemId, UserId, Amount, Timestamp`.

### 3. Chi tiết Giao thức truyền tin (Protocol Design)
Chúng ta xây dựng một giao thức riêng (Custom Application Protocol) để định nghĩa các hành động.
**Cấu trúc tin nhắn**: `COMMAND|PARAM1|PARAM2|...`

| Lệnh | Mô tả | Tham số |
|---|---|---|
| LOGIN | Đăng nhập | Username, Password |
| REGISTER | Đăng ký | Username, Password, FullName, Phone |
| CREATE_ROOM | Tạo phòng | RoomName, StartTime |
| JOIN_ROOM | Tham gia phòng | RoomId |
| BID | Đặt giá | ItemId, Amount |
| BRC_TIMER | Broadcast thời gian | RoomId, SecondsLeft |
| BRC_SOLD | Thông báo chốt giá | RoomId, ItemId, Winner, Price |

### 4. Triển khai phía Server (AuctionServer)

#### 4.1. Lớp TcpServerManager
Đây là lớp trung tâm điều phối toàn bộ kết nối. Nó chứa một `TcpListener` chạy trong vòng lặp vô hạn để đón nhận Client.
```csharp
public async Task StartAsync() {
    _listener.Start();
    _ = Task.Run(StartAuctionTimer); // Chạy luồng đếm ngược riêng biệt
    while (true) {
        TcpClient client = await _listener.AcceptTcpClientAsync();
        var handler = new ClientHandler(client, this);
        handler.Start(); // Mỗi Client là một Task mới
    }
}
```

#### 4.2. Lớp ClientHandler
Xử lý các yêu cầu cụ thể của từng Client. Sử dụng `switch-case` để phân loại lệnh.
```csharp
private void ProcessMessage(string message) {
    string[] parts = message.Split('|');
    string command = parts[0];
    switch (command) {
        case "LOGIN": HandleLogin(parts); break;
        case "BID": HandleBid(parts); break;
        // ... các lệnh khác
    }
}
```

#### 4.3. Cơ chế Broadcast
Khi có một sự kiện (ví dụ có người đặt giá mới), Server cần thông báo cho toàn bộ người dùng trong phòng đó.
```csharp
public void BroadcastToRoom(int roomId, string message) {
    if (_roomClients.TryGetValue(roomId, out var clients)) {
        foreach (var client in clients) {
            client.SendMessage(message);
        }
    }
}
```

### 5. Triển khai phía Client (AuctionClient)

#### 5.1. Lớp TcpClientManager (Singleton Pattern)
Sử dụng mẫu thiết kế Singleton để đảm bảo toàn bộ ứng dụng chỉ dùng chung một kết nối Socket duy nhất.
- Sử dụng **Events/Delegates** để thông báo cho giao diện (UI) khi nhận được dữ liệu từ Server.
- Ví dụ: `public event Action<string[]> OnNewBidBroadcast;`

#### 5.2. Giao diện WinForms và Thread-Safety
Vì các phản hồi từ Server đến trên một luồng phụ (Background Thread), nên khi cập nhật giao diện (Label, Grid), chúng ta phải dùng `Invoke`:
```csharp
this.Invoke((MethodInvoker)delegate {
    lblCurrentPrice.Text = newPrice + " VNĐ";
});
```

---

## CHƯƠNG III: KẾT QUẢ THỰC NGHIỆM

### 1. Chuẩn bị môi trường
- Chạy `AuctionServer.exe` trên máy chủ (hoặc localhost).
- Mở 3-4 cửa sổ `AuctionClient.exe` để giả lập các người dùng khác nhau.
- Tài khoản mẫu: `user1/123`, `user2/123`, `admin/admin`.

### 2. Các kịch bản kiểm thử (Test Cases)

#### 2.1. Test Case 1: Đăng nhập và Đồng bộ danh sách phòng
- **Mục tiêu**: Kiểm tra tính ổn định của kết nối ban đầu.
- **Thao tác**: User1 đăng nhập thành công. User2 đăng ký tài khoản mới.
- **Kết quả**: 
    - [Hình ảnh 1: Giao diện Đăng nhập thành công]
    - [Hình ảnh 2: Danh sách phòng hiển thị đúng dữ liệu từ DB]

#### 2.2. Test Case 2: Đấu giá thời gian thực
- **Mục tiêu**: Kiểm tra cơ chế Broadcast và Reset Timer.
- **Thao tác**: 
    1. User1 vào phòng "Đồ cổ". Vật phẩm "Bình hoa" đang ở giá 1.000.000đ.
    2. User2 vào cùng phòng.
    3. User1 đặt giá 1.100.000đ.
- **Kết quả**: 
    - Server nhận lệnh BID, gửi lệnh `BRC_NEW_BID` tới cả User1 và User2.
    - Cả hai màn hình đều cập nhật giá mới và Timer reset về 10s.
    - [Hình ảnh 3: Màn hình đấu giá giữa 2 Client]

#### 2.3. Test Case 3: Chốt vật phẩm và Chuyển hàng đợi
- **Mục tiêu**: Kiểm tra logic chốt giá tự động.
- **Thao tác**: Không ai đặt giá thêm trong 30 giây cuối.
- **Kết quả**: 
    - Server phát đi 3 cảnh báo: "Lần 1", "Lần 2", "Lần cuối".
    - Sau cảnh báo cuối, Server gửi lệnh `BRC_SOLD`.
    - Vật phẩm tiếp theo trong phòng (nếu có) tự động được đưa lên sàn.
    - [Hình ảnh 4: Thông báo chúc mừng người thắng cuộc]

### 3. Đánh giá hiệu năng
- Độ trễ (Latency): Trung bình < 50ms khi chạy trong mạng LAN.
- Khả năng chịu tải: Thử nghiệm ổn định với 10 Client kết nối đồng thời.
- Tài nguyên: Server chiếm dụng < 50MB RAM.

---

## PHẦN KẾT LUẬN

### 1. Kết quả đạt được
- Xây dựng thành công hệ thống đấu giá theo mô hình Client-Server thực thụ.
- Giải quyết được bài toán đồng bộ thời gian thực giữa nhiều người dùng.
- Áp dụng hiệu quả các kỹ thuật lập trình nâng cao trong C#: Task, Singleton, Events, EF Core.
- Giao thức truyền tin tự định nghĩa hoạt động ổn định và dễ mở rộng.

### 2. Hướng phát triển tương lai
- **Bảo mật**: Triển khai mã hóa SSL/TLS cho Socket để bảo vệ thông tin cá nhân và giao dịch.
- **Tính năng**: Thêm tính năng thanh toán trực tuyến, nạp tiền vào ví.
- **Mở rộng**: Chuyển đổi sang kiến trúc Microservices để hỗ trợ hàng triệu người dùng.
- **Giao diện**: Phát triển thêm phiên bản Web (Blazor/React) và Mobile (Flutter) sử dụng cùng một Backend.

---

## TÀI LIỆU THAM KHẢO
1. **Microsoft Docs**: "Network Programming in .NET" - [link](https://learn.microsoft.com/en-us/dotnet/framework/network-programming/).
2. **Entity Framework Core documentation**: "In-Memory Database Provider" - [link](https://learn.microsoft.com/en-us/ef/core/providers/in-memory/).
3. **Sách**: "C# 10 and .NET 6 – Modern Cross-Platform Development" của Mark J. Price.
4. **Giáo trình**: "Lập trình mạng" - Học viện Công nghệ Bưu chính Viễn thông.
