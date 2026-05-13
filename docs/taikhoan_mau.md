# DANH SÁCH TÀI KHOẢN MẪU (DÙNG ĐỂ DEMO)

Dưới đây là danh sách các tài khoản đã được nạp sẵn vào hệ thống khi khởi động Server. Tất cả tài khoản đều có mật khẩu mặc định là `123`.

| STT | Username | Mật khẩu | Họ và tên | Số điện thoại | Vai trò |
|:---:|:---|:---:|:---|:---|:---|
| 1 | **admin** | 123 | Quản trị viên Hệ thống | 0123456789 | Admin/Seller |
| 2 | **user1** | 123 | Phạm Minh Tuấn | 0912333444 | Khách hàng |
| 3 | **user2** | 123 | Hoàng Mỹ Linh | 0915556667 | Khách hàng |
| 4 | **customer** | 123 | Khách Hàng VIP | 0988888999 | Khách hàng |
| 5 | **khach1** | 123 | Nguyễn Hoàng Nam | 0901112223 | Khách hàng |
| 6 | **khach2** | 123 | Trần Thị Lan | 0904445556 | Khách hàng |
| 7 | **khach3** | 123 | Lê Văn Cường | 0907778889 | Khách hàng |

---
**Ghi chú:**
- Bạn có thể mở nhiều cửa sổ `AuctionClient` và đăng nhập bằng các tài khoản khác nhau để giả lập việc đấu giá giữa nhiều người.
- Nếu bạn chạy ở chế độ **PostgreSQL**, các tài khoản này chỉ được tạo nếu cơ sở dữ liệu trống.
- Nếu chạy ở chế độ **In-Memory**, các tài khoản này sẽ được tạo mới mỗi khi khởi động lại Server.
