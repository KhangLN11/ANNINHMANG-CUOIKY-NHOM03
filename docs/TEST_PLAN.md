# Kế hoạch kiểm thử 3egis · Giai đoạn 1

Phụ trách kiểm thử và minh chứng: Võ Khải Toàn. Mốc rà soát ngày 10/12/2026: nhánh `test/demo`, commit `b0e892d`.

## Mục tiêu và phạm vi

- Xác nhận có thể khôi phục gói, biên dịch, chạy migration SQLite và mở trang chủ của bản khung ASP.NET Core MVC trên .NET 10.
- Sau tích hợp, kiểm tra hành trình từ đăng ký qua mật khẩu, liên kết Authenticator, xác minh TOTP, truy cập trang cá nhân và đăng xuất.
- Kiểm tra các tình huống sai hoặc hết hiệu lực ở từng bước, dữ liệu tài khoản sau khi chạy lại ứng dụng và khả năng dựng dự án từ bản clone sạch trên máy khác.
- Phạm vi thực hiện là kiểm thử thủ công trên môi trường cục bộ với tài khoản thử riêng và SQLite dành cho kiểm thử. Các kết quả của Identity UI mặc định chỉ có giá trị với bản khung. Đánh giá triển khai công khai, tải và hiệu năng nằm ngoài đợt này.

## Cách thực hiện và ghi kết quả

1. Ghi nhánh, SHA, máy, SDK, trình duyệt, profile khởi chạy và URL từ dòng `Now listening on`. Lưu mốc giờ kiểm thử cùng múi giờ khi kiểm tra OTP. Dùng phiên trình duyệt mới cho ca cần bắt đầu ở trạng thái chưa đăng nhập.
2. Chạy các ca môi trường theo [hướng dẫn thiết lập](SETUP_VERIFICATION.md) và các ca tích hợp theo [ma trận kiểm thử](TEST_CASES.md). Đối chiếu thêm trạng thái phiên và khả năng tải trang cá nhân trong các ca xác thực.
3. Ghi kết quả thực tế ngay sau mỗi ca, rồi gắn mã minh chứng nếu đã thu được. Khi có sai lệch, lập báo cáo lỗi kèm mã ca và SHA. Khi bản tích hợp thay đổi, thêm kết quả theo SHA mới để giữ lịch sử lần chạy trước.
4. Thu minh chứng theo [danh mục](evidence/README.md). Chỉ dùng nội dung đã che thông tin nhạy cảm.

| Trạng thái | Khi sử dụng |
|---|---|
| `PASS` | Đã thực hiện và quan sát kết quả khớp mong đợi trên môi trường được ghi. |
| `FAIL` | Đã thực hiện và quan sát kết quả khác mong đợi. |
| `BLOCKED` | Thiếu bản tích hợp, điều kiện đầu, thông tin nghiệp vụ hoặc cách quan sát cần thiết. Ghi rõ điều kiện để chạy lại. |
| `NOT RUN` | Ca chưa được thực hiện và chưa ghi nhận trở ngại khiến ca không thể chạy, chẳng hạn lần thử trên máy thứ hai chưa bắt đầu. |

Ưu tiên `P0` dành cho chạy ứng dụng, hành trình đăng nhập chính và các điểm kiểm soát truy cập hoặc thời hạn. `P1` dành cho xác thực đầu vào, lưu dữ liệu và khả năng dựng lại trên máy khác.

## Thông tin cần bàn giao trước khi chạy chức năng

| Thành viên | Thông tin cần xác nhận |
|---|---|
| Khang | SHA bản tích hợp, thứ tự nhận PR, profile hoặc cấu hình dành cho demo, cách dùng SQLite trên máy thứ hai và hướng xử lý `BUG-001`, `BUG-002`, `WARN-001`. |
| Nam | Điểm vào đăng ký và đăng nhập, định danh dùng để phát hiện trùng, chính sách mật khẩu, cách xác nhận tài khoản và đối chiếu tài khoản được tạo, các trường nhập hoặc ViewModel đã tích hợp, thời hạn trạng thái chờ và thời điểm bắt đầu tính. |
| Gia | Điểm vào liên kết Authenticator và xác minh TOTP, định dạng OTP, chu kỳ và cửa sổ chấp nhận, quy tắc từ chối mã đã dùng, dữ liệu thử cho ca OTP sai và cách chuẩn bị ca thời hạn, mã dùng lại bằng luồng thử đã thống nhất. |
| Lực | Đường dẫn hoặc thao tác thực tế vào trang cá nhân, màn hình chờ, nút đăng xuất và phản hồi giao diện ở các nhánh thất bại. |

