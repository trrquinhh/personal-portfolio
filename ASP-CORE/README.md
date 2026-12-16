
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
- HTML, CSS, JavaScript
- Newtonsoft.Json
- Session
- Gmail SMTP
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
- [x] Mục 9 – Xử lý Checkout

## 4. Giới thiệu website

### CINEVERSE – The Universe of Movies

**Mỗi bộ phim, một thế giới mới.**

CINEVERSE là website thương mại điện tử kinh doanh sản phẩm phim, được xây dựng bằng ASP.NET Core MVC trong khuôn khổ bài tập cá nhân môn Phát triển ứng dụng thương mại điện tử.

Website hướng đến việc xây dựng một không gian mua sắm sản phẩm điện ảnh trực tuyến, hỗ trợ người dùng khám phá phim, lựa chọn sản phẩm, quản lý giỏ hàng và thực hiện đặt hàng.

### Mục tiêu dự án

- Vận dụng mô hình MVC vào phát triển ứng dụng web.
- Kết nối và quản lý dữ liệu bằng SQL Server và Entity Framework Core.
- Xây dựng các chức năng cơ bản của website thương mại điện tử.
- Tích hợp chức năng xác thực người dùng và gửi email xác nhận đơn hàng.
- Cá nhân hóa giao diện và nội dung website.
- Thực hành quản lý mã nguồn bằng Git và GitHub.
- Triển khai ứng dụng web lên môi trường hosting thực tế.

### Phong cách thiết kế

- Thương hiệu: CINEVERSE.
- Chủ đề: Điện ảnh hiện đại, cao cấp.
- Màu sắc chủ đạo: Đen và đỏ rượu vang.
- Định hướng giao diện: Trực quan, nhất quán và thân thiện với người dùng.
- Ngôn ngữ hướng đến: Tiếng Việt.

### Bảng màu thương hiệu

| Màu sắc | Mã màu | Vai trò |
| --- | --- | --- |
| Đen | #101014 | Màu nền thương hiệu |
| Đỏ rượu vang | #801B35 | Màu chủ đạo |
| Đỏ nhấn | #D34B66 | Điểm nhấn giao diện |
| Trắng ngà | #F7F4F5 | Nền nội dung và chữ sáng |
| Xám nhạt | #B4ABB1 | Nội dung phụ |

## 5. Chức năng đã thực hiện

### 5.1. Quản lý tài khoản

- Đăng ký tài khoản người dùng.
- Đăng nhập và đăng xuất.
- Xác nhận tài khoản.
- Sử dụng ASP.NET Core Identity để quản lý thông tin xác thực.

### 5.2. Quản lý phim

- Hiển thị danh sách phim.
- Thêm phim mới.
- Chỉnh sửa thông tin phim.
- Xem chi tiết phim.
- Xóa phim.
- Kiểm tra tính hợp lệ của dữ liệu.
- Hiển thị thông tin thể loại, giá bán, ngày phát hành và xếp hạng.

### 5.3. Quản lý thể loại

- Hiển thị danh sách thể loại phim.
- Thêm thể loại mới.
- Chỉnh sửa thể loại.
- Xem chi tiết thể loại.
- Xóa thể loại.
- Liên kết phim với thể loại tương ứng.

### 5.4. Quản lý hình ảnh

- Tải hình ảnh phim từ máy tính.
- Tạo tên file hình ảnh tự động.
- Lưu hình ảnh trong thư mục wwwroot/images.
- Lưu đường dẫn hình ảnh vào cơ sở dữ liệu.
- Sử dụng hình ảnh mặc định khi chưa có poster.
- Giữ nguyên hình ảnh hiện tại khi chỉnh sửa phim mà không chọn ảnh mới.
- Hiển thị poster phim trực tiếp trên website.

### 5.5. Giỏ hàng

- Thêm phim vào giỏ hàng.
- Cập nhật số lượng sản phẩm khi thêm phim.
- Hiển thị đơn giá và thành tiền.
- Tính tổng giá trị giỏ hàng.
- Xóa sản phẩm khỏi giỏ hàng.
- Lưu thông tin giỏ hàng bằng Session.
- Hiển thị thông tin tóm tắt giỏ hàng trên thanh điều hướng.
- Tiếp tục mua sắm hoặc chuyển đến trang đặt hàng.

