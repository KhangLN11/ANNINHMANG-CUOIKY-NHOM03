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
