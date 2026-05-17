# CHƯƠNG 4: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 4.1. Kết luận

Sau một thời gian nghiên cứu và triển khai, đề tài "Xây dựng hệ thống đấu giá trực tuyến (Live Auction System)" đã hoàn thành các mục tiêu đề ra ban đầu. Dưới đây là những kết quả chính đạt được:

### 4.1.1. Những kết quả đạt được
- **Về mặt kỹ thuật**: Xây dựng thành công hệ thống Client-Server sử dụng giao thức TCP/IP thông qua Socket trong .NET. Hệ thống đảm bảo tính toàn vẹn dữ liệu và khả năng truyền tải thông tin theo thời gian thực (Real-time).
- **Về mặt logic nghiệp vụ**: Triển khai đầy đủ các tính năng cốt lõi như quản lý phòng đấu giá, cơ chế đặt giá (Bid), mua ngay (Buy Now), và đặc biệt là bộ đếm ngược (Countdown Timer) thông minh giúp đồng bộ trạng thái giữa tất cả người tham gia.
- **Về mặt quản lý dữ liệu**: Sử dụng Entity Framework Core kết hợp với mô hình lưu trữ linh hoạt (In-Memory cho demo và Database cho thực tế), giúp việc truy xuất và quản lý thông tin người dùng, vật phẩm một cách hiệu quả.
- **Về mặt giao diện**: Thiết kế giao diện Windows Forms trực quan, dễ sử dụng, tích hợp cơ chế xử lý đa luồng giúp ứng dụng không bị treo (Not Responding) khi nhận dữ liệu lớn từ mạng.

### 4.1.2. Ưu điểm của hệ thống
- Tốc độ phản hồi cực nhanh, độ trễ thấp (Latency < 50ms trong mạng nội bộ).
- Giao thức truyền tin tự định nghĩa (Custom Protocol) gọn nhẹ, dễ dàng mở rộng thêm các tính năng mới.
- Khả năng xử lý đồng thời nhiều Client nhờ cơ chế Multi-threading và Task-based Asynchronous Pattern.

### 4.1.3. Những hạn chế còn tồn tại
- **Tính bảo mật**: Dữ liệu truyền tải qua Socket hiện tại là văn bản thuần (Plain Text), chưa được mã hóa nên có nguy cơ bị đánh chặn.
- **Giao diện**: Tuy đáp ứng đủ tính năng nhưng giao diện WinForms còn mang tính chất truyền thống, chưa thực sự hiện đại và bắt mắt.
- **Khả năng mở rộng**: Hệ thống hiện tại phù hợp cho quy mô phòng đấu giá vừa và nhỏ; với số lượng người dùng lên đến hàng triệu, cần nâng cấp lên kiến trúc phân tán hoặc sử dụng WebSockets/gRPC.

## 4.2. Hướng phát triển tương lai

Để hoàn thiện hệ thống và đưa vào ứng dụng thực tiễn rộng rãi hơn, nhóm phát triển đề xuất các hướng cải tiến sau:

1.  **Nâng cao tính bảo mật**: Triển khai giao thức TLS/SSL trên nền Socket để mã hóa toàn bộ luồng dữ liệu truyền đi, đồng thời áp dụng các cơ chế xác thực mạnh mẽ hơn như JWT hoặc OAuth2.
2.  **Đa dạng hóa nền tảng**: Phát triển phiên bản Web sử dụng ASP.NET Core SignalR và phiên bản Mobile (Android/iOS) để người dùng có thể tham gia đấu giá mọi lúc, mọi nơi.
3.  **Tích hợp thanh toán**: Kết nối với các cổng thanh toán trực tuyến (Momo, VNPay, PayPal) để tự động hóa quá trình đặt cọc và thanh toán sau khi thắng đấu giá.
4.  **Hệ thống thông báo**: Tích hợp thông báo đẩy (Push Notification) qua Email hoặc SMS để nhắc nhở người dùng về các phiên đấu giá sắp diễn ra hoặc vật phẩm họ đang quan tâm.
5.  **Ứng dụng AI**: Sử dụng trí tuệ nhân tạo để phân tích hành vi người dùng, gợi ý các sản phẩm đấu giá phù hợp và phát hiện các hành vi đẩy giá ảo (shill bidding).

---

# TÀI LIỆU THAM KHẢO

1.  **Microsoft Learn**: *Network Programming in .NET* – [https://learn.microsoft.com/en-us/dotnet/framework/network-programming/](https://learn.microsoft.com/en-us/dotnet/framework/network-programming/)
2.  **Microsoft Learn**: *Asynchronous programming with async and await* – [https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
3.  **Entity Framework Core Documentation**: *In-Memory Database Provider* – [https://learn.microsoft.com/en-us/ef/core/providers/in-memory/](https://learn.microsoft.com/en-us/ef/core/providers/in-memory/)
4.  **Mark J. Price (2021)**: *C# 10 and .NET 6 – Modern Cross-Platform Development*, 6th Edition, Packt Publishing.
5.  **Andrew Troelsen & Philip Japikse (2021)**: *Pro C# 10 with .NET 6: Foundational Principles and Practices in Programming*, 11th Edition, Apress.
6.  **Giáo trình Lập trình mạng**: *Học viện Công nghệ Bưu chính Viễn thông*, NXB Bưu điện.
7.  **RFC 793**: *Transmission Control Protocol (TCP) Specification* – [https://datatracker.ietf.org/doc/html/rfc793](https://datatracker.ietf.org/doc/html/rfc793)
