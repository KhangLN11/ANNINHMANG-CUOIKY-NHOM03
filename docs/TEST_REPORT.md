# Báo cáo kiểm thử giai đoạn 2 · 3egis

## I. Thông tin đề tài và phạm vi kiểm thử

Đề tài 08, Nhóm 03, môn An ninh mạng máy tính. Sản phẩm là website đăng nhập bằng mật khẩu kết hợp mã TOTP. Người thực hiện kiểm thử là Võ Khải Toàn, ngày 12/12/2026.

Rà soát và kiểm thử chức năng tài khoản, ranh giới cấp phiên đăng nhập, luồng TOTP, đăng xuất, khả năng dựng lại và dữ liệu sau khởi động lại. Việc đánh giá dùng những endpoint có trong commit sản phẩm. Trang cá nhân 3egis, Authenticator trên điện thoại thật và máy tính thứ hai cần xác minh riêng.

## II. Môi trường, công cụ và phiên bản sản phẩm

| Hạng mục | Giá trị |
|---|---|
| Bản sản phẩm | `ddb6e8c51e59e0d54e39065b7c28dea6a6845b1c`, khớp `main` trên GitHub và `origin/main` tại thời điểm kiểm tra. Kiểm thử trên bản clone sạch từ repository cục bộ trên cùng máy. |
| Nhánh tài liệu | `test/demo`, từ `3163bf7` được fast-forward lên `ddb6e8c` trong phiên. Các thay đổi phục vụ kiểm thử được giới hạn ở tài liệu. |
| Công cụ | Windows, PowerShell, Git `2.54.0.windows.1`, .NET SDK `10.0.301`, mục tiêu `net10.0`, EF CLI `10.0.8`, EF Runtime `10.0.16`, QRCoder `1.6.0`, Node.js `24.21.0`. |
| Website và dữ liệu | Kestrel trong môi trường Development. HTTPS tại `https://127.0.0.1:7443` với chứng chỉ riêng của lần chạy. HTTP thử tại `http://127.0.0.1:7442`. SQLite mới bên ngoài repository dùng migration hiện có. |
| Phạm vi công cụ | HTTP client dùng chứng chỉ thử làm CA riêng, cookie riêng cho từng phiên. Không dùng trình duyệt hoặc điện thoại thật trong lần tự động. |

