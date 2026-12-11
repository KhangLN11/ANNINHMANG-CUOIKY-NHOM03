# 3egis · Nhóm 03

Đồ án An ninh mạng, Đề tài 08 — Website đăng nhập bằng mật khẩu và mã xác thực theo thời gian (TOTP).

Tên **3egis** dùng số **3** thay cho chữ **A** trong *Aegis*, gợi hình ảnh tấm khiên bảo vệ và thể hiện số nhóm.

## Trạng thái hiện tại

Khung ứng dụng ASP.NET Core MVC trên .NET 10 đã chạy cục bộ. Dự án dùng ASP.NET Core Identity để quản lý tài khoản và EF Core để làm việc với SQLite. Luồng OTP và giao diện 3egis sẽ được tích hợp ở các PR tiếp theo.

## Cách chạy cục bộ

Cài .NET 10 SDK và mở terminal tại thư mục gốc của repo. Các lệnh sau dùng được trong Git Bash và PowerShell.

```bash
dotnet tool restore
dotnet dev-certs https --trust
dotnet ef database update --project ./src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj
dotnet run --project ./src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj --launch-profile https
```

Nếu Windows hỏi có tin cậy chứng chỉ phát triển HTTPS hay không, chọn **Yes**. Khi terminal báo `Now listening on`, mở **https://localhost:7173**. Dùng địa chỉ HTTPS khi kiểm tra đăng nhập và OTP vì cookie phiên chờ yêu cầu kết nối bảo mật.

EF Core dựng hoặc cập nhật SQLite từ migration. Mỗi máy dùng một tệp `app.db` cục bộ. Nhấn `Ctrl+C` để dừng ứng dụng.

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
