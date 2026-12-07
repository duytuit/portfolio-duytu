# Portfolio — ASP.NET Core 6 MVC

## Social Publishing

Xem [cấu trúc và hướng dẫn chạy module Social Publishing](Modules/SocialPublishing/README.md).

## Persistence và caching

`Infrastructure/Persistence` chứa cấu hình kết nối SQL Server, helper ADO.NET nhận tham số SQL và repository EF Core. Danh mục nền tảng Social Publishing được cache 30 giây và xóa khỏi cache sau khi đổi trạng thái nền tảng. Đăng nhập, phân quyền và kiểm tra dữ liệu khi ghi truy vấn SQL Server trực tiếp.

Ứng dụng mặc định dùng cache bộ nhớ. Đặt `Caching__UseRedis=true` và cung cấp `ConnectionStrings__Redis` để dùng Redis. Có thể đặt `Caching__KeyPrefix` riêng cho từng deployment dùng chung Redis. Khi Redis lỗi hoặc hết thời gian chờ, ứng dụng đọc danh mục trực tiếp từ SQL Server.


Chuyển từ ReactJS trong `portfolio-duytu.rar` sang MVC: Controller C#, Razor Views, CSS biên dịch sẵn và JavaScript thuần. Không cần React, Vite hay Node.js để chạy.

## Chạy ứng dụng

Cài .NET SDK 6.0.428, mở terminal tại thư mục chứa `PortfolioMvc.csproj`:

```sh
dotnet restore
dotnet build
dotnet run
```

Mở `http://localhost:5000`. Có thể mở project bằng Visual Studio 2022.

## Cấu trúc

Trang `/tools/video-trimmer` có nút **Chép lời toàn bộ video** để chuyển lời nói trong từng track âm thanh thành văn bản và nút **Sao chép văn bản** để lấy kết quả. Chức năng chạy Whisper trên máy chủ. Cài `openai-whisper` bằng `python -m pip install openai-whisper` và bảo đảm tài khoản chạy ứng dụng gọi được `whisper` và `ffmpeg` từ PATH. Có thể cấu hình đường dẫn CLI bằng `VideoTrimmer:WhisperPath` và chọn model hoặc đường dẫn tệp model bằng `VideoTrimmer:WhisperModel`. Model mặc định là `small` đa ngôn ngữ và Whisper tải model ở lần đầu nếu bộ nhớ đệm chưa có.

- `Controllers/HomeController.cs`: trang chủ, dịch vụ, dự án và xử lý form.
- `Models/`: dữ liệu trang và validation form.
- `Views/Home/`: Razor Views; `Views/Shared/`: layout và partial tương ứng component gốc.
- `wwwroot/`: ảnh gốc, CSS Tailwind đã biên dịch, JavaScript menu mobile.
- `Services/SubmissionStore.cs`: lưu email đăng ký newsletter vào `App_Data/subscribers.jsonl` (không công khai qua web). Nội dung form liên hệ chỉ được chuyển tới Telegram, không lưu trong file cục bộ.
- `Modules/VideoTrimmer/`: công cụ `/tools/video-trimmer` dùng FFmpeg chia video thành các đoạn theo số giây, lưu ngoài thư mục public trong `App_Data/VideoTrimmer`; hỗ trợ tải xuống và xóa từng đoạn hoặc nhiều đoạn. Danh sách được cô lập theo cookie trình duyệt và kết quả tự dọn sau 24 giờ. Máy chủ cần cài FFmpeg/FFprobe và cấu hình đường dẫn trong `VideoTrimmer:FfmpegPath` / `VideoTrimmer:FfprobePath`. Mỗi video tối đa 500 MB, 2 giờ; mỗi lần cắt tối đa 500 đoạn.
- `Modules/TikTok/`: trang `/tiktok` dùng Razor, API MVC và background queue yt-dlp. Có thể chọn vùng watermark thủ công trên thumbnail để tạo mask theo từng frame, chạy CLI ProPainter rồi ghép audio bằng FFmpeg. Cần cấu hình yt-dlp, FFmpeg, FFprobe, Python và `ProPainterPath`. Ba checkpoint phải được đặt trong `weights` của repo hoặc `App_Data/TikTok/ProPainterRuntime/weights`; module không tải chúng tự động. Phát hiện watermark tự động chưa có model. Tác vụ và quyền sở hữu được giữ trong RAM theo cookie; chúng mất khi ứng dụng khởi động lại. Tệp kết quả nằm ngoài `wwwroot` trong `App_Data/TikTok`. Chỉ tải video bạn sở hữu hoặc được phép sử dụng.

Giữ các URL gốc, bao gồm `/campagin-creation`; bổ sung `/campaign-creation`. Dự án không hợp lệ trả 404. FAQ dùng HTML details/summary, menu dùng JavaScript thuần, hiệu ứng cuộn dùng AOS 3.0.0-beta.6, ảnh hero dùng GSAP 3.12.5. Hai thư viện được lưu cục bộ trong `wwwroot/lib/`; không cần CDN. Hỗ trợ reduced motion và giữ nội dung hiển thị khi JavaScript không tải.

Các form có kiểm tra dữ liệu phía máy chủ và chống CSRF. Form liên hệ được chuyển tới Telegram nếu đã cấu hình bot; nội dung không được ghi vào `contacts.jsonl`. Newsletter chỉ lưu email vào file cục bộ, chưa gửi email. Dữ liệu là thông tin cá nhân: giới hạn quyền thư mục, sao lưu và đặt chính sách lưu trữ phù hợp khi triển khai. Với nhiều máy chủ, thay file cục bộ bằng database/dịch vụ dùng chung.

Font Google và iframe Google Maps giữ từ bản gốc, cần Internet; các tài nguyên ứng dụng còn lại được phục vụ cục bộ. .NET 6 đã hết hỗ trợ; phiên bản này theo yêu cầu chuyển đổi, nên nâng cấp lên phiên bản được hỗ trợ trước khi triển khai production.

Chạy kiểm tra HTTP sau khi khởi động: `python3 tests/smoke.py http://localhost:5000`. Kiểm tra POST dùng dữ liệu giả và dọn đúng dữ liệu kiểm thử do nó tạo; nên chạy trên bản development riêng.

Kiểm tra animation bằng Playwright (tùy chọn, cần package `playwright` và Chromium trong môi trường kiểm thử): `node tests/browser-animations.cjs`. Có thể đặt `BASE_URL` và `CHROMIUM_EXECUTABLE` để dùng server/trình duyệt đã cài. Các công cụ này không cần để chạy ứng dụng MVC.
