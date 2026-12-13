
# Bài tập cá nhân ASP.NET Core MVC

## 1. Thông tin sinh viên

- Họ và tên: Dương Ngọc Trúc Quỳnh
- MSSV: 87252020341
- Lớp học phần: 26C3INF50902701

## 2. Công nghệ sử dụng

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server 2025 Express
- Bootstrap
- Visual Studio Code
- SQL Server (MSSQL Extension)
- Git và GitHub
- Somee Hosting

## 3. Tiến độ thực hiện

- [x] Mục 1 – Chuẩn bị môi trường
- [x] Mục 2 – Tạo dự án ASP MVC
- [x] Mục 3 – Tạo CSDL trong Somee.com
- [x] Mục 4 – Kết nối CSDL và ASP MVC
- [x] Mục 5 – Tạo Model và Scaffold
- [x] Mục 6 – Tạo Controller cho Genre
- [x] Mục 7 – Tải lên và hiển thị hình ảnh phim

## 4. Mã nguồn dự án

[87252020341_DuongNgocTrucQuynh](./SourceCode/MvcMovie_Core/87252020341_DuongNgocTrucQuynh)

## 5. Cấu hình dự án

File appsettings.example.json cung cấp cấu hình kết nối cơ sở dữ liệu mẫu.

Sao chép file này thành appsettings.json và cập nhật thông tin kết nối SQL Server phù hợp trước khi chạy ứng dụng.

Thông tin kết nối thực tế và mật khẩu không được lưu trên GitHub.

## 6. Trạng thái dự án

Đã khởi tạo dự án ASP.NET Core MVC, cài đặt các công cụ và thư viện cần thiết, cấu hình Entity Framework Core sử dụng SQL Server và kiểm tra build thành công.

Đã đăng ký tài khoản Somee, tạo thành công cơ sở dữ liệu SQL Server 2025 Express trên gói hosting miễn phí.

Đã kết nối ứng dụng ASP.NET Core MVC với cơ sở dữ liệu PTUDW_87252020341 trên Somee, tạo migration mới và cập nhật thành công các bảng của ASP.NET Core Identity.

Đã chạy thử ứng dụng, đăng ký tài khoản người dùng mới và xác nhận email thành công.

Đã sử dụng extension SQL Server (mssql) trong Visual Studio Code để kiểm tra danh sách bảng và xác nhận dữ liệu tài khoản được lưu thành công trong cơ sở dữ liệu trên Somee.

Đã tạo Model Movie, Genre và các class Validation để kiểm tra dữ liệu đầu vào.

Đã bổ sung hai DbSet Movies và Genres vào ApplicationDbContext.

Đã thực hiện Scaffold thành công MoviesController và các View Create, Edit, Details, Delete, Index phục vụ chức năng quản lý phim.

Đã tạo migration Movie, cập nhật cơ sở dữ liệu và kiểm tra thành công hai bảng dbo.Genres và dbo.Movies trên Somee.

Đã khắc phục lỗi cơ sở dữ liệu chưa đồng bộ và kiểm tra trang danh sách phim hiển thị thành công.

Đã thay đổi Route mặc định thành MoviesController để hiển thị danh sách phim khi truy cập trang chủ.

Đã thực hiện Scaffold thành công GenresController và các View Create, Edit, Details, Delete, Index phục vụ chức năng quản lý thể loại phim.

Đã chạy thử ứng dụng, truy cập trang /Genres và tạo thành công thể loại Viễn Tưởng.

Đã kiểm tra danh sách thể loại hiển thị thành công, đáp ứng yêu cầu tạo ít nhất một Genre trước khi tạo Movie.

Đã chỉnh sửa MoviesController, bổ sung IWebHostEnvironment và phương thức SaveImageAsync để hỗ trợ chức năng tải lên và lưu hình ảnh phim.

Đã cấu hình danh sách thể loại trong biểu mẫu Create và Edit hiển thị tên thể loại thay vì mã ID.

Đã tạo thư mục wwwroot/images và bổ sung hình ảnh mặc định no-image.jpg phù hợp với chủ đề điện ảnh.

Đã chỉnh sửa các View Create.cshtml và Edit.cshtml, bổ sung thuộc tính enctype="multipart/form-data" và trường PictureUpload để hỗ trợ tải hình ảnh từ máy tính.

Đã bổ sung cơ chế sử dụng hình ảnh mặc định khi tạo phim không có ảnh và giữ nguyên đường dẫn ảnh hiện tại khi chỉnh sửa phim mà không chọn ảnh mới.

Đã chạy thử ứng dụng và tạo thành công phim 28 Years Later - 28 Năm sau: Hậu tận thế (2025), thuộc thể loại Viễn Tưởng, có giá 90.000 đồng và xếp hạng 5.

Đã kiểm tra chức năng tải hình ảnh lên thư mục wwwroot/images, tạo tên file tự động và lưu đường dẫn hình ảnh vào cơ sở dữ liệu SQL Server trên Somee.

Đã chỉnh sửa View Index.cshtml để hiển thị hình ảnh phim trực tiếp thay cho đường dẫn PicturePath.

Đã chuyển giao diện danh sách phim từ dạng bảng sang dạng lưới Bootstrap, hiển thị MSSV, họ tên sinh viên, poster và đầy đủ thông tin phim.

Đã định dạng ngày phát hành theo dd/MM/yyyy và bổ sung nút Mua liên kết với phương thức AddToCart để chuẩn bị triển khai chức năng giỏ hàng.

Đã kiểm tra thành công chức năng tạo phim, tải hình ảnh và hiển thị hình ảnh trên website.

Dự án đang trong quá trình phát triển.