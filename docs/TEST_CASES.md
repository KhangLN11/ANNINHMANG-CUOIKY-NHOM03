# Ma trận kiểm thử 3egis · Giai đoạn 1

Ngày rà soát 10/12/2026, trên nhánh `test/demo` tại `b0e892d`. Ma trận gồm **24 ca** với **6 PASS**, **0 FAIL**, **1 NOT RUN** và **17 BLOCKED**. Sáu ca PASS đều kiểm tra môi trường và bản khung. Trạng thái và mức ưu tiên được định nghĩa trong [kế hoạch kiểm thử](TEST_PLAN.md#cách-thực-hiện-và-ghi-kết-quả).

| Môi trường | Cấu hình và phạm vi |
|---|---|
| Máy hiện tại | Windows, PowerShell, Git `2.54.0.windows.1`, .NET SDK `10.0.301`, bản khung `b0e892d`. Các lần quan sát bằng Chrome của Toàn và lần tái kiểm tra bằng PowerShell được mô tả riêng trong [kết quả thiết lập](SETUP_VERIFICATION.md). |
| Bản tích hợp | Máy chính, SHA sẽ được Khang cung cấp, trình duyệt, tài khoản thử, SQLite riêng và Authenticator có đồng hồ đồng bộ. Ghi cấu hình thực tế khi chạy. |
| Máy thứ hai | Bản clone mới trên máy khác, SHA mục tiêu đã thống nhất, Git, .NET 10 SDK, nguồn NuGet và trình duyệt. Chưa chạy trên máy này. |

Các mã `EV-…` trỏ đến mục dự kiến trong [danh mục minh chứng](evidence/README.md). Chưa có ảnh đính kèm. Kết quả môi trường có mô tả nguồn quan sát trong [kết quả thiết lập](SETUP_VERIFICATION.md).

## Dựng và chạy ứng dụng

Chạy từ gốc repository với `$project = './src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj'`. Các ca migration và khởi động dùng [hướng dẫn SQLite riêng](SETUP_VERIFICATION.md#dựng-và-chạy-với-sqlite-riêng).

| Mã | Mục tiêu | Ưu tiên | Điều kiện đầu | Dữ liệu đầu vào | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái | Minh chứng | Môi trường |
|---|---|---|---|---|---|---|---|---|---|---|
| MT-01 | Xác nhận công cụ và mã nguồn | P0 | Terminal tại gốc repository | Commit và nhánh cần kiểm thử | Chạy `git --version`, `dotnet --version`, `git status --short --branch`, `git rev-parse --short HEAD`. | Có Git và .NET 10 SDK. Xác định được nhánh, commit và trạng thái cây làm việc. | Git `2.54.0.windows.1`, SDK `10.0.301`, nhánh `test/demo` tại `b0e892d`, cây làm việc sạch trước khi viết tài liệu. | PASS | EV-MT-01 | Máy hiện tại |
| MT-02 | Khôi phục gói dự án | P0 | Có SDK và nguồn gói hoặc bộ nhớ đệm | Tệp `.csproj` của 3egis | Chạy `dotnet restore $project` từ gốc repository. | Lệnh thành công và gói được khôi phục hoặc đã sẵn sàng. | Lệnh thành công, toàn bộ gói đã sẵn sàng. | PASS | EV-MT-02 | Máy hiện tại |
| MT-03 | Biên dịch dự án | P0 | MT-02 đạt | Cùng tệp `.csproj` | Chạy `dotnet build $project --no-restore`. | Biên dịch mục tiêu `net10.0` thành công. | Build thành công, 0 lỗi và 0 cảnh báo. | PASS | EV-MT-03 | Máy hiện tại |
| MT-04 | Khôi phục EF CLI | P0 | Terminal tại gốc có manifest công cụ | `dotnet-tools.json` | Chạy `dotnet tool restore`, rồi `dotnet tool list --local`. | Phiên bản CLI khớp manifest và có lệnh `dotnet-ef`. | Restore thành công, liệt kê `dotnet-ef 10.0.8`. | PASS | EV-MT-04 | Máy hiện tại |
| MT-05 | Áp dụng và kiểm tra lại migration Identity | P0 | MT-03 và MT-04 đạt, đường dẫn SQLite thử chưa tồn tại | Chuỗi kết nối SQLite riêng | Chạy migration trên SQLite thử. Kiểm tra tệp được tạo và chạy lại lệnh trên cùng tệp. | Lần đầu áp dụng migration. Lần sau thông báo cơ sở dữ liệu đã cập nhật. | SQLite tạm được tạo, migration `00000000000000_CreateIdentitySchema` được áp dụng. Lần hai báo đã cập nhật. Có `WARN-001`. | PASS | EV-MT-05 | Máy hiện tại |
| MT-06 | Khởi động và tải trang chủ bản khung | P0 | MT-03 đạt, profile cục bộ sẵn sàng | Project, profile và URL từ log | Chạy ứng dụng, mở URL từ `Now listening on`, kiểm tra trang chủ, rồi dừng ứng dụng. | Ứng dụng lắng nghe, trả trang chủ MVC và dừng được. | Toàn đã mở trang chủ MVC trên Chrome tại `http://localhost:5045` và dừng bằng `Ctrl+C`. Có cảnh báo `BUG-002`. Lần tái kiểm tra bằng PowerShell nhận HTTP 200 và tiêu đề `Welcome`. | PASS | EV-MT-06 | Máy hiện tại |
| MT-07 | Clone sạch và dựng lại trên máy khác | P1 | Có máy khác, quyền clone, SDK và SHA kiểm thử | URL repository, nhánh có trên remote và SHA mục tiêu | Clone vào thư mục mới. Kiểm tra SHA. Restore, build, restore công cụ, migrate SQLite riêng, chạy và mở URL theo log. So sánh Git status trước và sau lần chạy. | Trang chủ mở được trên máy khác, SHA khớp và cây làm việc sạch. | Chưa có lần chạy máy thứ hai. | NOT RUN | EV-MT-07 | Máy thứ hai |

## Chức năng của bản tích hợp

Tên màn hình trong ma trận mô tả chức năng cần kiểm tra. Đường dẫn, trường nhập, ViewModel và phản hồi chính xác cần được người phụ trách xác nhận trên SHA tích hợp. Dùng định danh và thông tin xác thực dành riêng cho kiểm thử. Giữ kết quả của từng lần chạy theo SHA.

| Mã | Mục tiêu | Ưu tiên | Điều kiện đầu | Dữ liệu đầu vào | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Trạng thái | Minh chứng | Môi trường |
|---|---|---|---|---|---|---|---|---|---|---|
| TC-01 | Đăng ký hợp lệ | P0 | Có luồng đăng ký tích hợp, định danh thử chưa tồn tại | Định danh mới và mật khẩu hợp lệ theo Nam | Mở màn hình đăng ký, điền dữ liệu, gửi và thực hiện bước xác nhận nếu được yêu cầu. | Một tài khoản được tạo và có thể đi tiếp theo quy trình xác nhận đã thống nhất. | Chưa chạy, chờ luồng đăng ký và xác nhận tài khoản. | BLOCKED | EV-TC-01 | Bản tích hợp |
| TC-02 | Từ chối đăng ký trùng | P1 | TC-01 đã tạo tài khoản, biết trường dùng để xét trùng và cách đối chiếu tài khoản thử | Cùng định danh đã đăng ký, các trường còn lại hợp lệ | Gửi một đăng ký mới với định danh đã tồn tại. Ghi phản hồi, xác nhận tài khoản ban đầu vẫn sử dụng được và đối chiếu số tài khoản thử theo cách Nam xác nhận. | Đăng ký lần hai bị từ chối, tài khoản ban đầu vẫn dùng được và không phát sinh tài khoản trùng. | Chưa chạy, chờ luồng đăng ký và quy tắc định danh từ Nam. | BLOCKED | EV-TC-02 | Bản tích hợp |
| TC-03 | Từ chối mật khẩu không hợp lệ | P1 | Có chính sách mật khẩu và cách đối chiếu tài khoản thử do Nam xác nhận | Định danh mới và mật khẩu vi phạm một tiêu chí đã xác nhận | Điền biểu mẫu hợp lệ ở các trường khác, gửi và ghi phản hồi về mật khẩu. Đối chiếu tài khoản thử theo cách đã thống nhất. | Dữ liệu bị từ chối với phản hồi phù hợp và tài khoản chưa được tạo. | Chưa chạy, chờ chính sách và màn hình đăng ký. | BLOCKED | EV-TC-03 | Bản tích hợp |
| TC-04 | Từ chối đăng nhập sai mật khẩu | P0 | Tài khoản thử sẵn sàng, trình duyệt chưa đăng nhập | Định danh đúng và mật khẩu sai | Gửi đăng nhập một lần và quan sát trạng thái sau phản hồi. | Đăng nhập bị từ chối và phiên chưa chuyển sang chờ OTP. | Chưa chạy, chờ luồng đăng nhập của Nam. | BLOCKED | EV-TC-04 | Bản tích hợp |
| TC-05 | Chuyển sang chờ OTP sau mật khẩu đúng | P0 | Tài khoản thử đủ điều kiện, đã liên kết nếu luồng yêu cầu, trình duyệt chưa đăng nhập | Định danh và mật khẩu đúng | Đăng nhập bằng mật khẩu, quan sát màn hình kế tiếp và tạm dừng trước khi nhập OTP. | Ứng dụng vào trạng thái chờ OTP đã thống nhất. Quyền truy cập trang cá nhân chưa được cấp. | Chưa chạy, chờ trạng thái chờ của Nam và điểm nối với Gia. | BLOCKED | EV-TC-05 | Bản tích hợp |
| TC-06 | Liên kết QR với Authenticator | P0 | Có điểm vào liên kết do Gia xác nhận, đồng hồ đồng bộ | Tài khoản thử chưa liên kết, ứng dụng Authenticator | Mở luồng liên kết, quét QR riêng tư, thực hiện bước xác nhận theo giao diện và quan sát trạng thái. | Ứng dụng xác nhận liên kết. Authenticator tạo được mã để hoàn tất lần xác minh thử. | Chưa chạy, chờ luồng QR và cách xác nhận liên kết. | BLOCKED | EV-TC-06 | Bản tích hợp |
| TC-07 | Chấp nhận OTP đúng | P0 | Tài khoản đã liên kết, trạng thái chờ còn hiệu lực | Mã hiện hành chưa dùng của chính tài khoản thử, trong cửa sổ đã xác nhận | Nhập OTP và gửi khi mã còn hiệu lực. Ghi dấu hiệu hoàn tất xác thực. Sau đó dùng phiên vừa xác minh cho TC-14 và ghi kết quả truy cập ở ca đó. | Ứng dụng xác nhận OTP hợp lệ và phiên chuyển khỏi trạng thái chờ sang trạng thái đã xác thực. | Chưa chạy, chờ bộ xác minh và thông số TOTP. | BLOCKED | EV-TC-07 | Bản tích hợp |
| TC-08 | Từ chối OTP sai | P0 | Trạng thái chờ còn hiệu lực, biết định dạng hợp lệ | Mã đúng định dạng đã được Gia xác nhận là không hợp lệ cho tài khoản thử trong cửa sổ của lần gửi | Gửi một lần qua biểu mẫu OTP. Quan sát phản hồi và kiểm tra trang cá nhân vẫn bị chặn trong cùng phiên. | Mã bị từ chối và phiên chưa được cấp quyền mở trang cá nhân. | Chưa chạy, chờ bộ xác minh, định dạng và dữ liệu thử từ Gia. | BLOCKED | EV-TC-08 | Bản tích hợp |
| TC-09 | Từ chối OTP hết hạn | P0 | Biết cửa sổ chấp nhận của máy chủ, có trạng thái chờ còn hiệu lực khi gửi | Mã từng hợp lệ, chưa dùng, đã nằm ngoài cửa sổ chấp nhận | Theo dõi mốc thời gian của mã và phiên chờ. Gửi mã qua biểu mẫu sau khi cửa sổ của mã đóng. | Mã bị từ chối khi phiên chờ vẫn còn hiệu lực. | Chưa chạy, cần Gia xác nhận cửa sổ TOTP và Nam xác nhận thời hạn chờ. | BLOCKED | EV-TC-09 | Bản tích hợp |
| TC-10 | Từ chối OTP đã sử dụng | P0 | Gia xác nhận quy tắc dùng một lần và luồng thử cho cùng tài khoản. Tại lần xác minh tiếp theo, cửa sổ mã và trạng thái chờ phải còn hiệu lực | Mã đã được chấp nhận ở lần xác minh trước | Xác minh lần đầu thành công qua giao diện. Ở lần xác minh mới do nhóm thống nhất, gửi lại chính mã đó và ghi trạng thái cửa sổ mã tại thời điểm gửi. | Mã đã dùng bị từ chối và phiên mới chưa được cấp quyền. | Chưa chạy, cần Gia xác nhận quy tắc và điều kiện dựng ca trong cửa sổ chấp nhận. | BLOCKED | EV-TC-10 | Bản tích hợp |
| TC-11 | Từ chối OTP sai định dạng hoặc bỏ trống | P1 | Biết định dạng OTP, có phiên chờ còn hiệu lực cho mỗi biến thể | A. Giá trị vi phạm định dạng đã xác nhận. B. Ô trống | Gửi từng biến thể riêng từ biểu mẫu của phiên chờ hợp lệ. Ghi phản hồi A và B. | Cả hai biến thể bị từ chối và phiên chưa được cấp quyền. | Chưa chạy biến thể A hoặc B, chờ thống nhất định dạng và biểu mẫu. | BLOCKED | EV-TC-11 | Bản tích hợp |
| TC-12 | Từ chối xác minh khi trạng thái chờ hết hạn | P0 | Biết thời hạn, mốc bắt đầu và dấu hiệu phiên chờ hết hạn do Nam xác nhận | Phiên chờ đã hết hiệu lực và mã mới còn trong cửa sổ TOTP nếu giao diện cho nhập | Đăng nhập bằng mật khẩu và quan sát trạng thái chờ đã bắt đầu. Sau ngưỡng, xác nhận giao diện yêu cầu bắt đầu lại hoặc thử tiếp tục với mã mới nếu biểu mẫu còn mở. Ghi mốc và phản hồi. | Phiên chờ cũ không thể hoàn tất xác thực và ứng dụng yêu cầu bắt đầu lại luồng đăng nhập. | Chưa chạy, cần Nam xác nhận thời hạn chờ và Gia xác nhận cửa sổ mã. | BLOCKED | EV-TC-12 | Bản tích hợp |
| TC-13 | Chặn trang cá nhân trước OTP | P0 | TC-05 đưa phiên vào chờ OTP còn hiệu lực, có đường dẫn do Lực xác nhận | Đường dẫn trang cá nhân của bản tích hợp | Trước khi gửi OTP, mở đường dẫn trong thẻ mới cùng phiên. Kiểm tra phản hồi của yêu cầu mới và nội dung hiển thị. | Yêu cầu bị chặn hoặc chuyển tới bước xác thực theo thiết kế. Nội dung cá nhân chưa được trả về. | Chưa chạy, chờ điểm vào trang cá nhân và trạng thái chờ. | BLOCKED | EV-TC-13 | Bản tích hợp |
| TC-14 | Mở trang cá nhân sau OTP đúng | P0 | TC-07 đã hoàn tất xác thực | Đường dẫn hoặc nút vào trang cá nhân đã xác nhận | Mở trang cá nhân trong cùng phiên, quan sát thông tin tài khoản thử. | Trang cá nhân tải được và hiển thị đúng thông tin của tài khoản thử đã xác minh. | Chưa chạy, chờ trang cá nhân và luồng xác minh. | BLOCKED | EV-TC-14 | Bản tích hợp |
| TC-15 | Kết thúc phiên bằng đăng xuất | P0 | Đang ở trang cá nhân sau khi xác minh OTP | Thao tác đăng xuất của bản tích hợp | Chọn đăng xuất và quan sát trang hoặc trạng thái mà ứng dụng trả về. | Phiên xác thực kết thúc. Giao diện hiển thị trạng thái đã đăng xuất. | Chưa chạy, chờ thao tác đăng xuất tích hợp. | BLOCKED | EV-TC-15 | Bản tích hợp |
| TC-16 | Chặn trang cá nhân sau đăng xuất | P0 | TC-15 vừa kết thúc phiên, biết đường dẫn trang cá nhân | Cùng đường dẫn của TC-14 | Mở lại đường dẫn trong cùng trình duyệt đã đăng xuất để gửi yêu cầu mới đến máy chủ. Ghi phản hồi thực tế của lần tải mới. | Yêu cầu bị chặn hoặc chuyển về luồng xác thực. Nội dung cá nhân không được trả về. | Chưa chạy, chờ trang cá nhân và đăng xuất tích hợp. | BLOCKED | EV-TC-16 | Bản tích hợp |
| TC-17 | Duy trì dữ liệu qua lần khởi động lại | P1 | Đã tạo và liên kết tài khoản thử trong SQLite riêng, đã xác minh được trước khi dừng | Cùng tệp SQLite, tài khoản thử cũ và OTP hiện hành | Ghi nhận tài khoản đã thử, dừng ứng dụng, khởi động lại với đúng SQLite, mở phiên trình duyệt mới và đăng nhập qua OTP. | Tài khoản và liên kết Authenticator còn dùng được. Trang cá nhân mở sau lần xác minh mới, không phải đăng ký hoặc liên kết lại. | Chưa chạy, chờ luồng tích hợp đủ để đối chiếu dữ liệu trước và sau lần khởi động lại. | BLOCKED | EV-TC-17 | Bản tích hợp |

### Điều kiện thời gian cho TC-09, TC-10 và TC-12

| Ca | Hiệu lực TOTP lúc gửi | Tình trạng sử dụng mã | Hiệu lực trạng thái chờ |
|---|---|---|---|
| TC-09 · OTP hết hạn | Ngoài cửa sổ chấp nhận của máy chủ | Chưa từng được chấp nhận | Còn hiệu lực |
| TC-10 · OTP đã sử dụng | Trong cửa sổ chấp nhận của máy chủ | Đã được chấp nhận ở lần xác minh trước | Còn hiệu lực |
| TC-12 · Trạng thái chờ hết hạn | Mã mới, trong cửa sổ chấp nhận nếu còn có thể gửi | Chưa dùng | Đã hết hiệu lực |

Ghi mốc thời gian hoặc độ lệch so với ngưỡng, SHA và phản hồi quan sát được. Giữ `BLOCKED` nếu chưa có thông số hoặc nếu luồng hiện tại chưa tạo được điều kiện tách biệt cho ca cần thử.

## Kết quả giai đoạn 2 · ddb6e8c · 12/12/2026

Giữ nguyên định nghĩa và kết quả lịch sử ở trên. Bảng dưới ghi lần chạy trên mã sản phẩm mới, môi trường Windows, Node.js qua HTTPS và SQLite riêng của bản clone cục bộ. Tổng cộng **19 PASS**, **0 FAIL**, **3 BLOCKED**, **2 NOT RUN**.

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

Ở lần chạy này, `TC-15` xác nhận nút đăng xuất thực tế của navbar. `TC-17` xác nhận dữ liệu tài khoản và liên kết Authenticator qua lần khởi động lại, dùng trang quản lý Identity làm điểm quan sát. Điều kiện nghiệm thu trên trang cá nhân 3egis nằm ở `TC-13`, `TC-14` và `TC-16`. `TC-06` và `MT-07` có kết quả kiểm tra một phần, vẫn chờ đúng môi trường đã định. [Giải thích kết quả](TEST_REPORT.md) · [Minh chứng](evidence/README.md#giai-đoạn-2--minh-chứng-lần-chạy-ddb6e8c)
