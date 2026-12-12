# Nhật ký lỗi và cảnh báo 3egis · Giai đoạn 1

Mốc ghi nhận ngày 10/12/2026: `test/demo`, commit `b0e892d`, máy Windows. Khang phụ trách tiếp nhận các vấn đề về cấu hình và tích hợp.

## BUG-001 · Git theo dõi tệp SQLite cục bộ

| Mục | Nội dung |
|---|---|
| Mức độ và trạng thái | Trung bình · Mở. |
| Môi trường | Bản khung, SQLite theo cấu hình mặc định. |
| Cách đối chiếu | Từ gốc repository, chạy `git ls-files -- src/Nhom03.OtpWeb/app.db` để xác nhận Git theo dõi tệp. |
| Kết quả thực tế | Git liệt kê tệp. Toàn quan sát tệp thay đổi sau khi chạy `dotnet ef database update` với cấu hình mặc định và đã khôi phục thay đổi trước lần rà soát. |
| Kết quả mong đợi | Nhóm có thể dựng SQLite cục bộ từ migration mà không tạo thay đổi trên tệp DB được Git theo dõi. |
| Ảnh hưởng | Cây làm việc có thể phát sinh chênh lệch nhị phân sau khi chạy lệnh thiết lập và tệp có thể bị đưa vào commit ngoài ý muốn. |
| Bàn giao Khang | Thống nhất việc bỏ theo dõi `app.db`, cấu hình `.gitignore` và xác minh lại từ bản clone sạch sau khi thay đổi được tích hợp. Trong giai đoạn này dùng SQLite riêng theo [hướng dẫn](SETUP_VERIFICATION.md#dựng-và-chạy-với-sqlite-riêng). Ca liên quan `MT-05` và `MT-07`. |

## BUG-002 · Cảnh báo không xác định được cổng HTTPS

| Mục | Nội dung |
|---|---|
| Mức độ và trạng thái | Thấp · Mở. |
| Môi trường | Bản khung, profile `http`, `Development`. |
| Cách đối chiếu | Khởi động profile `http`, mở địa chỉ từ `Now listening on` rồi xem log. |
| Kết quả thực tế | Toàn quan sát thông báo `Failed to determine the https port for redirect`. Trang chủ vẫn hiển thị qua HTTP localhost. |
| Kết quả mong đợi | Profile demo được nhóm xác nhận và khởi chạy không phát sinh cảnh báo chuyển hướng ngoài dự kiến. |
| Đối chiếu cấu hình | Profile `http` chỉ khai báo địa chỉ HTTP, còn pipeline bật `UseHttpsRedirection()`. |
| Bàn giao Khang | Xác nhận profile dùng khi demo và cách xử lý cảnh báo trong cấu hình chung. Ca liên quan `MT-06`. |

## WARN-001 · EF CLI và EF Runtime lệch phiên bản

| Mục | Nội dung |
|---|---|
| Mức độ và trạng thái | Thấp · Cảnh báo mở. |
| Môi trường | Bản khung, .NET SDK `10.0.301`, EF CLI cục bộ theo manifest. |
| Cách đối chiếu | Sau restore, chạy từ gốc repository: `dotnet tool list --local` và `dotnet list ./src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj package --include-transitive --no-restore`. Xem cảnh báo khi chạy migration trên SQLite riêng. |
| Kết quả thực tế | `dotnet-ef` là `10.0.8`, còn `Microsoft.EntityFrameworkCore` được phân giải ở `10.0.16`. CLI báo phiên bản công cụ cũ hơn runtime. Migration đã chạy thành công. |
| Kết quả mong đợi | Các phiên bản được Khang xác nhận cho bản tích hợp và lệnh migration hoạt động trên cả hai máy. |
| Bàn giao Khang | Rà soát manifest và chuỗi phụ thuộc EF để thống nhất phiên bản cho nhóm. Ca liên quan `MT-04` và `MT-05`. |

## Cập nhật giai đoạn 2 · ddb6e8c · 12/12/2026

| Mã | Mức độ và tình trạng | Quan sát hoặc điểm đối chiếu | Đề xuất |
|---|---|---|---|
| BUG-001 | Trung bình · Đã xử lý tại SHA thử. | Commit `8aa88a2` bỏ theo dõi SQLite cục bộ. `app.db` có trong `3163bf7`. Tại `ddb6e8c`, cả `main` và `test/demo` hiện đã bỏ theo dõi và có quy tắc ignore. | Tiếp tục dùng SQLite riêng khi chạy thử. |
| BUG-002 | Thấp · Đối chiếu qua HTTPS trong môi trường thử. | Profile `https` được Khang bổ sung vào hướng dẫn. Khi dùng HTTPS loopback với cổng được khai báo, HTTP chuyển hướng 307 và trang chủ HTTPS trả 200. | Khi dựng trên máy thứ hai, xác nhận cấu hình chứng chỉ và URL từ log. |
| WARN-001 | Thấp · Tái ghi nhận. | Chạy migration trên SQLite riêng thấy EF CLI `10.0.8` cũ hơn EF Runtime `10.0.16`. Migration áp dụng thành công và lần sau báo đã cập nhật. | Khang thống nhất phiên bản ở đợt bảo trì. |
| BUG-003 | Cao đối với nghiệm thu · Thiếu chức năng. | Rà danh sách controller, Razor view và navbar tại `ddb6e8c`. Navbar dẫn vào quản lý Identity, còn trang cá nhân riêng 3egis chưa có. `TC-13`, `TC-14`, `TC-16` chờ đúng trang đích. | Lực cung cấp trang cá nhân và kết hợp kiểm tra quyền sau OTP với Khang. |
| RISK-001 | Trung bình · Phát hiện tĩnh. | `Controllers/AccountController.cs:120–143` trả lại form khi OTP sai, đoạn xác minh chưa cập nhật bộ đếm hoặc khóa tạm. Kiểm tra mật khẩu có chính sách lockout riêng trong `Areas/Identity/Pages/Account/Login.cshtml.cs:31–36`. | Chốt giới hạn OTP và quy tắc xử lý khi tài khoản bị khóa trong trạng thái chờ. |
| RISK-002 | Trung bình · Phát hiện tĩnh. | `Services/InMemoryTotpReplayGuard.cs:5–20` giữ lịch sử dùng mã trong RAM. Lịch sử này phụ thuộc vòng đời tiến trình. | Xác nhận tiêu chí chống dùng lại qua khởi động lại. Dùng kho bền vững với cập nhật nguyên tử nếu đây là yêu cầu. |
| RISK-003 | Cao · Phát hiện tĩnh. | `Controllers/AccountController.cs:30–63` lấy khóa từ Identity và đưa vào HTML khi render trang thiết lập. Luồng đã đăng nhập vẫn đi qua route thiết lập. Trang gồm QR và khóa nhập tay, chưa thấy yêu cầu xác thực lại trong action. | Giới hạn hiện khóa vào luồng đăng ký thiết bị có kiểm soát. Xác thực lại khi thay hoặc cấp lại khóa. Giữ khóa, QR và OTP ra khỏi log, URL điều hướng và ảnh minh chứng. |
| RISK-004 | Thấp · Phát hiện tĩnh. | `Services/AuthenticatorEnrollment.cs:54–64` tính lại bước 30 giây từ đồng hồ trong bộ lọc, sau khi action đã xác minh mã. Hai phép đọc thời gian có thể nằm ở hai phía của ranh giới. | Chuyển bước đã xác minh từ action sang bộ lọc, để cấp phiên và đánh dấu mã dựa trên cùng một bước. |
