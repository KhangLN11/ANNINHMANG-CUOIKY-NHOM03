# 3egis · Nhóm 03

Đồ án An ninh mạng, Đề tài 08 — Website đăng nhập bằng mật khẩu và mã xác thực theo thời gian (TOTP).

Tên **3egis** dùng số **3** thay cho chữ **A** trong *Aegis*, gợi hình ảnh tấm khiên bảo vệ và thể hiện số nhóm.

## Trạng thái hiện tại

Khung ứng dụng ASP.NET Core MVC trên .NET 10 đã chạy cục bộ. Dự án dùng ASP.NET Core Identity để quản lý tài khoản và EF Core để làm việc với SQLite. Luồng OTP và giao diện 3egis sẽ được tích hợp ở các PR tiếp theo.

## Cách chạy cục bộ

Cài .NET 10 SDK. Mở terminal ở thư mục gốc của repo rồi chạy:

```powershell
$project = "./src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj"
dotnet tool restore
dotnet ef database update --project $project
dotnet run --project $project
```

Mở địa chỉ xuất hiện ở dòng `Now listening on` để kiểm tra trang chủ. Nhấn `Ctrl+C` để dừng ứng dụng.

Migration của Identity được lưu trong mã nguồn để mỗi thành viên dựng SQLite trên máy mình. Tệp `app.db` dùng cục bộ.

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

Sau khi mật khẩu đúng, ứng dụng tạo trạng thái chờ có thời hạn. Trang cá nhân chỉ mở sau khi máy chủ xác minh OTP thành công.