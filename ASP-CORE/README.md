
# Bài tập cá nhân ASP.NET Core MVC

## CINEVERSE – The Universe of Movies

**Mỗi bộ phim, một thế giới mới.**

- Website trực tuyến: [CINEVERSE](https://cineverse87252020341.somee.com/)
- Mã nguồn: [GitHub – ASP-CORE](https://github.com/trrquinhh/personal-portfolio/tree/main/ASP-CORE)
- Trạng thái: Đã triển khai thành công trên Somee Hosting bằng HTTPS.

## 1. Thông tin sinh viên

- Họ và tên: Dương Ngọc Trúc Quỳnh
- MSSV: 87252020341
- Lớp học phần: 26C3INF50902701
- Học phần: Phát triển ứng dụng Web
- Giảng viên: TS. Nguyễn Mạnh Tuấn
- Trường: Đại học Kinh tế Thành phố Hồ Chí Minh (UEH)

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
- SSL/TLS – Let's Encrypt

## 3. Tiến độ thực hiện

- [x] Mục 1 – Chuẩn bị môi trường
- [x] Mục 2 – Tạo dự án ASP MVC
- [x] Mục 3 – Tạo cơ sở dữ liệu trong Somee.com
- [x] Mục 4 – Kết nối cơ sở dữ liệu và ASP MVC
- [x] Mục 5 – Tạo Model và Scaffold
- [x] Mục 6 – Tạo Controller cho Genre
- [x] Mục 7 – Tải lên và hiển thị hình ảnh phim
- [x] Mục 8 – Chức năng giỏ hàng (Shopping Cart)
- [x] Mục 9 – Xử lý Checkout
- [x] Mục 10 – Publish trang Web lên Somee
- [x] Mục 11 – Xử lý các lỗi phát sinh trong quá trình thực hiện
- [x] Mục 12 – Hoàn thiện nội dung và giao diện website
- [ ] Mục 13 – Hoàn thiện repository GitHub
- [x] Mục 14 – Hoàn thiện báo cáo
- [ ] Mục 15 – Nộp bài trên LMS

## 4. Giới thiệu website

### 4.1. Tổng quan

CINEVERSE là website thương mại điện tử kinh doanh sản phẩm phim, được xây dựng bằng ASP.NET Core MVC trong khuôn khổ bài tập cá nhân học phần Phát triển ứng dụng Web.

Website hỗ trợ người dùng khám phá phim, tìm kiếm và lựa chọn sản phẩm, quản lý giỏ hàng, thực hiện đặt hàng và nhận email xác nhận.

Hệ thống đồng thời cung cấp chức năng quản trị phim và thể loại dành riêng cho tài khoản có quyền Admin.

### 4.2. Mục tiêu dự án

- Vận dụng mô hình MVC vào phát triển ứng dụng web.
- Kết nối và quản lý dữ liệu bằng SQL Server và Entity Framework Core.
- Xây dựng các chức năng cơ bản của website thương mại điện tử.
- Tích hợp xác thực và phân quyền người dùng.
- Tích hợp chức năng gửi email.
- Cá nhân hóa giao diện và nội dung website.
- Cải thiện trải nghiệm người dùng trên máy tính và thiết bị di động.
- Thực hành quản lý mã nguồn bằng Git và GitHub.
- Triển khai ứng dụng lên môi trường hosting thực tế.

### 4.3. Phong cách thiết kế

- Thương hiệu: CINEVERSE.
- Chủ đề: Điện ảnh hiện đại, cao cấp.
- Màu sắc chủ đạo: Đen và đỏ rượu vang.
- Thông điệp: Mỗi bộ phim, một thế giới mới.
- Ngôn ngữ chính: Tiếng Việt.
- Định hướng giao diện: Trực quan, nhất quán và thân thiện với người dùng.

### 4.4. Bảng màu nhận diện thương hiệu

| Màu sắc | Mã màu tham khảo | Vai trò |
| --- | --- | --- |
| Đen | #101014 | Màu nền thương hiệu |
| Đỏ rượu vang | #801B35 | Màu chủ đạo |
| Đỏ nhấn | #D34B66 | Điểm nhấn giao diện |
| Trắng ngà | #F7F4F5 | Nội dung và chữ sáng |
| Xám nhạt | #B4ABB1 | Nội dung phụ |

## 5. Chức năng đã thực hiện

### 5.1. Quản lý tài khoản

- Đăng ký tài khoản người dùng.
- Đăng nhập và đăng xuất.
- Xác nhận tài khoản qua email.
- Gửi lại email xác nhận tài khoản.
- Quên mật khẩu và đặt lại mật khẩu qua email.
- Thay đổi mật khẩu.
- Quản lý thông tin tài khoản.
- Việt hóa các trang tài khoản và thông báo kiểm tra dữ liệu chính.
- Hỗ trợ hiển thị hoặc ẩn mật khẩu trong biểu mẫu.
- Sử dụng ASP.NET Core Identity để quản lý thông tin xác thực.

### 5.2. Phân quyền người dùng

| Chức năng | Khách chưa đăng nhập | Khách hàng | Admin |
| --- | --- | --- | --- |
| Xem danh sách phim | Có | Có | Có |
| Tìm kiếm, lọc và sắp xếp phim | Có | Có | Có |
| Xem chi tiết phim | Có | Có | Có |
| Xem danh sách và chi tiết thể loại | Có | Có | Có |
| Sử dụng giỏ hàng | Có | Có | Có |
| Đặt hàng | Có | Có | Có |
| Quản lý tài khoản cá nhân | Không | Có | Có |
| Truy cập trang quản lý phim | Không | Không | Có |
| Thêm, sửa và xóa phim | Không | Không | Có |
| Thêm, sửa và xóa thể loại | Không | Không | Có |

Hệ thống sử dụng ASP.NET Core Identity Roles và thuộc tính Authorize để kiểm soát quyền truy cập các chức năng quản trị.

Các nút quản trị được hiển thị phù hợp với quyền của người dùng. Khi truy cập chức năng không được cấp quyền, hệ thống chuyển hướng đến trang đăng nhập hoặc trang từ chối truy cập.

### 5.3. Quản lý phim

- Hiển thị danh sách phim dưới dạng lưới.
- Hiển thị trang quản lý phim dưới dạng bảng.
- Thêm phim mới.
- Chỉnh sửa thông tin phim.
- Xem chi tiết phim.
- Xóa phim chưa phát sinh chi tiết hóa đơn.
- Kiểm tra tính hợp lệ của dữ liệu.
- Hiển thị poster, thể loại, giá bán, ngày khởi chiếu và xếp hạng.
- Hỗ trợ xếp hạng bằng giá trị thập phân.
- Sử dụng URL thân thiện cho trang chi tiết phim.
- Hỗ trợ thêm nhanh thể loại khi tạo phim.

### 5.4. Tìm kiếm, lọc và sắp xếp phim

- Tìm kiếm phim theo tên.
- Lọc phim theo thể loại.
- Lọc phim theo năm khởi chiếu.
- Lọc phim theo khoảng giá.
- Lọc phim theo mức đánh giá.
- Sắp xếp danh sách phim.
- Áp dụng và xóa bộ lọc.
- Hiển thị số lượng phim tương ứng với kết quả.

### 5.5. Quản lý thể loại

- Hiển thị danh sách thể loại phim.
- Xem chi tiết thể loại.
- Thêm thể loại mới.
- Chỉnh sửa thể loại.
- Xóa thể loại theo điều kiện dữ liệu.
- Liên kết phim với thể loại tương ứng.
- Giới hạn chức năng thêm, sửa và xóa cho tài khoản Admin.

### 5.6. Quản lý hình ảnh

- Tải hình ảnh phim từ máy tính.
- Tạo tên file hình ảnh tự động.
- Kiểm tra định dạng hình ảnh tải lên.
- Lưu hình ảnh trong thư mục wwwroot/images.
- Lưu đường dẫn hình ảnh vào cơ sở dữ liệu.
- Sử dụng hình ảnh mặc định khi chưa có poster.
- Giữ nguyên hình ảnh hiện tại khi chỉnh sửa phim mà không chọn ảnh mới.
- Hiển thị poster phim trực tiếp trên website.

### 5.7. Giỏ hàng

- Thêm phim vào giỏ hàng.
- Lựa chọn và cập nhật số lượng sản phẩm.
- Hiển thị đơn giá và thành tiền.
- Tính tổng giá trị giỏ hàng.
- Xóa sản phẩm khỏi giỏ hàng.
- Lưu thông tin giỏ hàng bằng Session.
- Hiển thị thông tin tóm tắt giỏ hàng trên thanh điều hướng.
- Đồng bộ số lượng và tổng tiền giữa giỏ hàng và thanh điều hướng.
- Vô hiệu hóa nút thanh toán khi giỏ hàng trống.
- Kiểm soát truy cập trực tiếp vào trang thanh toán khi không có đơn hàng hợp lệ.
- Tiếp tục mua sắm hoặc chuyển đến trang đặt hàng.

### 5.8. Mua ngay và đặt hàng (Checkout)

- Hỗ trợ chức năng Mua ngay độc lập với giỏ hàng thông thường.
- Hiển thị biểu mẫu nhập thông tin giao hàng.
- Kiểm tra tính hợp lệ của dữ liệu khách hàng.
- Hiển thị thông tin sản phẩm và tổng giá trị đơn hàng.
- Tiếp nhận và xử lý thông tin đặt hàng.
- Lưu thông tin giao hàng vào cơ sở dữ liệu.
- Lưu hóa đơn và chi tiết hóa đơn.
- Ghi nhận mã tài khoản đối với khách hàng đã đăng nhập.
- Hỗ trợ đặt hàng khi chưa đăng nhập.
- Ghi nhận thời điểm lập đơn hàng.
- Hiển thị thông báo đặt hàng thành công.
- Xóa dữ liệu giỏ hàng tương ứng sau khi hoàn thành đặt hàng.

### 5.9. Gửi email

- Tích hợp Gmail SMTP.
- Sử dụng Gmail App Password để xác thực.
- Gửi email xác nhận tài khoản.
- Gửi email hỗ trợ đặt lại mật khẩu.
- Gửi email xác nhận đơn hàng tự động.
- Hiển thị thông tin sản phẩm và tổng giá trị đơn hàng trong email.
- Cung cấp thông tin giao hàng trong nội dung email xác nhận đơn hàng.
- Hỗ trợ nội dung HTML và mã hóa UTF-8.
- Xử lý ngoại lệ trong quá trình gửi email.

### 5.10. Giao diện và trải nghiệm người dùng

- Xây dựng nhận diện thương hiệu CINEVERSE.
- Thiết kế lại Header và Footer.
- Sử dụng màu đen và đỏ rượu vang làm chủ đạo.
- Việt hóa các nội dung chính trên website.
- Đồng bộ giao diện trang phim, thể loại, tài khoản, giỏ hàng và thanh toán.
- Cải thiện bố cục, màu sắc, kiểu chữ và nút bấm.
- Hỗ trợ giao diện Responsive trên máy tính và thiết bị di động.
- Thiết kế trang từ chối truy cập bằng tiếng Việt.
- Hiển thị MSSV, họ tên và lớp học phần tại Footer.
- Sử dụng năm bản quyền tự động.

### 5.11. Nội dung website

Website đã được bổ sung 12 sản phẩm phim và 5 thể loại.

Các thể loại phim:

- Khoa học viễn tưởng.
- Hành động.
- Tâm lý – Xã hội.
- Kinh dị.
- Tội phạm – Trinh thám.

Các sản phẩm được bổ sung poster, tên phim, nội dung mô tả, thể loại, ngày khởi chiếu, giá bán và xếp hạng phù hợp với dữ liệu minh họa của bài tập.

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
- Một tài khoản có thể được gán nhiều vai trò.
- Một vai trò có thể được gán cho nhiều tài khoản.
- Hóa đơn của khách hàng đã đăng nhập được ghi nhận mã tài khoản thông qua thuộc tính MaKhachHang.

### 6.4. Quản lý dữ liệu

Cấu trúc cơ sở dữ liệu được quản lý thông qua Entity Framework Core Migration.

Các migration đã thực hiện:

- InitialCreate
- Movie
- HoaDon
- Shipping
- UpdateCustomerId

Migration UpdateCustomerId được bổ sung để điều chỉnh kiểu dữ liệu của MaKhachHang, phù hợp với mã tài khoản của ASP.NET Core Identity.

Dữ liệu được lưu trữ tập trung trên SQL Server của Somee. Ứng dụng trên localhost và ứng dụng đã triển khai sử dụng cơ sở dữ liệu trực tuyến được cấu hình tương ứng.

## 7. Mã nguồn và cấu trúc dự án

### 7.1. Mã nguồn dự án

[87252020341_DuongNgocTrucQuynh](./SourceCode/MvcMovie_Core/87252020341_DuongNgocTrucQuynh)

### 7.2. Repository GitHub

- Repository: personal-portfolio.
- Nhánh phát triển: main.
- Thư mục bài tập: ASP-CORE.

[Truy cập repository GitHub](https://github.com/trrquinhh/personal-portfolio)

[Truy cập thư mục bài tập ASP-CORE](https://github.com/trrquinhh/personal-portfolio/tree/main/ASP-CORE)

### 7.3. Cấu trúc thư mục bài tập khi hoàn thiện

```text
ASP-CORE/
├── README.md
├── Report/
│   ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
│   └── images/
└── SourceCode/
    └── MvcMovie_Core/
        └── 87252020341_DuongNgocTrucQuynh/
            ├── Areas/
            │   └── Identity/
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
            ├── appsettings.example.json
            └── 87252020341_DuongNgocTrucQuynh.csproj
```

### 7.4. Vai trò các thành phần

| Thành phần | Vai trò |
| --- | --- |
| Report | Lưu báo cáo và hình ảnh minh chứng |
| Areas/Identity | Quản lý giao diện và chức năng tài khoản |
| Controllers | Tiếp nhận yêu cầu và xử lý nghiệp vụ |
| Models | Định nghĩa cấu trúc dữ liệu |
| Views | Xây dựng giao diện người dùng |
| Data | Quản lý kết nối và truy xuất cơ sở dữ liệu |
| Extension | Chứa các lớp hỗ trợ Session, gửi email và Việt hóa Identity |
| Migrations | Quản lý thay đổi cấu trúc cơ sở dữ liệu |
| Properties | Chứa cấu hình khởi chạy dự án |
| wwwroot | Lưu trữ CSS, JavaScript, hình ảnh và thư viện |
| Program.cs | Cấu hình dịch vụ và khởi tạo ứng dụng |
| appsettings.example.json | Cung cấp cấu hình ứng dụng mẫu |
| .csproj | Quản lý cấu hình dự án và các thư viện phụ thuộc |

## 8. Cấu hình và hướng dẫn chạy dự án

### 8.1. Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio Code.
- C# Extension hoặc C# Dev Kit.
- SQL Server hoặc cơ sở dữ liệu SQL Server trực tuyến.
- Entity Framework Core CLI tương thích.
- Git.

### 8.2. Tải mã nguồn

```bash
git clone https://github.com/trrquinhh/personal-portfolio.git
```

Di chuyển đến thư mục dự án:

```bash
cd personal-portfolio/ASP-CORE/SourceCode/MvcMovie_Core/87252020341_DuongNgocTrucQuynh
```

### 8.3. Cấu hình cơ sở dữ liệu

Sao chép file appsettings.example.json thành appsettings.json.

Cập nhật chuỗi kết nối SQL Server phù hợp trong phần ConnectionStrings.

Cấu trúc cấu hình tham khảo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  }
}
```

Không sử dụng thông tin kết nối mẫu để truy cập cơ sở dữ liệu thực tế.

### 8.4. Cấu hình gửi email

Bổ sung thông tin tài khoản Gmail và App Password trong phần Email của file appsettings.json.

```json
{
  "Email": {
    "Address": "your-email@example.com",
    "AppPassword": "YOUR_APP_PASSWORD"
  }
}
```

Thông tin tài khoản, mật khẩu và chuỗi kết nối thực tế không được đưa lên GitHub.

### 8.5. Khôi phục thư viện

```bash
dotnet restore
```

### 8.6. Cập nhật cơ sở dữ liệu

Sau khi cấu hình chuỗi kết nối phù hợp, thực hiện lệnh sau nếu cơ sở dữ liệu chưa được cập nhật migration:

```bash
dotnet ef database update
```

Chỉ thực hiện trên cơ sở dữ liệu mà người chạy dự án có quyền quản lý.

### 8.7. Biên dịch dự án

```bash
dotnet build
```

### 8.8. Chạy ứng dụng

Khởi chạy ứng dụng bằng HTTPS:

```bash
dotnet run --launch-profile https
```

Địa chỉ truy cập trên môi trường localhost:

- HTTPS: https://localhost:7276
- HTTP: http://localhost:5253

Ưu tiên sử dụng HTTPS trong quá trình phát triển và kiểm thử.

### 8.9. Publish ứng dụng

```bash
dotnet publish -c Release -o ./publish
```

Sau khi publish thành công, nén các file và thư mục bên trong thư mục publish để chuẩn bị triển khai lên hosting.

Không đưa thư mục publish hoặc file nén chứa thông tin cấu hình thực tế lên GitHub.

### 8.10. Triển khai website

- Nền tảng triển khai: Somee Hosting.
- Trạng thái: Đã triển khai thành công.
- Cơ sở dữ liệu: SQL Server trên Somee.
- Chứng chỉ SSL: Let's Encrypt.
- Giao thức truy cập ưu tiên: HTTPS.

Website trực tuyến:

**https://cineverse87252020341.somee.com/**

Ứng dụng đã được publish và tải lên Somee Hosting. Các file cần thiết, thư mục wwwroot và web.config được triển khai tại thư mục gốc của website.

Chứng chỉ SSL đã được cấp và cấu hình HTTPS Binding trên Somee. Trình duyệt xác nhận kết nối HTTPS an toàn tại thời điểm kiểm tra.

### 8.11. Tài khoản kiểm tra dành cho giảng viên

Tài khoản Admin phục vụ việc kiểm tra các chức năng quản trị được cung cấp riêng thông qua nội dung nộp bài trên LMS.

Thông tin đăng nhập không được công khai trong README hoặc mã nguồn GitHub.

Khi chạy dự án với cơ sở dữ liệu mới, cần thiết lập vai trò Admin và gán vai trò cho tài khoản quản trị phù hợp.

## 9. Bảo mật thông tin

Trong quá trình phát triển và triển khai dự án, các biện pháp bảo mật sau đã được áp dụng:

- Không công khai chuỗi kết nối cơ sở dữ liệu thực tế.
- Không công khai tài khoản và mật khẩu SQL Server.
- Không công khai Gmail App Password.
- Không lưu trực tiếp mật khẩu trong mã nguồn xử lý nghiệp vụ.
- Sử dụng IConfiguration để truy xuất thông tin cấu hình.
- Sử dụng appsettings.example.json làm file cấu hình mẫu.
- Sử dụng .gitignore để loại trừ appsettings.json chứa thông tin xác thực thực tế.
- Không đưa thư mục bin, obj và bản publish lên GitHub.
- Sử dụng ASP.NET Core Identity để quản lý xác thực người dùng.
- Yêu cầu xác nhận tài khoản trước khi đăng nhập.
- Bật cơ chế ghi nhận đăng nhập thất bại phục vụ khóa tài khoản.
- Phân quyền Admin đối với các chức năng quản trị.
- Kiểm soát quyền truy cập tại Controller.
- Kiểm tra tính hợp lệ của dữ liệu đầu vào.
- Sử dụng cơ chế chống giả mạo yêu cầu trong các biểu mẫu phù hợp.
- Sử dụng phương thức POST cho các thao tác thay đổi dữ liệu giỏ hàng.
- Kiểm soát truy cập trang thanh toán khi không có đơn hàng hợp lệ.
- Hạn chế xóa phim đã phát sinh chi tiết hóa đơn tại tầng ứng dụng.
- Cấu hình HTTPS và chứng chỉ SSL cho website trực tuyến.
- Kiểm tra các file thay đổi trước khi commit và push.
- Che thông tin nhạy cảm trong ảnh minh chứng và báo cáo.
- Không sử dụng thông tin cá nhân hoặc thông tin thanh toán thực tế của người khác để kiểm thử.

## 10. Hạn chế và định hướng hoàn thiện

### 10.1. Hạn chế hiện tại

- Website được xây dựng trong phạm vi bài tập cá nhân, chưa phải hệ thống thương mại điện tử hoàn chỉnh phục vụ hoạt động kinh doanh thực tế.
- Chưa tích hợp cổng thanh toán trực tuyến.
- Chưa xây dựng đầy đủ chức năng quản lý lịch sử đơn hàng dành cho khách hàng.
- Chưa xây dựng hệ thống thống kê doanh thu chuyên sâu.
- Xếp hạng phim được quản lý dưới dạng dữ liệu sản phẩm, chưa tích hợp hệ thống đánh giá trực tiếp từ khách hàng.
- Chưa lưu riêng đơn giá tại thời điểm mua trong từng chi tiết hóa đơn.
- Một số trang tài khoản phụ trợ chưa được Việt hóa toàn bộ.
- Chưa thực hiện kiểm thử bảo mật và hiệu năng chuyên sâu.
- Website sử dụng gói hosting miễn phí nên còn giới hạn về tài nguyên và hiển thị quảng cáo của nhà cung cấp.
- Chứng chỉ SSL cần được gia hạn thủ công theo thời hạn của nhà cung cấp.
- Dự án biên dịch thành công, không có lỗi (0 Error). Tuy nhiên, vẫn còn cảnh báo bảo mật mức độ thấp (NU1901) liên quan đến hai thư viện phụ thuộc NuGet.Packaging và NuGet.Protocol phiên bản 6.12.1.

### 10.2. Định hướng phát triển

- Tích hợp cổng thanh toán trực tuyến.
- Xây dựng chức năng theo dõi lịch sử và trạng thái đơn hàng.
- Hoàn thiện chức năng quản lý hóa đơn.
- Lưu đơn giá tại thời điểm đặt hàng để bảo toàn dữ liệu lịch sử.
- Bổ sung hệ thống đánh giá và nhận xét phim.
- Xây dựng danh sách phim yêu thích.
- Phát triển hệ thống gợi ý phim phù hợp với người dùng.
- Bổ sung chức năng thống kê doanh thu và báo cáo quản trị.
- Tiếp tục tối ưu hiệu năng, khả năng hiển thị và bảo mật.
- Hoàn thiện các nội dung Việt hóa còn lại.
- Duy trì và gia hạn chứng chỉ SSL định kỳ.

## 11. Kết quả thực hiện

### 11.1. Kết quả đạt được

Dự án đã hoàn thành các chức năng chính của website thương mại điện tử theo phạm vi bài tập cá nhân, bao gồm quản lý phim, quản lý thể loại, tải hình ảnh, quản lý tài khoản, giỏ hàng, đặt hàng, lưu dữ liệu và gửi email xác nhận.

Website đã được cá nhân hóa theo thương hiệu CINEVERSE với phong cách điện ảnh hiện đại, sử dụng màu đen và đỏ rượu vang làm chủ đạo.

Các nội dung bổ sung đã thực hiện:

- Hoàn thiện dữ liệu với 12 phim và 5 thể loại.
- Việt hóa các giao diện và thông báo chính.
- Bổ sung chức năng tìm kiếm, lọc và sắp xếp phim.
- Cải thiện trải nghiệm sử dụng trên máy tính và thiết bị di động.
- Hoàn thiện chức năng tài khoản và gửi email.
- Bổ sung chức năng Mua ngay.
- Cải thiện tính nhất quán của dữ liệu giỏ hàng và hóa đơn.
- Bổ sung phân quyền Admin và kiểm soát truy cập.
- Triển khai thành công website trên Somee Hosting.
- Cấu hình chứng chỉ SSL và truy cập website bằng HTTPS.

### 11.2. Kiểm thử

Các nhóm chức năng đã được kiểm tra trong quá trình phát triển:

- Biên dịch và khởi chạy ứng dụng.
- Kết nối cơ sở dữ liệu SQL Server.
- Hiển thị danh sách phim và poster.
- Tìm kiếm, lọc và sắp xếp phim.
- Quản lý phim và thể loại.
- Đăng ký, đăng nhập và đăng xuất.
- Xác nhận tài khoản và đặt lại mật khẩu.
- Phân quyền người dùng.
- Thêm, cập nhật và xóa sản phẩm trong giỏ hàng.
- Đặt hàng và lưu dữ liệu hóa đơn.
- Gửi email xác nhận.
- Hiển thị giao diện trên máy tính và thiết bị di động.
- Truy cập website trực tuyến bằng HTTPS.

### 11.3. Khó khăn và cách xử lý

| Khó khăn | Cách xử lý |
| --- | --- |
| Phiên bản .NET SDK ban đầu chưa phù hợp | Cài đặt và sử dụng .NET 10 SDK |
| Model và cơ sở dữ liệu chưa đồng bộ | Tạo và cập nhật Entity Framework Core Migration |
| Giao diện và thông báo còn sử dụng tiếng Anh | Việt hóa các View, biểu mẫu và thông báo chính |
| Dữ liệu thời gian giao hàng nhận giá trị mặc định | Bổ sung xử lý ghi nhận thời gian khi đặt hàng |
| Hóa đơn chưa ghi nhận mã tài khoản khách hàng | Điều chỉnh MaKhachHang và cập nhật migration |
| Chức năng quản trị chưa giới hạn quyền truy cập | Tích hợp Identity Roles và Authorize |
| Giỏ hàng trống vẫn có thể truy cập trang thanh toán | Bổ sung điều kiện kiểm tra giỏ hàng và đơn hàng |
| Website ban đầu chỉ hỗ trợ HTTP | Cấp chứng chỉ Let's Encrypt và cấu hình HTTPS Binding |

### 11.4. Kết luận

Thông qua quá trình thực hiện bài tập, sinh viên đã vận dụng kiến thức về ASP.NET Core MVC, Entity Framework Core, SQL Server, ASP.NET Core Identity và các công nghệ phát triển giao diện để xây dựng website thương mại điện tử.

Quá trình thực hiện giúp củng cố kiến thức về lập trình web, thiết kế cơ sở dữ liệu, xử lý nghiệp vụ, xác thực, phân quyền, quản lý mã nguồn và triển khai ứng dụng trên môi trường hosting thực tế.

CINEVERSE đã được triển khai trực tuyến và có thể truy cập thông qua địa chỉ website public bằng HTTPS.

---

**CINEVERSE – The Universe of Movies**

*Mỗi bộ phim, một thế giới mới.*

[Truy cập website CINEVERSE](https://cineverse87252020341.somee.com/)

© 2026 – 87252020341 – Dương Ngọc Trúc Quỳnh