### 5.6. Đặt hàng (Checkout)

- Hiển thị biểu mẫu nhập thông tin giao hàng.
- Kiểm tra tính hợp lệ của dữ liệu khách hàng.
- Tiếp nhận và xử lý thông tin đặt hàng.
- Lưu thông tin giao hàng vào cơ sở dữ liệu.
- Lưu hóa đơn và chi tiết hóa đơn.
- Hiển thị thông báo đặt hàng thành công.
- Xóa dữ liệu giỏ hàng sau khi hoàn thành đặt hàng.

### 5.7. Gửi email xác nhận đơn hàng

- Tích hợp Gmail SMTP.
- Sử dụng Gmail App Password để xác thực.
- Gửi email xác nhận đơn hàng tự động.
- Hiển thị thông tin sản phẩm và tổng giá trị đơn hàng trong email.
- Cung cấp thông tin giao hàng trong nội dung email.
- Hỗ trợ nội dung HTML và mã hóa UTF-8.
- Xử lý ngoại lệ trong quá trình gửi email.

### 5.8. Giao diện và nhận diện thương hiệu

- Xây dựng nhận diện thương hiệu CINEVERSE.
- Thiết kế lại Header và Footer.
- Sử dụng màu đen và đỏ rượu vang làm chủ đạo.
- Việt hóa các nội dung chính trên thanh điều hướng.
- Hiển thị danh sách phim theo dạng lưới Bootstrap.
- Hiển thị MSSV, họ tên và lớp học phần tại Footer.
- Sử dụng năm bản quyền tự động.

## 6. Cơ sở dữ liệu

### 6.1. Thông tin cơ sở dữ liệu

- Hệ quản trị: Microsoft SQL Server 2025 Express.
- Nền tảng: Somee.
- Tên cơ sở dữ liệu: PTUDW_87252020341.
- Công nghệ truy xuất dữ liệu: Entity Framework Core.
- Phương pháp cập nhật cấu trúc dữ liệu: Code First Migration.
- Công cụ kiểm tra: SQL Server (MSSQL Extension) trong Visual Studio Code.

### 6.2. Các bảng dữ liệu chính

| Bảng dữ liệu | Chức năng |
| --- | --- |
| dbo.Movies | Lưu thông tin phim |
| dbo.Genres | Lưu thông tin thể loại phim |
| dbo.HoaDons | Lưu thông tin hóa đơn |
| dbo.ChiTietHoaDons | Lưu chi tiết sản phẩm trong hóa đơn |
| dbo.ShippingDetails | Lưu thông tin giao hàng |
| dbo.AspNetUsers | Lưu thông tin tài khoản |
| dbo.AspNetRoles | Lưu thông tin vai trò |
| dbo.AspNetUserRoles | Lưu thông tin liên kết tài khoản và vai trò |

Ngoài ra, cơ sở dữ liệu còn bao gồm các bảng hỗ trợ xác thực và quản lý người dùng do ASP.NET Core Identity tạo ra.

### 6.3. Các mối quan hệ dữ liệu chính

- Một thể loại có thể chứa nhiều phim.
- Một hóa đơn có thể chứa nhiều chi tiết hóa đơn.
- Một phim có thể xuất hiện trong nhiều chi tiết hóa đơn.

### 6.4. Quản lý dữ liệu

Cấu trúc cơ sở dữ liệu được quản lý thông qua Entity Framework Core Migration.

Các migration đã thực hiện:

- InitialCreate
- Movie
- HoaDon
- Shipping

Dữ liệu được lưu trữ tập trung trên SQL Server của Somee và được kiểm tra trực tiếp thông qua tiện ích MSSQL trong Visual Studio Code.

## 7. Mã nguồn và cấu trúc dự án

### 7.1. Mã nguồn dự án

[87252020341_DuongNgocTrucQuynh](./SourceCode/MvcMovie_Core/87252020341_DuongNgocTrucQuynh)

