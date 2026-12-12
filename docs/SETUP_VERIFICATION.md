# Xác minh môi trường 3egis · Giai đoạn 1

Ngày kiểm tra: 10/12/2026. Mốc: `test/demo` tại `b0e892d`. Project: [Nhom03.OtpWeb.csproj](../src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj), mục tiêu `net10.0`.

## Kết quả quan sát trên máy hiện tại

| Hạng mục | Báo cáo lần chạy của Võ Khải Toàn | Tái kiểm tra khi soạn tài liệu |
|---|---|---|
| Công cụ | Git `2.54.0.windows.1`, .NET SDK `10.0.301`, VS Code `1.123.0 x64`. | Kiểm tra lại được phiên bản Git và SDK. Phiên bản VS Code lấy từ báo cáo của Toàn. |
| Clone và xác định nhánh | Đã clone repository, tạo và push nhánh `test/demo`, cây làm việc sạch sau khi khôi phục thay đổi cục bộ của DB. | Nhánh hiện tại theo dõi `origin/test/demo`, cùng SHA `b0e892d` theo tham chiếu cục bộ. Git status ban đầu sạch. |
| Restore và build | Restore và build `net10.0` thành công. | Chạy lại `dotnet restore` và `dotnet build --no-restore`. Build thành công với 0 lỗi và 0 cảnh báo. |
| Công cụ EF | Restore `dotnet-ef 10.0.8` thành công. | Restore và liệt kê lại đúng `10.0.8` từ [manifest](../dotnet-tools.json). |
| Migration và SQLite | `dotnet ef database update` báo cơ sở dữ liệu đã cập nhật. Có tệp `app.db`. | Áp dụng `00000000000000_CreateIdentitySchema` trên SQLite tạm chưa tồn tại. Lần chạy tiếp theo báo cơ sở dữ liệu đã cập nhật. EF CLI cảnh báo về chênh lệch phiên bản `WARN-001`. |
| Khởi động và dừng | Mở trang chủ MVC bằng Chrome tại `http://localhost:5045` từ log, sau đó dừng bằng `Ctrl+C`. Gặp cảnh báo `BUG-002`. | Sau khi điều chỉnh ghi log cho tiến trình kiểm tra, profile `http` lắng nghe và PowerShell nhận HTTP 200 cùng tiêu đề `Welcome`. Tiến trình kiểm tra đã được dừng. |
| Máy thứ hai | Chưa chạy. | `NOT RUN` theo ca `MT-07`. |

Trong môi trường thực thi PowerShell hạn chế, lần tái kiểm tra HTTP ban đầu đóng kết nối khi Windows Event Log từ chối ghi và có lỗi giải mã Data Protection. Lần tiếp theo đặt `Logging__EventLog__LogLevel__Default=None` và chuỗi kết nối SQLite thử trong môi trường của tiến trình. Trang chủ trả HTTP 200 dù log console vẫn ghi nhận lỗi giải mã. Kết quả này chỉ xác nhận phản hồi trang chủ trong lần tái kiểm tra. Profile và mã nguồn trong repository giữ cấu hình ban đầu.

## Cấu hình đã đọc

