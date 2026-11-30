# Social Publishing

Module nằm tại `Modules/SocialPublishing` trong ứng dụng Portfolio MVC. Repo hiện tại chưa có Video Project, AI Workflow Settings hoặc Google Flow.

| Phase | Trạng thái |
| --- | --- |
| 1 · Platform và Account Manager | Có danh mục bảy nền tảng, bật/tắt nền tảng và tài khoản, thêm nhiều tài khoản thủ công, schema lưu token dành cho OAuth. Cấu hình API và xác minh tài khoản còn chờ Phase 3. |
| 2 · Publishing Settings và Presets | Có màn hình tạo và xem nhóm đa nền tảng, tạo và xem preset, lưu các tùy chọn lên lịch, duyệt, retry, caption, quyền riêng tư và khai báo. Chọn preset trong Video Project và áp dụng các tùy chọn còn chờ workflow. |
| 3 · OAuth và API | Đã đối chiếu tài liệu bên dưới. Còn triển khai OAuth, bảo vệ token, xác minh đích, kiểm thử scope và triển khai provider. |
| 4 · Job Queue | Có tác vụ SQL Server theo video và tài khoản, chống trùng, duyệt, đổi lịch, hủy, bàn giao khi đến giờ và ghi nhận URL do người dùng xác nhận. Còn SignalR, worker đăng qua API, retry, hạn mức tự động và đối soát. |
| 5 · Calendar | Có lịch dạng danh sách theo ngày, tuần, tháng và lọc theo nền tảng, tài khoản, nhóm, trạng thái. |
| 6 · Video hoàn thành | Có thư viện MP4, xem và tải video, chọn preset, sao chép caption và mở nền tảng để đăng. Còn Video Project đầu cuối, ảnh bìa và tích hợp video từ Google Flow. |
| 7 · Analytics | Có snapshot nhập thủ công cho bài đã xác nhận, lưu nguồn, thời điểm và chỉ số được nhập. Còn thu thập qua API, import báo cáo affiliate và màn hình so sánh. |
| 8 · AI Feedback | Còn xây AI Workflow Settings dùng chung, prompt caption, đề xuất prompt và quy trình duyệt phiên bản. |
| 9 · Kiểm thử | Build đạt, smoke đạt 60 kiểm tra và SEO đạt 16 trang chuẩn. Hai tuyến mới yêu cầu đăng nhập. SQL Server đã kiểm tra cú pháp script lịch đăng ở chế độ chỉ phân tích. Database cấu hình hiện chưa có các bảng nền tảng, tài khoản và lịch đăng, nên chưa kiểm thử luồng quản trị mới đầu cuối. Solution chưa có test project .NET. |

## Tài liệu đối chiếu cho Phase 3

- TikTok cần kiểm tra quyền Direct Post hoặc upload bản nháp và theo dõi publish ID. Quyền gắn sản phẩm TikTok Shop Affiliate chưa được xác minh. [Direct Post](https://developers.tiktok.com/docs/en/content-posting-api-get-started) · [Get Post Status](https://developers.tiktok.com/docs/en/content-posting-api-reference-get-video-status)
- Meta cung cấp API riêng cho Reels và video Fanpage. Instagram Content Publishing dùng tài khoản Professional. [Facebook Reels Publishing](https://www.postman.com/meta/facebook/documentation/r56bjfd/facebook-api) · [Page Videos](https://developers.facebook.com/docs/graph-api/reference/page/videos/) · [Instagram API](https://www.postman.com/meta/instagram/documentation/6yqw8pt/instagram-api)
- YouTube có resumable upload và truy vấn trạng thái xử lý. [Resumable Uploads](https://developers.google.com/youtube/data/guides/using_resumable_upload_protocol) · [Video Processing Status](https://developers.google.com/youtube/data/guides/implementation/videos)
- Threads dùng media container và bước publish với scope tương ứng. [Threads Posts](https://developers.facebook.com/documentation/threads/posts)
- X hỗ trợ upload video theo từng phần rồi dùng media ID để tạo bài. [Chunked Media Upload](https://docs.x.com/x-api/media/quickstart/media-upload-chunked) · [Create Post](https://docs.x.com/x-api/posts/create-post)

Các quyền và tích hợp đăng bài thực tế của mọi nền tảng đều đang chờ kiểm thử. Chạy `dotnet build` và các test hiện có sau mỗi phase, ghi kết quả và tình trạng quyền API tại đây.