### 7.2. Repository GitHub

- Repository: personal-portfolio.
- Nhánh phát triển: main.
- Thư mục bài tập: ASP-CORE.

[Truy cập repository GitHub](https://github.com/trrquinhh/personal-portfolio)

[Truy cập thư mục bài tập ASP-CORE](https://github.com/trrquinhh/personal-portfolio/tree/main/ASP-CORE)

### 7.3. Cấu trúc mã nguồn chính

    ASP-CORE/
    ├── README.md
    └── SourceCode/
        └── MvcMovie_Core/
            └── 87252020341_DuongNgocTrucQuynh/
                ├── Controllers/
                ├── Data/
                ├── Extension/
                ├── Migrations/
                ├── Models/
                ├── Properties/
                ├── Views/
                ├── wwwroot/
                │   ├── css/
                │   ├── images/
                │   ├── js/
                │   └── lib/
                ├── Program.cs
                └── appsettings.example.json

### 7.4. Vai trò các thành phần

| Thành phần | Vai trò |
| --- | --- |
| Controllers | Tiếp nhận yêu cầu và xử lý nghiệp vụ |
| Models | Định nghĩa cấu trúc dữ liệu |
| Views | Xây dựng giao diện người dùng |
| Data | Quản lý kết nối và truy xuất cơ sở dữ liệu |
| Extension | Chứa các lớp hỗ trợ Session và gửi email |
| Migrations | Quản lý thay đổi cấu trúc cơ sở dữ liệu |
| Properties | Chứa cấu hình khởi chạy dự án |
| wwwroot | Lưu trữ CSS, JavaScript, hình ảnh và thư viện |
| Program.cs | Cấu hình dịch vụ và khởi tạo ứng dụng |
| appsettings.example.json | Cung cấp cấu hình ứng dụng mẫu |

## 8. Cấu hình và hướng dẫn chạy dự án

### 8.1. Yêu cầu môi trường

- .NET SDK tương thích với .NET 10.
- Visual Studio Code.
- C# Extension hoặc C# Dev Kit.
- SQL Server.
- Entity Framework Core CLI.
- Git.

### 8.2. Cấu hình cơ sở dữ liệu

File appsettings.example.json cung cấp cấu hình kết nối cơ sở dữ liệu mẫu.

Sao chép file này thành appsettings.json và cập nhật thông tin kết nối SQL Server phù hợp trước khi chạy ứng dụng.

### 8.3. Cấu hình gửi email

Bổ sung thông tin tài khoản Gmail và App Password trong phần Email của file appsettings.json để sử dụng chức năng gửi email xác nhận đơn hàng.

Cấu trúc cấu hình mẫu:

    "Email": {
        "Address": "your-email@example.com",
        "AppPassword": "YOUR_APP_PASSWORD"
    }

Thông tin tài khoản và mật khẩu ứng dụng thực tế không được đưa lên GitHub.

### 8.4. Khôi phục thư viện

Mở Terminal tại thư mục dự án và thực hiện:

    dotnet restore

### 8.5. Cập nhật cơ sở dữ liệu

Sau khi cấu hình chuỗi kết nối phù hợp, thực hiện lệnh sau nếu cơ sở dữ liệu chưa được cập nhật migration:

    dotnet ef database update

### 8.6. Biên dịch dự án

    dotnet build

### 8.7. Chạy ứng dụng

Khởi chạy ứng dụng bằng HTTPS:

    dotnet run --launch-profile https

Địa chỉ truy cập trên môi trường localhost:

https://localhost:7276

Nếu sử dụng cấu hình HTTP:

http://localhost:5253

Ưu tiên sử dụng HTTPS trong quá trình phát triển và kiểm thử các chức năng liên quan đến tài khoản và thông tin khách hàng.

### 8.8. Triển khai website

- Nền tảng triển khai dự kiến: Somee Hosting.
- Trạng thái triển khai: Chưa hoàn thành.
- Địa chỉ website trực tuyến: Sẽ cập nhật sau khi triển khai thành công.

## 9. Bảo mật thông tin

Trong quá trình phát triển dự án, thực hiện các nguyên tắc bảo mật sau:

- Không công khai chuỗi kết nối cơ sở dữ liệu thực tế.
- Không công khai tài khoản và mật khẩu SQL Server.
- Không công khai Gmail App Password.
- Không lưu trực tiếp mật khẩu trong mã nguồn xử lý nghiệp vụ.
- Sử dụng IConfiguration để truy xuất thông tin cấu hình.
- Sử dụng appsettings.example.json làm file cấu hình mẫu.
- Sử dụng .gitignore để loại trừ file appsettings.json chứa thông tin xác thực thực tế.
- Không đưa thư mục bin, obj và các file kết quả biên dịch lên GitHub.
- Không đưa bản publish chứa thông tin xác thực lên GitHub.
- Sử dụng ASP.NET Core Identity để quản lý xác thực người dùng.
- Sử dụng cơ chế kiểm tra tính hợp lệ của dữ liệu đầu vào.
- Sử dụng cơ chế chống giả mạo yêu cầu trong các biểu mẫu phù hợp.
- Ưu tiên HTTPS khi chạy và kiểm thử ứng dụng.
- Kiểm tra các file thay đổi trước khi thực hiện commit và push.
- Che thông tin nhạy cảm trong ảnh minh chứng và báo cáo.
- Không sử dụng thông tin cá nhân hoặc thông tin thanh toán thực tế của người khác để kiểm thử.

## 10. Định hướng hoàn thiện

Các nội dung dự kiến thực hiện trong giai đoạn tiếp theo:

### 10.1. Hoàn thiện nội dung và giao diện

- [ ] Việt hóa nội dung đăng ký, đăng nhập và đăng xuất.
- [ ] Việt hóa các trang ASP.NET Core Identity.
- [ ] Việt hóa nội dung quản lý phim và thể loại.
- [ ] Việt hóa nội dung giỏ hàng và Checkout.
- [ ] Việt hóa nội dung xác nhận đơn hàng và email.
- [ ] Đồng bộ toàn bộ giao diện theo thương hiệu CINEVERSE.
- [ ] Hoàn thiện màu sắc, kiểu chữ, bố cục và nút bấm.
- [ ] Cải thiện khả năng hiển thị trên máy tính và thiết bị di động.

### 10.2. Hoàn thiện dữ liệu và chức năng

- [ ] Bổ sung tối thiểu 5 sản phẩm phim.
- [ ] Bổ sung tối thiểu 3 thể loại phim.
- [ ] Bổ sung poster và nội dung mô tả phù hợp.
- [ ] Hoàn thiện thuộc tính ngày giao hàng ReleaseDate.
- [ ] Kiểm tra tính nhất quán của dữ liệu.
- [ ] Kiểm thử lại các chức năng đã xây dựng.

### 10.3. Triển khai và nộp bài

- [ ] Publish ứng dụng ASP.NET Core MVC.
- [ ] Triển khai website lên Somee.
- [ ] Kiểm tra các chức năng trên môi trường hosting.
- [ ] Cập nhật đường dẫn website trực tuyến.
- [ ] Hoàn thiện báo cáo Word.
- [ ] Kiểm tra đầy đủ ảnh minh chứng.
- [ ] Hoàn thiện repository GitHub.
- [ ] Đối chiếu yêu cầu đề bài và tiêu chí chấm điểm.
- [ ] Nộp bài trên LMS.

## 11. Trạng thái dự án

### 11.1. Mục 1 – Chuẩn bị môi trường

Đã chuẩn bị môi trường phát triển ứng dụng ASP.NET Core MVC và cài đặt các công cụ cần thiết.

Đã kiểm tra môi trường .NET SDK, Visual Studio Code và các tiện ích hỗ trợ phát triển dự án.

### 11.2. Mục 2 – Tạo dự án ASP MVC

Đã khởi tạo dự án ASP.NET Core MVC, cài đặt các công cụ và thư viện cần thiết, cấu hình Entity Framework Core sử dụng SQL Server và kiểm tra build thành công.

Đã thiết lập quản lý mã nguồn bằng Git và GitHub.

Đã tạo file .gitignore và appsettings.example.json để hỗ trợ quản lý mã nguồn và bảo mật thông tin cấu hình.

### 11.3. Mục 3 – Tạo CSDL trong Somee.com

Đã đăng ký tài khoản Somee, tạo thành công cơ sở dữ liệu SQL Server 2025 Express trên gói hosting miễn phí.

Đã tạo cơ sở dữ liệu PTUDW_87252020341 phục vụ quá trình phát triển ứng dụng.

### 11.4. Mục 4 – Kết nối CSDL và ASP MVC

Đã kết nối ứng dụng ASP.NET Core MVC với cơ sở dữ liệu PTUDW_87252020341 trên Somee, tạo migration mới và cập nhật thành công các bảng của ASP.NET Core Identity.

Đã chạy thử ứng dụng, đăng ký tài khoản người dùng mới và xác nhận email thành công.

Đã sử dụng extension SQL Server (mssql) trong Visual Studio Code để kiểm tra danh sách bảng và xác nhận dữ liệu tài khoản được lưu thành công trong cơ sở dữ liệu trên Somee.

### 11.5. Mục 5 – Tạo Model và Scaffold

Đã tạo Model Movie, Genre và các class Validation để kiểm tra dữ liệu đầu vào.

Đã bổ sung hai DbSet Movies và Genres vào ApplicationDbContext.

Đã thực hiện Scaffold thành công MoviesController và các View Create, Edit, Details, Delete, Index phục vụ chức năng quản lý phim.

Đã tạo migration Movie, cập nhật cơ sở dữ liệu và kiểm tra thành công hai bảng dbo.Genres và dbo.Movies trên Somee.

Đã khắc phục lỗi cơ sở dữ liệu chưa đồng bộ và kiểm tra trang danh sách phim hiển thị thành công.

Đã thay đổi Route mặc định thành MoviesController để hiển thị danh sách phim khi truy cập trang chủ.

### 11.6. Mục 6 – Tạo Controller cho Genre

Đã thực hiện Scaffold thành công GenresController và các View Create, Edit, Details, Delete, Index phục vụ chức năng quản lý thể loại phim.

Đã chạy thử ứng dụng, truy cập trang /Genres và tạo thành công thể loại Viễn Tưởng.

Đã kiểm tra danh sách thể loại hiển thị thành công, đáp ứng yêu cầu tạo ít nhất một Genre trước khi tạo Movie.

### 11.7. Mục 7 – Tải lên và hiển thị hình ảnh phim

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

### 11.8. Mục 8 – Chức năng giỏ hàng (Shopping Cart)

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

Đã hoàn thành chức năng giỏ hàng (Shopping Cart).

### 11.9. Mục 9 – Xử lý Checkout

Đã tạo Model ShippingDetail trong thư mục Models để lưu trữ thông tin giao hàng, bao gồm họ tên, địa chỉ, email, số điện thoại và ngày giao hàng.

Đã sử dụng Data Annotations để hỗ trợ kiểm tra tính hợp lệ của thông tin giao hàng.

Đã sử dụng kiểu dữ liệu string cho thuộc tính Mobile nhằm bảo toàn số 0 ở đầu số điện thoại.

Đã bổ sung DbSet ShippingDetails vào ApplicationDbContext.

Đã tạo migration Shipping, cập nhật cơ sở dữ liệu và kiểm tra thành công bảng dbo.ShippingDetails trên Somee.

Đã tạo View Checkout.cshtml trong thư mục Views/Movies để xây dựng biểu mẫu tiếp nhận thông tin giao hàng của khách hàng.

Đã sử dụng Tag Helpers kết hợp với cơ chế kiểm tra dữ liệu của ASP.NET Core MVC để hỗ trợ xác thực thông tin nhập vào biểu mẫu Checkout.

Đã tạo class EmailServiceNew trong thư mục Extension để hỗ trợ gửi email xác nhận đơn hàng thông qua Gmail SMTP.

Đã sử dụng MailMessage và SmtpClient để xây dựng chức năng gửi email bất đồng bộ, hỗ trợ nội dung HTML và mã hóa UTF-8.

Đã thiết lập Gmail App Password và cấu hình thông tin gửi email trong file appsettings.json.

Đã bổ sung IConfiguration vào MoviesController để truy xuất thông tin cấu hình gửi email mà không lưu trực tiếp mật khẩu trong mã nguồn xử lý nghiệp vụ.

Đã bổ sung các phương thức Checkout trong MoviesController để hiển thị biểu mẫu, tiếp nhận thông tin giao hàng, xử lý đơn hàng và lưu dữ liệu vào cơ sở dữ liệu.

Đã bổ sung chức năng gửi email xác nhận đơn hàng, bao gồm thông tin sản phẩm, tổng giá trị đơn hàng và thông tin giao hàng.

Đã bổ sung cơ chế xóa dữ liệu giỏ hàng khỏi Session sau khi hoàn thành đặt hàng.

Đã tạo View CheckoutCompleted.cshtml để hiển thị thông báo xác nhận đặt hàng thành công.

Đã chạy thử chức năng Checkout với phim 28 Years Later - 28 Năm sau: Hậu tận thế (2025), số lượng 2 sản phẩm, đơn giá 90.000 đồng và tổng giá trị đơn hàng là 180.000 đồng.

Đã kiểm tra thành công dữ liệu đơn hàng trong ba bảng dbo.ShippingDetails, dbo.HoaDons và dbo.ChiTietHoaDons trên Somee.

Đã kiểm tra và xác nhận email thông báo đặt hàng được gửi thành công đến hộp thư Gmail của khách hàng.

Đã kiểm tra thông tin giỏ hàng được đưa về 0 sau khi hoàn thành đặt hàng.

Đã ghi nhận thuộc tính ReleaseDate trong bảng ShippingDetails vẫn đang nhận giá trị ngày mặc định và sẽ được tiếp tục cải tiến trong giai đoạn hoàn thiện website.

Đã lựa chọn thương hiệu CINEVERSE – The Universe of Movies cho website kinh doanh sản phẩm phim, với thông điệp "Mỗi bộ phim, một thế giới mới".

Đã chỉnh sửa file _Layout.cshtml để thiết kế lại Header, thanh điều hướng và Footer theo phong cách điện ảnh hiện đại, cao cấp.

Đã bổ sung CSS trong file wwwroot/css/site.css để xây dựng nhận diện thương hiệu CINEVERSE với màu đen và đỏ rượu vang làm chủ đạo.

Đã thay đổi nội dung thanh điều hướng sang tiếng Việt, đồng thời giữ nguyên các chức năng tài khoản và giỏ hàng đã xây dựng.

Đã thiết kế Footer hiển thị thương hiệu CINEVERSE, năm bản quyền tự động, MSSV 87252020341, họ tên Dương Ngọc Trúc Quỳnh và lớp học phần 26C3INF50902701.

Đã kiểm tra biên dịch thành công với 5 cảnh báo và không phát sinh lỗi biên dịch.

Đã chạy thử giao diện mới trên môi trường localhost bằng HTTPS.

Đã hoàn thành chức năng Checkout, gửi email xác nhận đơn hàng và trang trí Layout theo yêu cầu đề bài.

### 11.10. Trạng thái hiện tại

Dự án đã hoàn thành các nội dung từ mục 1 đến mục 9.

Các chức năng quản lý phim, quản lý thể loại, tải hình ảnh, giỏ hàng, đặt hàng, lưu dữ liệu và gửi email xác nhận đã được triển khai.

Website đã bước đầu xây dựng nhận diện thương hiệu CINEVERSE thông qua việc thiết kế lại Header, Footer và các thành phần giao diện chung.

Dự án đang trong quá trình phát triển và sẽ tiếp tục được hoàn thiện về nội dung, giao diện, dữ liệu, chức năng, khả năng hiển thị trên thiết bị di động và triển khai lên Somee Hosting.

---

**CINEVERSE – The Universe of Movies**

*Mỗi bộ phim, một thế giới mới.*

© 2026 – 87252020341 – Dương Ngọc Trúc Quỳnh