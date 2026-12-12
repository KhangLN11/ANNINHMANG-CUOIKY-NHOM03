# Danh mục ảnh minh chứng 3egis · Giai đoạn 1

Danh mục dưới đây ghi các ảnh dự kiến theo [ma trận kiểm thử](../TEST_CASES.md). Tính đến 10/12/2026, chưa có ảnh đính kèm. Các quan sát môi trường hiện có được ghi bằng văn bản trong [kết quả thiết lập](../SETUP_VERIFICATION.md).

## Ảnh dự kiến

| Mã minh chứng | Nội dung cần chụp khi chạy |
|---|---|
| EV-MT-01 | Terminal hiển thị phiên bản Git, .NET SDK, nhánh và SHA. |
| EV-MT-02 | Kết quả restore gói của project. |
| EV-MT-03 | Kết quả build `net10.0`, số lỗi và cảnh báo. |
| EV-MT-04 | Restore công cụ và phiên bản `dotnet-ef` từ danh sách công cụ cục bộ. |
| EV-MT-05 | Kết quả áp dụng migration trên SQLite thử và thông báo đã cập nhật ở lần sau. |
| EV-MT-06 | Dòng `Now listening on` và trang chủ MVC thực tế trên máy chính. |
| EV-MT-07 | Terminal và trang chủ trên máy thứ hai, cùng SHA và URL của lần chạy. |
| EV-TC-01 | Phản hồi đăng ký hợp lệ hoặc kết quả xác nhận tài khoản. |
| EV-TC-02 | Phản hồi từ chối định danh đăng ký trùng. |
| EV-TC-03 | Phản hồi kiểm tra mật khẩu không hợp lệ. |
| EV-TC-04 | Phản hồi đăng nhập sai mật khẩu. |
| EV-TC-05 | Màn hình chờ OTP trước khi nhập mã. |
| EV-TC-06 | Trạng thái liên kết thành công sau khi QR và khóa đã được ẩn. |
| EV-TC-07 | Dấu hiệu hoàn tất xác minh OTP, đã che dữ liệu tài khoản. |
| EV-TC-08 | Phản hồi khi OTP sai, đã che giá trị nhập. |
| EV-TC-09 | Phản hồi với mã hết hạn và ghi chú chứng minh phiên chờ còn hiệu lực. |
| EV-TC-10 | Phản hồi với mã đã dùng và ghi chú cửa sổ TOTP còn hiệu lực. |
| EV-TC-11 | Phản hồi của cả hai biến thể sai định dạng và để trống. |
| EV-TC-12 | Phản hồi khi phiên chờ hết hạn và ghi chú về hiệu lực của mã mới. |
| EV-TC-13 | Kết quả mở trang cá nhân trước khi xác minh OTP. |
| EV-TC-14 | Trang cá nhân sau OTP đúng với dữ liệu nhận dạng đã che. |
| EV-TC-15 | Trạng thái giao diện sau khi đăng xuất. |
| EV-TC-16 | Kết quả tải lại trang cá nhân bằng yêu cầu mới sau đăng xuất. |
| EV-TC-17 | Kết quả đăng nhập và truy cập trang cá nhân trước và sau khi khởi động lại với cùng SQLite thử. |

## Lưu và rà ảnh

1. Chụp từ lần chạy thực tế. Ghi mã ca, SHA, máy, thời điểm và múi giờ. Với các ca thời gian, ghi mốc hoặc độ lệch so với ngưỡng đã xác nhận.
2. Cắt hoặc che hoàn toàn mật khẩu, mã OTP, QR, khóa TOTP, cookie, token và dữ liệu nhận dạng trước khi đưa tệp vào Git. Mở lại ảnh đã xuất để kiểm tra cả vùng terminal, thanh địa chỉ và thông báo trên màn hình.
3. Đặt tên theo mẫu `<ma-minh-chung>-<YYYYMMDD>-<sha-ngan>-<so-thu-tu>.png`. Thêm liên kết tương đối đến ảnh đã kiểm tra ở hàng tương ứng và cập nhật cột minh chứng của ca. Giữ trạng thái ảnh là chưa có cho các mục chưa thu được.

## Giai đoạn 2 · Minh chứng lần chạy ddb6e8c

Ngày 12/12/2026, trên Windows, cùng một máy và một bản clone sạch của `ddb6e8c`. Minh chứng hiện có là bản tóm tắt kết quả CLI và HTTP quan sát trực tiếp. Các dòng dưới đây chỉ ghi mã ca, mốc và kết quả.

| Mã | Ca hoặc kiểm tra liên quan | Nội dung đã ghi nhận |
|---|---|---|
| EV2-01 | MT-01, MT-07 | SHA bản clone cục bộ khớp `main` trên GitHub. Git `2.54.0.windows.1`, SDK `10.0.301`. Clone sạch đã chạy trên máy hiện tại, máy thứ hai chưa chạy. |
| EV2-02 | MT-02–MT-05, WARN-001 | Restore và build thành công, build 0 lỗi và 0 cảnh báo. EF CLI `10.0.8` áp dụng `00000000000000_CreateIdentitySchema`. Lần chạy thứ hai báo `The database is already up to date`. Có cảnh báo lệch phiên bản EF. |
| EV2-03 | MT-06, BUG-002 | Kestrel trả trang chủ HTTP 200 qua `https://127.0.0.1:7443`. HTTP ở cổng thử trả 307 sang HTTPS. |
| EV2-04 | TC-01–TC-05 | Quan sát chuyển về Login sau đăng ký, lỗi trùng, mật khẩu bị từ chối, và luồng đúng mật khẩu tới SetupAuthenticator hoặc VerifyOtp. Cookie ứng dụng chưa được cấp ở hai bước chờ. |
| EV2-05 | TC-06, bảo vệ POST | Trang thiết lập có ảnh PNG. Xác nhận bằng Authenticator phần mềm mở trang báo đã liên kết. Bốn POST thiếu token biểu mẫu nhận HTTP 400. Chưa có ảnh từ điện thoại thật. |
| EV2-06 | TC-07–TC-11 | Chấp nhận OTP hiện tại. Từ chối OTP sai, quá bước 30 giây, đã dùng trong cùng tiến trình, sai định dạng và để trống. |
| EV2-07 | TC-12 | VerifyOtp trả HTTP 200 ở khoảng +150 giây và chuyển về Login ở +305 giây. Cookie ứng dụng chưa được cấp. |
| EV2-08 | TC-13–TC-16 | Identity Manage yêu cầu Login trước OTP, trả 200 sau OTP đúng và yêu cầu Login lại sau Logout. Trang cá nhân 3egis còn chờ tích hợp. |
| EV2-09 | TC-17 | Sau khi dừng và chạy tiến trình mới với cùng SQLite, tài khoản cũ xác minh OTP mới thành công. Identity Manage trả HTTP 200. |

Danh mục ảnh vẫn chờ ảnh xác nhận liên kết bằng Authenticator trên điện thoại thật và minh chứng của máy thứ hai. Khi chụp, giữ QR, khóa nhập tay và giá trị ô OTP ra khỏi ảnh. [Hướng dẫn thu minh chứng](../SETUP_VERIFICATION.md#thao-tác-còn-lại-với-authenticator-thật)
