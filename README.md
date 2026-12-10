# 3egis · Nhóm 03

Đồ án An ninh mạng, Đề tài 08 — Website đăng nhập bằng mật khẩu và mã xác thực theo thời gian (TOTP).

Tên **3egis** dùng số **3** thay cho chữ **A** trong *Aegis*, gợi hình ảnh tấm khiên bảo vệ và thể hiện số nhóm.

## Trạng thái hiện tại

Khung ứng dụng ASP.NET Core MVC trên .NET 10 đã chạy cục bộ. Dự án dùng ASP.NET Core Identity để quản lý tài khoản và EF Core để làm việc với SQLite. Luồng OTP và giao diện 3egis sẽ được tích hợp ở các PR tiếp theo.

## Cách chạy cục bộ

Cài .NET 10 SDK và mở terminal ở thư mục gốc của repo.

Dùng [hướng dẫn chạy với SQLite riêng](docs/SETUP_VERIFICATION.md#dựng-và-chạy-với-sqlite-riêng) khi kiểm thử trên máy hiện tại hoặc sau khi [clone sạch trên máy khác](docs/SETUP_VERIFICATION.md#clone-sạch-và-chạy-trên-máy-khác). Tại bản khung `b0e892d`, Git đang theo dõi `app.db` và lệnh cập nhật migration với cấu hình mặc định có thể làm tệp thay đổi.

Các lệnh dưới đây dùng cấu hình mặc định của bản khung.

```powershell
$project = "./src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj"
dotnet restore $project
dotnet build $project --no-restore
dotnet tool restore
dotnet ef database update --project $project
dotnet run --project $project
```

Mở địa chỉ xuất hiện ở dòng `Now listening on` để kiểm tra trang chủ. Nhấn `Ctrl+C` để dừng ứng dụng.

Migration của Identity được lưu trong mã nguồn để mỗi thành viên dựng SQLite trên máy mình. Tệp `app.db` dùng cục bộ.

Xem [ma trận kiểm thử](docs/TEST_CASES.md) để tra kết quả đã quan sát và các ca đang chờ tích hợp.

## Phân công

| Thành viên | Nhánh | Phần việc |
|---|---|---|
| Khang | `infra/khung-du-lieu` | Khung MVC, Identity, SQLite và tích hợp PR |
| Nam | `feat/tai-khoan` | Đăng ký, kiểm tra mật khẩu và trạng thái chờ OTP |
| Gia | `feat/totp` | Liên kết Authenticator và xác minh TOTP |
| Lực | `feat/giao-dien` | Giao diện Razor, trang cá nhân và đăng xuất |
| Toàn | `test/demo` | Kiểm thử đầu cuối, chạy lại trên máy khác và thu minh chứng |

## Thứ tự tích hợp

Khung dự án → mật khẩu → OTP → giao diện → kiểm thử đầu cuối.

Trong luồng mục tiêu sau tích hợp, khi mật khẩu đúng, ứng dụng tạo trạng thái chờ có thời hạn. Trang cá nhân chỉ mở sau khi máy chủ xác minh OTP thành công.