- [Program.cs](../src/Nhom03.OtpWeb/Program.cs) dùng `DefaultConnection` với SQLite, đăng ký Identity với `RequireConfirmedAccount = true`, kích hoạt chuyển hướng HTTPS và ánh xạ MVC cùng Razor Pages.
- [appsettings.json](../src/Nhom03.OtpWeb/appsettings.json) đặt SQLite mặc định tại `DataSource=app.db;Cache=Shared`. [appsettings.Development.json](../src/Nhom03.OtpWeb/appsettings.Development.json) cấu hình mức ghi log và không khai báo chuỗi kết nối thay thế.
- [launchSettings.json](../src/Nhom03.OtpWeb/Properties/launchSettings.json) có hai profile `http` và `https` cùng chạy ở `Development`. Profile `http` đặt `http://localhost:5045`. Profile `https` đặt `https://localhost:7173;http://localhost:5045`. Chọn URL thực tế theo log của lần chạy.
- [ApplicationDbContext.cs](../src/Nhom03.OtpWeb/Data/ApplicationDbContext.cs) kế thừa `IdentityDbContext`. [Migration CreateIdentitySchema](../src/Nhom03.OtpWeb/Data/Migrations/00000000000000_CreateIdentitySchema.cs) tạo các bảng Identity. Git đang theo dõi `src/Nhom03.OtpWeb/app.db`, xem [BUG-001](BUG_REPORT.md#bug-001--git-theo-dõi-tệp-sqlite-cục-bộ).
- [Login partial](../src/Nhom03.OtpWeb/Views/Shared/_LoginPartial.cshtml) có các liên kết tới Identity UI mặc định. Các bước đăng ký, mật khẩu, liên kết QR, TOTP và trang cá nhân của 3egis cần được xác minh trên bản tích hợp.

## Clone sạch và chạy trên máy khác

Chuẩn bị Git, .NET 10 SDK, PowerShell, trình duyệt, quyền truy cập repository và nguồn gói NuGet. Dùng thư mục đích mới. Ví dụ dưới đây dùng nhánh `test/demo` và SHA bản khung đã biết. Để kiểm tra bản tích hợp, dùng nhánh đã được đưa lên remote và SHA Khang cung cấp. Bản clone chỉ nhận các commit đã có trên remote.

```powershell
$branch = 'test/demo'
$expectedCommit = 'b0e892de9336166766235dd2ab5b316093e7c788'
git --version
dotnet --version
git clone --branch $branch --single-branch https://github.com/KhangLN11/ANNINHMANG-CUOIKY-NHOM03.git 3egis-kiem-thu
if ($LASTEXITCODE -ne 0) { throw 'Clone thất bại.' }
Set-Location -LiteralPath './3egis-kiem-thu'
$actualCommit = git rev-parse HEAD
if ($LASTEXITCODE -ne 0 -or $actualCommit -ne $expectedCommit) {
    throw 'SHA chưa khớp mốc kiểm thử. Xác nhận với người phụ trách tích hợp.'
}
git status --short --branch
```

Tiếp tục với [quy trình dựng và chạy](#dựng-và-chạy-với-sqlite-riêng). Đối chiếu trạng thái Git trước và sau lần chạy. Ghi máy, hệ điều hành, SDK, trình duyệt, SHA, URL và kết quả restore, build, migration, trang chủ trong [ca MT-07](TEST_CASES.md#dựng-và-chạy-ứng-dụng).

## Dựng và chạy với SQLite riêng

Từ gốc repository, chạy khối PowerShell dưới đây để dựng ứng dụng và áp dụng migration trên một tệp SQLite mới. Ghi đường dẫn mà lệnh in ra để dùng lại cho ca `TC-17`.

```powershell
$project = './src/Nhom03.OtpWeb/Nhom03.OtpWeb.csproj'
dotnet restore $project
if ($LASTEXITCODE -ne 0) { throw 'Restore dự án thất bại.' }
dotnet build $project --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build dự án thất bại.' }
dotnet tool restore
if ($LASTEXITCODE -ne 0) { throw 'Restore công cụ thất bại.' }

$testDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ('3egis-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $testDirectory -ErrorAction Stop | Out-Null
$testDatabase = Join-Path $testDirectory 'verification.sqlite'
$previousConnection = $env:ConnectionStrings__DefaultConnection
try {
    $env:ConnectionStrings__DefaultConnection = "Data Source=$testDatabase;Cache=Shared"
    dotnet ef database update --project $project --no-build --connection $env:ConnectionStrings__DefaultConnection
    if ($LASTEXITCODE -ne 0) { throw 'Cập nhật SQLite thử thất bại.' }
} finally {
    $env:ConnectionStrings__DefaultConnection = $previousConnection
}
$testDatabase
```

Chạy ứng dụng trong cùng cửa sổ PowerShell. Mở URL từ dòng `Now listening on` để kiểm tra trang chủ, rồi nhấn `Ctrl+C` để dừng.

```powershell
if (-not $testDatabase -or -not (Test-Path -LiteralPath $testDatabase -PathType Leaf)) {
    throw 'Cần chọn tệp SQLite thử đã được áp dụng migration.'
}
$previousConnection = $env:ConnectionStrings__DefaultConnection
try {
    $env:ConnectionStrings__DefaultConnection = "Data Source=$testDatabase;Cache=Shared"
    dotnet run --project $project --no-build --launch-profile http
} finally {
    $env:ConnectionStrings__DefaultConnection = $previousConnection
}
```

Sau khi dừng ứng dụng, chạy `git status --short --branch`. Với ca `TC-17`, chạy lại riêng khối khởi động với cùng `$testDatabase` và mở phiên trình duyệt mới. Nếu đã mở cửa sổ PowerShell khác ở gốc repository, khai báo lại `$project` và gán `$testDatabase` bằng đường dẫn SQLite đã ghi. Giữ dữ liệu thử trên máy kiểm thử.

## Giai đoạn 2 · Dựng bản tích hợp

Ngày 12/12/2026, GitHub và tham chiếu cục bộ `origin/main` cùng trỏ đến `ddb6e8c51e59e0d54e39065b7c28dea6a6845b1c`. Lúc bắt đầu, `test/demo@3163bf7` chậm hơn 7 commit. Reflog ghi nhận nhánh này được fast-forward lên `ddb6e8c` trong phiên. Lần kiểm thử dùng bản clone sạch từ Git cục bộ trên cùng máy. Kết quả máy khác vẫn chờ `MT-07`.

Restore gói thành công sau khi cho phép truy cập NuGet. Build có 0 lỗi và 0 cảnh báo. EF CLI `10.0.8` áp dụng `CreateIdentitySchema` vào SQLite mới, lần hai báo đã cập nhật. Cảnh báo lệch với EF Runtime `10.0.16` còn xuất hiện. HTTPS dùng chứng chỉ tạm được công cụ HTTP tin cậy riêng. Windows chặn Kestrel và Data Protection trong sandbox, nên lần chạy TLS thành công dùng quyền thực thi được cấp cho tiến trình kiểm thử. Bản chạy nghe ở `https://127.0.0.1:7443`, trả HTTP 200 cho trang chủ và 307 khi chuyển từ cổng HTTP thử sang HTTPS.

Để dựng đúng bản trên máy của bạn, mở terminal ở một thư mục bên ngoài repository đang làm việc và clone vào thư mục mới. Xác nhận SHA trước khi chạy. Nếu đầu nhánh đã thay đổi, đối chiếu SHA mục tiêu với Khang trước khi ghi kết quả.

```powershell
git clone --branch main --single-branch https://github.com/KhangLN11/ANNINHMANG-CUOIKY-NHOM03.git 3egis-gd2
if ($LASTEXITCODE -ne 0) { throw 'Clone thất bại.' }
Set-Location -LiteralPath './3egis-gd2' -ErrorAction Stop
$expected = 'ddb6e8c51e59e0d54e39065b7c28dea6a6845b1c'
if ((git rev-parse HEAD) -ne $expected) { throw 'SHA của bản clone khác SHA kiểm thử.' }
git status --short --branch
```

Chạy khối restore, build và migration ở [phần SQLite riêng](#dựng-và-chạy-với-sqlite-riêng). Kiểm tra chứng chỉ phát triển HTTPS trên máy bằng `dotnet dev-certs https --check`. Trên máy dành cho demo, có thể cài và tin cậy chứng chỉ phát triển theo hướng dẫn README của `main` với `dotnet dev-certs https --trust`. Khởi động bản tích hợp bằng profile `https` để trình duyệt gửi cookie bảo mật:

```powershell
if (-not $testDatabase -or -not (Test-Path -LiteralPath $testDatabase -PathType Leaf)) {
    throw 'Cần chọn SQLite thử đã được áp dụng migration.'
}
$previousConnection = $env:ConnectionStrings__DefaultConnection
try {
    $env:ConnectionStrings__DefaultConnection = "Data Source=$testDatabase;Cache=Shared"
    dotnet run --project $project --no-build --launch-profile https
} finally {
    $env:ConnectionStrings__DefaultConnection = $previousConnection
}
```

Mở địa chỉ HTTPS từ dòng `Now listening on`, mặc định của profile là `https://localhost:7173`. Điện thoại chỉ cần chạy Authenticator và quét QR trên màn hình máy tính. Giữ website ở localhost. Kết quả tự động ghi trong [báo cáo](TEST_REPORT.md) dùng HTTPS loopback với chứng chỉ riêng của lần chạy.

### Thao tác còn lại với Authenticator thật

| Thứ tự | Thao tác trên máy tính và điện thoại | Kết quả mong đợi và thời điểm chụp |
|---|---|---|
| 1 | Bật ngày giờ tự động trên điện thoại. Tại địa chỉ HTTPS, mở `/Identity/Account/Register` và tạo tài khoản thử chưa liên kết. Đăng nhập tại `/Identity/Account/Login`. | Đăng ký xong về Login. Sau mật khẩu đúng, trình duyệt mở `/Account/SetupAuthenticator`. Chưa chụp ảnh vì trang có QR và khóa. |
| 2 | Trên điện thoại, thêm tài khoản bằng chức năng quét QR của Authenticator. Kiểm tra nhãn `3egis`. Nếu vòng đếm gần hết, đợi mã mới rồi nhập vào form trên máy tính. | Trình duyệt mở `/Account/AuthenticatorEnabled`. Chụp trang xác nhận sau khi che định danh. Ghi model điện thoại hoặc hệ điều hành và ứng dụng sử dụng, không chụp mã hay khóa. |
| 3 | Đăng xuất trên máy tính và đăng nhập lại. Nếu điện thoại vẫn hiện mã của bước vừa dùng để liên kết, đợi sang bước kế tiếp rồi xác minh tại `/Account/VerifyOtp`. | Trước khi nhập mã, có thể chụp màn hình chờ với ô mã trống. Sau OTP đúng, về trang chủ đã đăng nhập. Nếu cần đối chiếu, mở `/Identity/Account/Manage` và che dữ liệu trước khi chụp. Đây là trang quản lý mặc định của Identity. |
| 4 · Đối chiếu thêm nếu cần | Trong một lần chờ hợp lệ, ghi thời điểm của một mã chưa gửi. Đợi Authenticator chuyển sang mã kế tiếp rồi thêm khoảng 1–2 giây, sau đó đối chiếu phản hồi của mã cũ. | Cửa sổ mã chỉ là **bước 30 giây hiện tại**, nên thời gian đợi từ lúc nhìn mã là phần còn lại của vòng đếm, cộng khoảng 1–2 giây để qua ranh giới. Phiên chờ phải còn trong **5 phút kể từ mật khẩu đúng**. Chỉ chụp thông báo sau khi che giá trị ô nhập. |
| 5 | Nếu có máy tính thứ hai, lặp lại bước clone và dựng bản trên máy đó. Kiểm tra SHA, trang chủ và Git status. | Ghi kết quả riêng cho `MT-07` và chụp SHA, dòng `Now listening on` và trang chủ sau khi che dữ liệu không cần thiết. |
