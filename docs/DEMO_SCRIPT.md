# Kịch bản bảo vệ 3egis · Nhóm 03

Người phụ trách: Võ Khải Toàn. Thời lượng đề xuất: 5–7 phút sau khi bản tích hợp đạt các ca P0.

## Chuẩn bị

- Ghi SHA đã kiểm thử, chạy ứng dụng theo [hướng dẫn dùng SQLite riêng](SETUP_VERIFICATION.md#dựng-và-chạy-với-sqlite-riêng) và mở URL thực tế từ dòng `Now listening on`.
- Chuẩn bị trình duyệt ở phiên mới, một định danh thử chưa dùng, một tài khoản thử đã liên kết Authenticator và SQLite thử. Xác nhận đồng hồ máy chủ và thiết bị Authenticator đồng bộ.
- Xác nhận với Nam và Gia thời điểm xác nhận tài khoản, vị trí liên kết QR và cách tạo trạng thái chờ OTP trên bản tích hợp. Xác nhận với Lực cách mở trang cá nhân và đăng xuất.
- Tạm ngừng trình chiếu hoặc chia sẻ màn hình khi quét QR và nhập bí mật. Chỉ trình chiếu lại sau khi giao diện đã ẩn mật khẩu, QR, mã OTP và khóa TOTP.

## Trình diễn bản tích hợp

| Thời lượng | Thao tác | Lời trình bày hoặc dấu hiệu kiểm tra | Ca liên quan |
|---|---|---|---|
| 30 giây | Mở trang chủ và cho thấy SHA dùng cho demo. | « 3egis kiểm tra mật khẩu và mã xác thực theo thời gian trước khi mở trang cá nhân. » | `MT-06` |
| 60 giây | Đăng ký tài khoản thử mới. Thực hiện xác nhận tài khoản nếu luồng đã thống nhất yêu cầu. | Chỉ ra màn hình xác nhận hoặc trạng thái tài khoản quan sát được. | `TC-01` |
| 60 giây | Liên kết Authenticator ở bước được quy định trong bản tích hợp. Tạm dừng chia sẻ màn hình khi quét và xác nhận. | Cho thấy trạng thái đã liên kết sau khi giao diện đã ẩn QR và mã. Nếu quy trình đặt bước này sau mật khẩu, thực hiện tại bước tương ứng và chuyển sang tài khoản đã liên kết cho phần đăng nhập. | `TC-05`, `TC-06` |
| 75 giây | Đăng nhập với mật khẩu sai một lần. Sau đó dùng mật khẩu đúng của tài khoản đã liên kết. Khi đang chờ OTP, mở trang cá nhân đã xác nhận trong một thẻ cùng phiên. | Mật khẩu sai bị từ chối. Mật khẩu đúng mở bước chờ OTP, còn yêu cầu tải trang cá nhân bị chặn. | `TC-04`, `TC-05`, `TC-13` |
| 60 giây | Thử một mã OTP sai hợp lệ về định dạng, rồi nhập mã đúng còn hiệu lực. Nếu lần thử sai kết thúc phiên chờ theo chính sách đã chốt, tạo phiên chờ mới trước khi nhập mã đúng. Mở trang cá nhân. | Mã sai không mở trang cá nhân. Mã đúng hoàn tất xác thực và trang cá nhân hiển thị dữ liệu của tài khoản thử. | `TC-07`, `TC-08`, `TC-14` |
| 45 giây | Đăng xuất rồi tải lại trang cá nhân bằng một yêu cầu mới trong cùng trình duyệt. | Trang cá nhân bị chặn sau đăng xuất. | `TC-15`, `TC-16` |
| 30 giây | Mở kết quả thử đã ghi của các ca OTP hết hạn, OTP đã dùng và trạng thái chờ hết hạn nếu hội đồng hỏi hoặc còn thời gian. | Trình bày điều kiện thời gian của từng ca theo thông số đã được xác nhận. | `TC-09`, `TC-10`, `TC-12` |

## Phương án khi còn ca P0 chưa đạt

1. Hiển thị SHA của bản khung đang chạy bằng `git rev-parse --short HEAD`. Giới thiệu .NET 10, Identity và SQLite, rồi mở trang chủ từ dòng `Now listening on`.
2. Trình bày kết quả restore, build và migration đã quan sát ở `b0e892d`. Ghi rõ SHA, ca đã đạt, ca chưa đạt và ca còn bị chặn theo [ma trận](TEST_CASES.md).
3. Nếu demo gặp lỗi, ghi mã ca, SHA và kết quả thực tế. Chỉ trình chiếu ảnh đã có trong [danh mục minh chứng](evidence/README.md) với đúng SHA và trạng thái được ghi.

## Bản đang kiểm thử · ddb6e8c

1. Mở HTTPS trên máy tính. Đăng ký tài khoản thử, đăng nhập lần đầu và dừng chia sẻ màn hình khi thiết lập Authenticator. Bản này chuyển đến màn hình liên kết sau khi mật khẩu đúng. Sau khi xác nhận liên kết, mở lại chia sẻ ở trang thông báo đã liên kết.
2. Đăng xuất, đợi mã của Authenticator chuyển sang bước 30 giây mới, rồi đăng nhập lại. Cho thấy màn hình chờ xác minh. Tạm dừng chia sẻ khi nhập mã và trình bày trạng thái đăng nhập sau khi xác minh.
3. Dùng trang quản lý tài khoản mặc định của Identity để minh họa quyền truy cập sau OTP và yêu cầu đăng nhập lại sau đăng xuất. Phần trang cá nhân 3egis chờ bản của Lực. Tách số liệu ca đầu cuối trong [báo cáo kiểm thử](TEST_REPORT.md).
