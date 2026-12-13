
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

Dự án đang trong quá trình phát triển.