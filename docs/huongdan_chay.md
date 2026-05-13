# HƯỚNG DẪN CHẠY HỆ THỐNG ĐẤU GIÁ TRỰC TIẾP (LIVE AUCTION)

Tài liệu này hướng dẫn bạn cách thiết lập môi trường và khởi chạy dự án bao gồm Server (PostgreSQL) và Client (WinForms).

## 1. Yêu cầu hệ thống
- **.NET SDK 10.0** (hoặc mới nhất).
- **PostgreSQL** (đã cài đặt và đang chạy).
- **Visual Studio 2022** (khuyên dùng để quản lý giao diện WinForms).

## 2. Thiết lập Cơ sở dữ liệu (PostgreSQL)
Mặc định, dự án sử dụng thông tin kết nối sau (trong file `AppDbContext.cs`):
- **Host:** `localhost`
- **Database:** `auction_db`
- **User:** `postgres`
- **Password:** `postgres`

**Các bước thực hiện:**
1. Mở công cụ quản lý DB (như pgAdmin 4 hoặc DBeaver).
2. Tạo một database mới tên là `auction_db`.
3. (Tùy chọn) Nếu bạn dùng Username/Password khác, hãy mở file `DauGiaApp/Models/AppDbContext.cs` và sửa lại dòng:
   ```csharp
   public static string ConnectionString { get; set; } = "Host=localhost;Database=auction_db;Username=postgres;Password=postgres";
   ```

## 3. Khởi chạy Server
Server cần được chạy trước để khởi tạo Database và chờ kết nối từ Client.

1. Mở Terminal/PowerShell tại thư mục gốc dự án.
2. Di chuyển vào thư mục Server: `cd DauGiaApp`
3. Chạy lệnh: `dotnet run`
4. **Lưu ý:** Trong lần chạy đầu tiên, Server sẽ tự động tạo các bảng và nạp dữ liệu mẫu (Seed Data). Bạn sẽ thấy thông báo:
   - `Checking database connection and creating if not exists...`
   - `=== LIVE AUCTION SERVER IS STARTING ON PORT 8888 ===`

## 4. Khởi chạy Client
Bạn có thể mở nhiều Client cùng lúc để giả lập nhiều người đấu giá.

1. Mở một Terminal mới tại thư mục gốc.
2. Di chuyển vào thư mục Client: `cd AuctionClient`
3. Chạy lệnh: `dotnet run`
4. Giao diện Đăng nhập sẽ hiện ra. Bạn có thể dùng tài khoản mẫu:
   - **User 1:** `admin` / `123`
   - **User 2:** `user1` / `123`

## 5. Các bước Test quy trình đấu giá
Để thấy được tính năng thời gian thực, hãy thực hiện theo thứ tự sau:

1. **Client A (Người tạo phòng):**
   - Đăng nhập -> Chọn "Tạo phòng đấu giá mới".
   - Nhập tên phòng và thời gian bắt đầu (để mặc định là thời gian hiện tại).
   - Thêm ít nhất 1-2 vật phẩm vào hàng đợi -> Nhấn "XONG".
2. **Client B (Người tham gia):**
   - Nhấn "Làm mới" trên Dashboard để thấy phòng vừa tạo.
   - Nhấn "Tham gia Phòng".
3. **Tiến trình đấu giá:**
   - Khi đến giờ, vật phẩm đầu tiên sẽ tự động "Lên sàn".
   - Client B nhập giá (phải cao hơn giá hiện tại ít nhất 100k) và nhấn "ĐẶT GIÁ".
   - Client A sẽ thấy thông báo giá mới ngay lập tức.
   - Sau 3 phút (hoặc khi nhấn Mua ngay), hệ thống sẽ chốt người thắng và chuyển sang vật phẩm tiếp theo.

## 6. Chạy Kiểm thử (Testing)
Để đảm bảo mọi thứ ổn định, bạn có thể chạy bộ test tự động:
```bash
dotnet test AuctionTests/AuctionTests.csproj
```
Bộ test này sử dụng Database trong bộ nhớ (In-Memory) nên sẽ không ảnh hưởng đến dữ liệu thật trong PostgreSQL của bạn.