Chi tiết xử lý giới hạn NuGet, chứng chỉ Windows và hướng dẫn chạy lại nằm trong [xác minh môi trường](SETUP_VERIFICATION.md#giai-đoạn-2--dựng-bản-tích-hợp).

## III. Phương pháp kiểm thử

- Kiểm tra Git và mã của các phần đã merge. `24d0f61` cung cấp TOTP. `8aa88a2` cập nhật hướng dẫn HTTPS và bỏ theo dõi SQLite. `ae39fc8` cung cấp các trang tài khoản, kết nối trạng thái chờ OTP và thiết lập Authenticator lần đầu.
- Restore, build, khôi phục công cụ EF, áp dụng migration hai lần và chạy website thật. Ca độc lập dùng phiên HTTP riêng. Đối chiếu status, chuyển hướng, lỗi biểu mẫu, cookie và số dòng tài khoản trong SQLite thử.
- Xác minh bằng Authenticator phần mềm cho tài khoản sinh tại chỗ. Kiểm tra OTP theo bước 30 giây và trạng thái chờ theo hạn 5 phút. Ghi kết quả theo SHA, không ghi dữ liệu xác thực.
- Trang `/Identity/Account/Manage` được dùng để đối chiếu quyền của phiên. Kết quả trên trang này hỗ trợ quan sát cookie, còn ca yêu cầu trang cá nhân riêng được đánh giá theo trang đích ghi trong ma trận.

## IV. Tổng hợp kết quả từng ca

| Mã | Mục tiêu | Trạng thái | Kết quả thực tế hoặc trở ngại | Minh chứng |
|---|---|---|---|---|
| `MT-01` | Công cụ và SHA | `PASS` | Git 2.54.0.windows.1, SDK 10.0.301. SHA bản clone khớp main GitHub. | `EV2-01` |
| `MT-02` | Restore gói | `PASS` | Restore bản clone thành công sau khi cho phép truy cập NuGet. | `EV2-02` |
| `MT-03` | Build net10.0 | `PASS` | Build thành công với 0 lỗi và 0 cảnh báo. | `EV2-02` |
| `MT-04` | Restore EF CLI | `PASS` | Khôi phục dotnet-ef 10.0.8 từ manifest. | `EV2-02` |
| `MT-05` | Migration SQLite riêng | `PASS` | Áp dụng CreateIdentitySchema vào tệp mới. Chạy lại báo đã cập nhật. Có WARN-001. | `EV2-02` |
| `MT-06` | Khởi động HTTPS | `PASS` | Trang chủ HTTP 200 qua TLS. HTTP cục bộ chuyển hướng 307 sang HTTPS. | `EV2-03` |
| `MT-07` | Clone sạch trên máy khác | `NOT RUN` | Đã thử clone sạch từ Git cục bộ trên cùng máy. Chưa thực hiện trên máy thứ hai. | `EV2-01` |
| `TC-01` | Đăng ký hợp lệ | `PASS` | Chuyển tới Login, SQLite thử có đúng một tài khoản, chưa cấp cookie đăng nhập. | `EV2-04` |
| `TC-02` | Đăng ký trùng | `PASS` | Báo email đã được sử dụng. Số tài khoản cùng email vẫn là một. | `EV2-04` |
| `TC-03` | Mật khẩu không hợp lệ | `PASS` | Từ chối mật khẩu ngắn và không tạo tài khoản. | `EV2-04` |
| `TC-04` | Sai mật khẩu | `PASS` | Hiển thị lỗi chung. Không có cookie đăng nhập hoặc phiên chờ OTP. | `EV2-04` |
| `TC-05` | Đúng mật khẩu và chờ OTP | `PASS` | Lần đầu tới SetupAuthenticator, sau liên kết tới VerifyOtp. Có session, chưa có cookie đăng nhập đầy đủ. | `EV2-04` |
| `TC-06` | Liên kết QR trên điện thoại | `NOT RUN` | Đã xác nhận trang sinh PNG QR và liên kết với Authenticator phần mềm. Chưa quét bằng điện thoại thật. | `EV2-05` |
| `TC-07` | OTP đúng | `PASS` | Mã hiện tại được chấp nhận, cookie đăng nhập được cấp, trạng thái chờ được tiêu thụ. | `EV2-06` |
| `TC-08` | OTP sai | `PASS` | Mã sai đúng định dạng bị từ chối, không cấp cookie. Trang quản lý Identity yêu cầu đăng nhập. | `EV2-06` |
| `TC-09` | OTP hết hạn | `PASS` | Mã cũ chưa dùng bị từ chối sau khi qua bước 30 giây trong một phiên chờ còn hiệu lực. | `EV2-06` |
| `TC-10` | OTP đã dùng | `PASS` | Trong cùng tiến trình và bước thời gian, mã đã được chấp nhận bị từ chối ở phiên chờ khác. | `EV2-06` |
| `TC-11` | OTP sai định dạng hoặc trống | `PASS` | Từ chối cả chuỗi có ký tự khác chữ số và ô trống. Không cấp cookie đăng nhập. | `EV2-06` |
| `TC-12` | Trạng thái chờ hết hạn | `PASS` | VerifyOtp còn trả 200 ở khoảng +150 giây. Ở +305 giây chuyển về Login và không cấp cookie đăng nhập. | `EV2-07` |
| `TC-13` | Chặn trang cá nhân trước OTP | `BLOCKED` | Thiếu trang cá nhân 3egis. Trang quản lý Identity đối chiếu trả về Login trong cả hai nhánh chờ. | `EV2-08` |
| `TC-14` | Trang cá nhân sau OTP đúng | `BLOCKED` | Thiếu trang cá nhân 3egis. Trang quản lý Identity đối chiếu trả HTTP 200 sau OTP đúng. | `EV2-08` |
| `TC-15` | Đăng xuất | `PASS` | Nút Logout của navbar gửi POST, gỡ cookie đăng nhập và trang quản lý Identity yêu cầu đăng nhập lại. | `EV2-08` |
| `TC-16` | Chặn trang cá nhân sau đăng xuất | `BLOCKED` | Thiếu trang cá nhân 3egis. Đã kiểm tra yêu cầu mới đến trang quản lý Identity sau đăng xuất. | `EV2-08` |
| `TC-17` | Dữ liệu sau khởi động lại | `PASS` | Tiến trình mới dùng cùng SQLite. Tài khoản cũ đăng nhập thành công bằng mã mới, không cần liên kết lại. Identity Manage trả 200. | `EV2-09` |

## V. Thống kê

| PASS | FAIL | BLOCKED | NOT RUN | Tổng |
|---:|---:|---:|---:|---:|
| 19 | 0 | 3 | 2 | 24 |

Đã thực hiện trọn vẹn 19 ca trong phạm vi lần chạy. `TC-06` có kiểm tra một phần bằng phần mềm và `MT-07` có lần dựng lại trên cùng máy. Hai kết quả một phần chưa đủ để đóng ca. Ba ca trang cá nhân chờ màn hình 3egis. `TC-15` dùng nút Logout thực tế. `TC-17` đánh giá độ bền dữ liệu của tài khoản và khóa liên kết, với Identity Manage làm điểm quan sát quyền. Kết quả lịch sử giai đoạn 1 nằm trong [ma trận kiểm thử](TEST_CASES.md).

## VI. Lỗi, rủi ro và cách đối chiếu

| Mã | Mức độ | Cách đối chiếu hoặc quan sát |
|---|---|---|
| BUG-001 | Trung bình · Đã xử lý tại SHA thử | Đối chiếu `git ls-files -- src/Nhom03.OtpWeb/app.db` và quy tắc ignore. Bản `3163bf7` còn theo dõi DB, còn `ddb6e8c` đã bỏ theo dõi. |
| BUG-002 | Thấp · Đối chiếu trong môi trường thử | Mở endpoint HTTP thử, quan sát 307 sang HTTPS. Mở HTTPS thấy trang chủ trả 200. Chứng chỉ và cổng được cấp riêng cho lần kiểm thử. |
| WARN-001 | Thấp · Còn xuất hiện | Khi chạy migration vào SQLite thử, CLI báo phiên bản `10.0.8` thấp hơn runtime `10.0.16`. Migration vẫn áp dụng thành công. |
| BUG-003 | Cao đối với nghiệm thu · Chờ giao diện | Sau đăng nhập, liên kết quản lý trong navbar dẫn đến trang mặc định của Identity. Rà danh sách controller và Razor view xác nhận chưa có trang cá nhân 3egis. |
| RISK-001 | Trung bình · Rà soát tĩnh | Bộ xác minh OTP riêng chưa có bộ đếm hoặc giới hạn lần sai. Cần thống nhất cơ chế chặn và xử lý trạng thái chờ nếu điều kiện tài khoản thay đổi. |
| RISK-002 | Trung bình · Rà soát tĩnh | Bộ chống dùng lại giữ lịch sử trong RAM. Kết quả của ca dùng lại chỉ áp dụng cho cùng tiến trình. Cần quyết định phạm vi lưu bền vững. |
| RISK-003 | Cao · Rà soát tĩnh | Bí mật đăng ký nằm trong trang thiết lập. Cần giới hạn phạm vi hiển thị và yêu cầu xác thực lại để cấp lại khóa đang hoạt động. |
| RISK-004 | Thấp · Rà soát tĩnh | Bộ lọc hoàn tất liên kết tính lại bước thời gian sau bước xác minh. Cần dùng cùng bước đã xác minh khi đánh dấu mã. |

POST đăng ký, đăng nhập, thiết lập và xác minh OTP thiếu token biểu mẫu đều nhận HTTP 400 trong phiên thử. Trước OTP, trang quản lý Identity yêu cầu đăng nhập trong cả nhánh liên kết và nhánh xác minh. Kiểm tra URL và nội dung minh chứng không ghi bí mật. Rà mã thấy trang thiết lập trả QR và khóa trong HTML theo thiết kế, còn filter lỗi tài khoản ghi loại lỗi. Chưa kiểm toán toàn bộ hệ thống log ngoài ứng dụng. [Nhật ký lỗi và vị trí mã](BUG_REPORT.md#cập-nhật-giai-đoạn-2--ddb6e8c--12122026)

## VII. Danh mục minh chứng

`EV2-01`–`EV2-09` ghi nhận SHA, kết quả dựng, phản hồi HTTP đã rút gọn và phạm vi từng ca. Minh chứng hiện có là kết quả văn bản của kiểm thử tự động, không chứa dữ liệu xác thực. Ảnh quét QR trên điện thoại và ảnh máy thứ hai đang chờ thao tác trực tiếp. [Danh mục minh chứng](evidence/README.md#giai-đoạn-2--minh-chứng-lần-chạy-ddb6e8c)

## VIII. Mức độ đáp ứng yêu cầu đề tài

Bản tích hợp chứng minh được luồng đăng ký, chuyển sang chờ sau mật khẩu và cấp cookie đăng nhập sau TOTP hợp lệ. Đã kiểm tra OTP bị từ chối khi sai, hết hạn hoặc đã dùng trong cùng tiến trình. Đã quan sát giới hạn quyền qua trang quản lý Identity và việc thu hồi phiên khi đăng xuất.

Nghiệm thu trang cá nhân riêng cần có bản của Lực. Tính tương thích quét QR trên điện thoại thật và triển khai trên máy thứ hai cần kết quả thực tế. Chính sách giới hạn OTP và lưu lịch sử dùng mã qua khởi động lại vẫn cần nhóm chốt.

## IX. Kết luận và đề xuất

Bản `ddb6e8c` có thể demo luồng mật khẩu và TOTP hiện có. Để nộp với đầy đủ tiêu chí kiểm thử, cần tích hợp trang cá nhân, chạy ba ca phân quyền trên trang đó và hoàn tất hai phép kiểm trên thiết bị thật. Nam và Gia chốt chính sách giới hạn OTP, Gia rà lại phạm vi hiện khóa và đánh dấu bước thời gian, Lực bàn giao trang cá nhân, Khang đối chiếu HTTPS và phiên bản EF trên máy thứ hai. [Hướng dẫn phần thủ công](SETUP_VERIFICATION.md#thao-tác-còn-lại-với-authenticator-thật)
