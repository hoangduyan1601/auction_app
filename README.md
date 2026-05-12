# 🔨 Hệ thống Đấu giá Trực tiếp (Live Auction System)

Dự án cuối kỳ môn **Lập trình mạng** - Khoa Công nghệ Thông tin - Khóa 13 (DCCNTT13.10.20).

## 📝 Giới thiệu dự án
Hệ thống đấu giá trực tiếp (Live Auction) được xây dựng trên mô hình **Client-Server** sử dụng giao thức **TCP Sockets** thuần, cho phép người dùng tham gia đấu giá các vật phẩm theo thời gian thực với cơ chế hàng đợi (Queue) và bộ đếm ngược động (Dynamic Timer).

## 🚀 Công nghệ sử dụng
Hệ thống được xây dựng với các công nghệ lõi sau:
* **Ngôn ngữ:** C# (.NET).
* **Giao diện (Client):** Windows Forms Application (WinForms).
* **Máy chủ (Server):** Console Application xử lý đa luồng (Multi-threading).
* **Giao thức mạng:** Raw TCP Sockets (`System.Net.Sockets`).
* **Cơ sở dữ liệu:** PostgreSQL.
* **ORM:** Entity Framework Core (Code-First).
* **Thư viện:** `Npgsql.EntityFrameworkCore.PostgreSQL`.
* **Hình ảnh:** Tích hợp Cloudinary API để lưu trữ URL hình ảnh vật phẩm.

## 🏗️ Kiến trúc hệ thống
Hệ thống bao gồm các thành phần chính:
1. **AuctionServer:** Đóng vai trò trung tâm, quản lý kết nối Socket, điều phối hàng đợi vật phẩm, xử lý logic đấu giá và phát sóng (Broadcast) dữ liệu.
2. **AuctionClient:** Giao diện người dùng cung cấp các chức năng đăng ký, tạo phòng, tham gia đấu giá và cập nhật dữ liệu thời gian thực thông qua `Control.Invoke`.
3. **Database:** Lưu trữ bền vững thông tin người dùng, phòng đấu giá, vật phẩm và lịch sử đặt giá.

## 📊 Thiết kế Cơ sở dữ liệu (Schema)
Cơ sở dữ liệu được thiết kế gồm 4 bảng chính:
* **Users:** Lưu trữ thông tin định danh và thông tin liên hệ (SĐT, Họ tên).
* **Rooms:** Quản lý các phòng đấu giá và thời gian bắt đầu.
* **Items:** Quản lý vật phẩm, giá khởi điểm, giá mua ngay và hàng đợi trong phòng.
* **Bids:** Lưu vết lịch sử đặt giá với độ chính xác mili-giây.

## 🎮 Các tính năng chính (Use Cases)
* **Quản lý tài khoản:** Đăng ký, Đăng nhập và xác thực qua Socket.
* **Vai trò kép:** Người dùng có thể vừa là người bán (tạo phòng, đăng hàng) vừa là người mua (đấu giá).
* **Đấu giá Real-time:** Cơ chế đặt giá cạnh tranh (bước giá tối thiểu 100.000đ).
* **Hàng đợi vật phẩm:** Các mặt hàng được bán tuần tự trong phòng theo thứ tự ưu tiên.
* **Mua ngay (Buy It Now):** Cho phép chốt đơn lập tức với giá định sẵn.
* **Chốt phiên tự động:** Hệ thống cảnh báo 3 lần trước khi xác định người thắng cuộc bằng bộ đếm ngược động (3 phút + 30s x 3).

## 📂 Trạng thái dự án
* [x] Phân tích yêu cầu và Actor/Use Cases.
* [x] Thiết kế kiến trúc hệ thống và Database Schema.
* [x] Phác thảo giao diện UI/UX (Draw.io).
* [ ] Khởi tạo Project và cấu hình Entity Framework Core.
* [ ] Xây dựng bộ giao thức truyền tin (Protocol).
* [ ] Triển khai Logic TCP Server & Client.

---
*Dự án đang trong giai đoạn triển khai mã nguồn.*