## Kế hoạch đầu cuối ngày 11/12/2026

| Thứ tự | Việc dự kiến | Điều kiện hoàn tất |
|---|---|---|
| 1. Nhận bản tích hợp | Khang cung cấp SHA. Nam, Gia và Lực xác nhận các mục bàn giao. Toàn kiểm tra đúng SHA, ghi cấu hình và chuẩn bị tài khoản thử, Authenticator, SQLite riêng. | Đủ thông tin để chạy các ca P0. Ghi `BLOCKED` theo mã ca nếu còn thiếu. |
| 2. Kiểm tra bản dựng | Chạy `MT-01` đến `MT-06` trên máy chính, rồi chạy `MT-07` trên máy thứ hai từ cùng SHA. | Trang chủ tải và kết quả của từng máy được ghi riêng. |
| 3. Chạy hành trình chính | Chạy đăng ký, đăng nhập bằng mật khẩu, liên kết QR ở vị trí do bản tích hợp quy định, OTP đúng, truy cập trang cá nhân và đăng xuất. Kiểm tra truy cập trước OTP và sau đăng xuất ngay trong hành trình. | Quan sát được ranh giới trước và sau mỗi bước xác thực. |
| 4. Chạy ca âm và lưu dữ liệu | Chạy phần còn lại của `TC-01`–`TC-17`, ưu tiên OTP sai, mã hết hạn, mã đã dùng và phiên chờ hết hạn. Khởi động lại với cùng SQLite thử để xác nhận dữ liệu. | Ghi kết quả từng ca, kèm điều kiện thời gian cho ba ca thời hạn và mã dùng lại. |
| 5. Chốt và diễn tập | Chạy lại ca lỗi đã được sửa trên SHA mới, rà ảnh và diễn tập theo [kịch bản demo](DEMO_SCRIPT.md). | Chạy demo tích hợp nếu các ca P0 đạt trên SHA dùng để demo. Nếu còn ca P0 chưa đạt hoặc bị chặn, dùng phương án trình bày phạm vi đã xác minh trong kịch bản. Ghi riêng kết quả máy thứ hai, ca chưa đạt và lỗi còn mở. |

## Phạm vi thực hiện giai đoạn 2 · 12/12/2026

- Bản sản phẩm là `origin/main@ddb6e8c`, gồm khung chạy HTTPS, đăng ký và mật khẩu của Nam, TOTP của Gia và phần nối luồng liên kết lần đầu. Nhánh ghi tài liệu vẫn là `test/demo`, đã được cập nhật lên cùng SHA trong phiên. Dựng sản phẩm từ bản clone cục bộ riêng, dùng SQLite mới ngoài repository.
- Kiểm thử HTTP qua HTTPS ở loopback với tài khoản sinh riêng cho lần chạy, biểu mẫu và cookie thật. Đối chiếu trạng thái tài khoản trong SQLite thử khi cần. Trang quản lý Identity được dùng để quan sát ranh giới của cookie đăng nhập. Trang cá nhân 3egis và các ca đòi hỏi trang đó chờ bản của Lực.
- Ghi riêng kết quả của Authenticator phần mềm và thao tác quét QR bằng điện thoại thật. Mốc TOTP là 30 giây, chỉ chấp nhận bước giờ máy chủ hiện tại. Mốc chờ đăng nhập là 5 phút tính từ lúc mật khẩu đúng. Ghi rõ bước thời gian và mốc hết hạn đã kiểm tra.
- Giai đoạn 2 chốt kết quả theo [báo cáo tổng hợp](TEST_REPORT.md). Ca điện thoại thật và máy thứ hai chỉ đổi trạng thái sau khi có quan sát. Demo dùng SHA đã xác minh và trình bày rõ các chức năng vẫn đang chờ tích hợp.
