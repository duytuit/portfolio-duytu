# Social Publishing

`Modules/SocialPublishing` cung cấp danh mục nền tảng, quản lý nhiều tài khoản thủ công, nhóm tài khoản và Publishing Preset. Xem [tiến độ và trạng thái quyền API](../../IMPLEMENTATION_PLAN.md).

Module mặc định tắt. Để chạy trang quản trị trên môi trường HTTPS, đặt các biến môi trường sau.

| Biến | Giá trị |
| --- | --- |
| `ConnectionStrings__SocialPublishing` | Chuỗi kết nối SQL Server riêng cho module. Nếu thiếu, ứng dụng dùng `ConnectionStrings__DefaultConnection`. |
| `SocialPublishing__AdminAccessKey` | Khóa khởi tạo ngẫu nhiên ít nhất 32 ký tự, cấp qua secret store hoặc biến môi trường |
| `SocialPublishing__Enabled` | `true` |

Chạy [CreateSocialPublishing.sql](Sql/CreateSocialPublishing.sql) trong database đã cấu hình để tạo các bảng nền tảng, tài khoản, nhóm và preset trong `dbo`. Script dùng cho các bảng chưa được tạo. Nếu database đã có dữ liệu ở schema `social` từ bản cũ, cần chuyển bảng và dữ liệu sang `dbo` trước khi dùng phiên bản mới. Trong cùng database, chạy riêng [CreateAdminUsers.sql](../Users/Sql/CreateAdminUsers.sql) khi cần tạo bảng `dbo.AdminUsers`.

Mở `https://localhost:5001/admin/register` để đăng ký. Mọi tài khoản tự đăng ký đều ở trạng thái chờ cấp quyền và chưa được kích hoạt. Quản trị viên chọn vai trò và bật tài khoản tại `/admin/users`. Nếu chưa có quản trị viên đang hoạt động, đặt `SocialPublishing__AdminAccessKey` rồi dùng mục đăng nhập bằng khóa khởi tạo để cấp quyền cho tài khoản đầu tiên.

Đăng nhập tại `/admin/login`. SuperAdmin có toàn quyền quản trị. Quản trị viên quản lý người dùng và Social Publishing. Biên tập viên đã kích hoạt có quyền Social Publishing.

## Lịch đăng và video

Chạy [CreatePublishingQueue.sql](Sql/CreatePublishingQueue.sql) trên cùng database sau khi đã tạo bảng nền tảng và tài khoản. Mở `/admin/social-publishing/queue` để tải video MP4 hoàn thành, chọn preset hoặc tài khoản, duyệt và lên lịch bàn giao. Lịch dùng giờ Việt Nam. Khi đến giờ, người dùng có thể tải video, sao chép caption, mở nền tảng rồi ghi nhận URL bài đăng.

Tệp MP4 lưu tại `App_Data/SocialPublishing/Videos`. Khi triển khai nhiều máy chủ, dùng vùng lưu trữ dùng chung cho đường dẫn này. Bản ghi trạng thái đã đăng đến từ xác nhận của người dùng. Sau đó có thể ghi snapshot thống kê thủ công, kèm nguồn và thời điểm ghi nhận. OAuth, đăng tự động, retry API, hạn mức tự động và thu thập thống kê qua API vẫn đang chờ triển khai.

## Cấu trúc

- `Controllers/` chứa các tuyến MVC của module.
- `Models/` chứa entity, dữ liệu nhập và model cho Razor view.
- `Services/` chứa hợp đồng và triển khai quản lý tài khoản.
- `Views/` chứa Razor view và cấu hình Tag Helper dùng chung.
- `Data/` chứa EF Core DbContext. `Migrations/` chứa migration SQL Server.
- `SocialPublishingModule.cs` đăng ký module với ứng dụng.
