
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
- Newtonsoft.Json
- Session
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
- [x] Mục 8 – Chức năng giỏ hàng (Shopping Cart)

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

Đã tạo hai class HoaDon và ChiTietHoaDon trong thư mục Models để quản lý thông tin hóa đơn và chi tiết sản phẩm trong giỏ hàng.

Đã thay đổi kiểu dữ liệu của thuộc tính TongTien từ double sang decimal để đồng nhất với thuộc tính Price trong class Movie.

Đã bổ sung hai DbSet HoaDons và ChiTietHoaDons vào ApplicationDbContext.

Đã tạo migration HoaDon, cập nhật cơ sở dữ liệu và kiểm tra thành công hai bảng dbo.HoaDons và dbo.ChiTietHoaDons trên Somee.

Đã đăng ký sử dụng Session trong file Program.cs và thiết lập IdleTimeout là 100 phút để hỗ trợ lưu trữ tạm thời thông tin giỏ hàng.

Đã tạo thư mục Extension và class SessionExtensions, sử dụng Newtonsoft.Json để hỗ trợ lưu trữ và truy xuất dữ liệu trong Session dưới dạng JSON.

Đã bổ sung method AddToCart trong MoviesController để xử lý chức năng thêm phim vào giỏ hàng, cập nhật số lượng sản phẩm, tính tổng tiền và lưu thông tin vào Session.

Đã tạo View AddToCart.cshtml trong thư mục Views/Movies để hiển thị số lượng, tên sản phẩm, đơn giá, thành tiền và tổng tiền của giỏ hàng.

Đã bổ sung các nút Remove, Continue shopping và Checkout now trên giao diện giỏ hàng.

Đã chạy thử chức năng thêm phim 28 Years Later - 28 Năm sau: Hậu tận thế (2025) vào giỏ hàng và kiểm tra tổng tiền hiển thị chính xác là 90.000 đồng với số lượng 1 sản phẩm.

Đã bổ sung method RemoveFromCart trong MoviesController để xử lý chức năng xóa sản phẩm, tính lại tổng tiền và cập nhật thông tin giỏ hàng trong Session.

Đã kiểm tra thành công chức năng xóa sản phẩm khỏi giỏ hàng, tổng tiền được cập nhật từ 90.000 đồng về 0 đồng.

Đã tạo View Summary.cshtml để hiển thị thông tin tóm tắt giỏ hàng, bao gồm tổng số lượng sản phẩm, tổng tiền và nút Checkout.

Đã chỉnh sửa file _LoginPartial.cshtml, bổ sung namespace Models, Extension và sử dụng PartialAsync để tích hợp Summary.cshtml vào thanh menu của website.

Đã chạy thử ứng dụng bằng HTTPS và kiểm tra thành công chức năng hiển thị thông tin giỏ hàng trên thanh menu khi chưa đăng nhập.

Đã kiểm tra số lượng sản phẩm và tổng tiền trên thanh menu đồng nhất với thông tin trong bảng giỏ hàng.

Đã hoàn thành chức năng giỏ hàng (Shopping Cart), chuẩn bị triển khai chức năng thanh toán ở mục tiếp theo.

Dự án đang trong quá trình phát triển.