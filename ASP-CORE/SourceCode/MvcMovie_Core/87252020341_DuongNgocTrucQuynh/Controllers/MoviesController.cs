#nullable enable annotations
using System.Security.Claims;
using _87252020341_DuongNgocTrucQuynh.Extension;
using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _87252020341_DuongNgocTrucQuynh.Data;
using _87252020341_DuongNgocTrucQuynh.Models;

namespace _87252020341_DuongNgocTrucQuynh.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu file ảnh vào wwwroot/images
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;

            using var stream = System.IO.File.Create(
                Path.Combine(folder, fileName));

            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchString,
            int? genreId,
            int? year,
            string? priceRange,
            double? minRating,
            string? sortOrder)
        {
            var movies = await GetFilteredMoviesAsync(
                searchString,
                genreId,
                year,
                priceRange,
                minRating,
                sortOrder);

            return View(movies);
        }

        // GET: Movies/Manage
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Manage(
            string? searchString,
            int? genreId,
            int? year,
            string? priceRange,
            double? minRating,
            string? sortOrder)
        {
            var movies = await GetFilteredMoviesAsync(
                searchString,
                genreId,
                year,
                priceRange,
                minRating,
                sortOrder);

            return View(movies);
        }

        // Tìm kiếm, lọc và sắp xếp danh sách phim
        private async Task<List<Movie>> GetFilteredMoviesAsync(
            string? searchString,
            int? genreId,
            int? year,
            string? priceRange,
            double? minRating,
            string? sortOrder)
        {
            var movies = _context.Movies
                .Include(m => m.GenreObj)
                .AsNoTracking()
                .AsQueryable();

            // Tìm kiếm theo tên phim
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                movies = movies.Where(m =>
                    m.Title.Contains(searchString));
            }

            // Lọc theo thể loại
            if (genreId.HasValue)
            {
                movies = movies.Where(m =>
                    m.GenreID == genreId.Value);
            }

            // Lọc theo năm phát hành
            if (year.HasValue)
            {
                movies = movies.Where(m =>
                    m.ReleaseDate.Year == year.Value);
            }

            // Lọc theo khoảng giá
            movies = priceRange switch
            {
                "under100" => movies.Where(m =>
                    m.Price < 100000m),

                "100to150" => movies.Where(m =>
                    m.Price >= 100000m &&
                    m.Price <= 150000m),

                "over150" => movies.Where(m =>
                    m.Price > 150000m),

                _ => movies
            };

            // Lọc theo điểm đánh giá
            if (minRating.HasValue &&
                minRating.Value >= 1 &&
                minRating.Value <= 5)
            {
                movies = movies.Where(m =>
                    m.Rated >= minRating.Value);
            }

            // Sắp xếp
            movies = sortOrder switch
            {
                "oldest" => movies.OrderBy(m => m.ReleaseDate),

                "priceAsc" => movies.OrderBy(m => m.Price),

                "priceDesc" => movies.OrderByDescending(m => m.Price),

                "ratingDesc" => movies.OrderByDescending(m => m.Rated),

                "titleAsc" => movies.OrderBy(m => m.Title),

                "titleDesc" => movies.OrderByDescending(m => m.Title),

                _ => movies.OrderByDescending(m => m.ReleaseDate)
            };

            // Dữ liệu cho bộ lọc
            ViewBag.Genres = new SelectList(
                await _context.Genres
                    .AsNoTracking()
                    .OrderBy(g => g.Name)
                    .ToListAsync(),
                "ID",
                "Name",
                genreId);

            ViewBag.Years = new SelectList(
                await _context.Movies
                    .Select(m => m.ReleaseDate.Year)
                    .Distinct()
                    .OrderByDescending(y => y)
                    .ToListAsync(),
                year);

            // Giữ lại các tiêu chí đã chọn
            ViewBag.SearchString = searchString;
            ViewBag.SelectedGenre = genreId;
            ViewBag.SelectedYear = year;
            ViewBag.PriceRange = priceRange;
            ViewBag.MinRating = minRating;
            ViewBag.SortOrder = sortOrder;

            return await movies.ToListAsync();
        }

        // GET: Movies/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(
            int? id,
            string slug = null,
            bool fromManage = false)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            // Tạo slug từ tên phim
            string movieSlug = GenerateMovieSlug(movie.Title);

            // Chuyển URL cũ sang URL có tên phim
            if (slug != movieSlug)
            {
                return RedirectToRoute("movie-details", new
                {
                    id = movie.ID,
                    slug = movieSlug,
                    fromManage = fromManage ? "true" : null
                });
            }

            return View(movie);
        }

        // Chuẩn hóa tên phim cho URL
        private static string GenerateMovieSlug(string title)
        {
            string normalized = title
                .ToLowerInvariant()
                .Replace("đ", "d")
                .Normalize(System.Text.NormalizationForm.FormD);

            string slug = System.Text.RegularExpressions.Regex.Replace(
                normalized, @"\p{Mn}", "");

            slug = System.Text.RegularExpressions.Regex.Replace(
                slug, @"[^a-z0-9]+", "-");

            slug = slug.Trim('-');

            return string.IsNullOrEmpty(slug) ? "phim" : slug;
        }

        // Kiểm tra dữ liệu bổ sung của biểu mẫu phim
        private void ValidateMovieForm(Movie movie)
        {
            if (movie.PictureUpload != null)
            {
                var extension = Path.GetExtension(
                    movie.PictureUpload.FileName).ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".gif", ".webp"
                };

                if (movie.PictureUpload.Length == 0 ||
                    !allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        nameof(Movie.PictureUpload),
                        "Vui lòng chọn ảnh JPG, JPEG, PNG, GIF hoặc WEBP hợp lệ.");
                }
            }

            if (movie.Price > 9999999999999999.99m)
            {
                ModelState.AddModelError(
                    nameof(Movie.Price),
                    "Giá bán vượt quá giới hạn lưu trữ.");
            }

            if (!double.IsFinite(movie.Rated))
            {
                ModelState.AddModelError(
                    nameof(Movie.Rated),
                    "Đánh giá phim phải từ 1 đến 5 sao.");
            }

            TranslateMovieFieldError(
                nameof(Movie.Price),
                "Vui lòng nhập giá bán hợp lệ, từ 5.000 VNĐ trở lên và không vượt quá giới hạn lưu trữ.");

            TranslateMovieFieldError(
                nameof(Movie.Rated),
                "Đánh giá phim phải từ 1 đến 5 sao.");

            TranslateMovieFieldError(
                nameof(Movie.ReleaseDate),
                "Ngày khởi chiếu phải là ngày hợp lệ trong tương lai.");
        }

        private void TranslateMovieFieldError(
            string fieldName, string message)
        {
            if (ModelState.TryGetValue(fieldName, out var entry) &&
                entry.Errors.Count > 0)
            {
                entry.Errors.Clear();
                ModelState.AddModelError(fieldName, message);
            }
        }

        // Thêm nhanh thể loại từ biểu mẫu phim
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGenreQuick(string name)
        {
            name = name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên thể loại."
                });
            }

            var genre = new Genre
            {
                Name = name
            };

            if (!TryValidateModel(genre))
            {
                return BadRequest(new
                {
                    message = "Tên thể loại không hợp lệ. Vui lòng kiểm tra lại."
                });
            }

            var normalizedName = name.ToUpper();

            var exists = await _context.Genres
                .AnyAsync(x => x.Name.ToUpper() == normalizedName);

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Thể loại này đã tồn tại."
                });
            }

            _context.Genres.Add(genre);

            await _context.SaveChangesAsync();

            return Json(new
            {
                id = genre.ID,
                name = genre.Name,
                message = "Thêm thể loại thành công."
            });
        }

        // GET: Movies/Create
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["GenreID"] =
                new SelectList(_context.Genres, "ID", "Name");

            return View(new Movie());
        }

        // POST: Movies/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            ValidateMovieForm(movie);

            if (ModelState.IsValid)
            {
                // Đồng bộ mã thể loại và khóa ngoại
                movie.GenreID = int.Parse(movie.Genre);

                movie.PicturePath =
                    await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/no-image.jpg";

                _context.Add(movie);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Manage));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.Genre);

            return View(movie);
        }

        // GET: Movies/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            // Ưu tiên mã thể loại đang liên kết trong CSDL
            movie.Genre = movie.GenreID?.ToString() ?? movie.Genre;

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.Genre);

            return View(movie);
        }

        // POST: Movies/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            var existingMovie = await _context.Movies.FindAsync(id);

            if (existingMovie == null)
            {
                return NotFound();
            }

            // Giữ lại đường dẫn poster đang lưu trong CSDL
            movie.PicturePath = existingMovie.PicturePath;

            ValidateMovieForm(movie);

            if (ModelState.IsValid)
            {
                try
                {
                    existingMovie.Title = movie.Title;
                    existingMovie.Summary = movie.Summary;
                    existingMovie.ReleaseDate = movie.ReleaseDate;
                    existingMovie.Genre = movie.Genre;
                    existingMovie.GenreID = int.Parse(movie.Genre);
                    existingMovie.Price = movie.Price;
                    existingMovie.Rated = movie.Rated;

                    var newPath =
                        await SaveImageAsync(movie.PictureUpload);

                    if (newPath != null)
                    {
                        existingMovie.PicturePath = newPath;
                    }
                    else if (string.IsNullOrEmpty(existingMovie.PicturePath))
                    {
                        existingMovie.PicturePath = "/images/no-image.jpg";
                    }

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Manage));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(id))
                    {
                        return NotFound();
                    }

                    throw;
                }
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.Genre);

            return View(movie);
        }

        // GET: Movies/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            // Bảo vệ lịch sử hóa đơn
            bool hasOrders = await _context.ChiTietHoaDons
                .AnyAsync(x => x.MaMovie == id);

            if (hasOrders)
            {
                return BadRequest(
                    "Không thể xóa phim đã phát sinh hóa đơn.");
            }

            _context.Movies.Remove(movie);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Manage));
        }

        // Hiển thị giỏ hàng
        [HttpGet]
        public IActionResult Cart()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            return View("AddToCart", hoaDon);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id, int quantity = 1)
        {
            if (quantity < 1 || quantity > 99)
            {
                TempData["CartError"] = "Số lượng phải từ 1 đến 99.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon")
                         ?? new HoaDon();

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == id);

            if (chiTietHoaDon == null)
            {
                hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = id,
                    MovieObj = movie,
                    SoLuong = quantity
                });
            }
            else
            {
                if (chiTietHoaDon.SoLuong + quantity > 99)
                {
                    TempData["CartError"] =
                        "Tổng số lượng của mỗi phim trong giỏ hàng không được vượt quá 99.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                chiTietHoaDon.SoLuong += quantity;
                chiTietHoaDon.MovieObj = movie;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            TempData["CartSuccess"] =
                $"Đã thêm {quantity} sản phẩm vào giỏ hàng.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // Mua ngay
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyNow(int id, int quantity = 1)
        {
            if (quantity < 1 || quantity > 99)
            {
                TempData["CartError"] = "Số lượng phải từ 1 đến 99.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            var hoaDon = new HoaDon();

            hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = id,
                MovieObj = movie,
                SoLuong = quantity
            });

            hoaDon.TongTien = movie.Price * quantity;

            HttpContext.Session.Set<HoaDon>("BuyNowHoaDon", hoaDon);

            return RedirectToAction(nameof(Checkout), new
            {
                buyNow = true
            });
        }

        // Hủy mua ngay
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelBuyNow()
        {
            HttpContext.Session.Remove("BuyNowHoaDon");

            return RedirectToAction(nameof(Index));
        }

        // Cập nhật số lượng sản phẩm trong giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCartQuantity(int id, int quantity)
        {
            if (!ModelState.IsValid ||
                quantity < 1 || quantity > 99)
            {
                return BadRequest(new
                {
                    message = "Số lượng phải từ 1 đến 99."
                });
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            var chiTiet = hoaDon?.ChiTietHoaDons?
                .FirstOrDefault(x => x.MaMovie == id);

            if (chiTiet == null)
            {
                return BadRequest(new
                {
                    message = "Không tìm thấy sản phẩm trong giỏ hàng."
                });
            }

            chiTiet.SoLuong = quantity;

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            var culture = System.Globalization.CultureInfo
                .GetCultureInfo("vi-VN");

            return Json(new
            {
                quantity = chiTiet.SoLuong,

                lineTotal = (chiTiet.SoLuong * chiTiet.MovieObj.Price)
                    .ToString("N0", culture) + " ₫",

                total = hoaDon.TongTien
                    .ToString("N0", culture) + " ₫",

                totalQuantity = hoaDon.ChiTietHoaDons
                    .Sum(x => x.SoLuong)
            });
        }

        // Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromCart(int maMovies)
        {
            // Lấy giỏ hàng từ Session
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra giỏ hàng có tồn tại hay không
            if (hoaDon?.ChiTietHoaDons == null)
            {
                return RedirectToAction(nameof(Cart));
            }

            // Tìm sản phẩm cần xóa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == maMovies);

            // Xóa sản phẩm nếu tồn tại
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            // Cập nhật giỏ hàng trong Session
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return RedirectToAction(nameof(Cart));
        }

        // Hiển thị trang thanh toán
        [HttpGet]
        public ActionResult Checkout(bool buyNow = false)
        {
            var sessionKey = buyNow ? "BuyNowHoaDon" : "HoaDon";

            var hoaDon = HttpContext.Session.Get<HoaDon>(sessionKey);

            if (hoaDon?.ChiTietHoaDons?.Any() != true)
            {
                return buyNow
                    ? RedirectToAction(nameof(Index))
                    : RedirectToAction(nameof(Cart));
            }

            ViewBag.BuyNow = buyNow;
            ViewBag.CheckoutOrder = hoaDon;

            return View(new ShippingDetail());
        }

        // Xử lý thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(
            ShippingDetail detail,
            bool buyNow = false)
        {
            var sessionKey = buyNow ? "BuyNowHoaDon" : "HoaDon";

            var hoaDon = HttpContext.Session.Get<HoaDon>(sessionKey);

            if (hoaDon?.ChiTietHoaDons?.Any() != true)
            {
                return buyNow
                    ? RedirectToAction(nameof(Index))
                    : RedirectToAction(nameof(Cart));
            }

            ViewBag.BuyNow = buyNow;
            ViewBag.CheckoutOrder = hoaDon;

            if (!ModelState.IsValid)
            {
                return View(detail);
            }

            // Kiểm tra lại sản phẩm và giá từ CSDL
            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                var movie = await _context.Movies.FindAsync(ct.MaMovie);

                if (movie == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Một sản phẩm trong đơn hàng không còn tồn tại.");

                    return View(detail);
                }

                if (ct.SoLuong < 1 || ct.SoLuong > 99)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Số lượng sản phẩm không hợp lệ.");

                    return View(detail);
                }

                ct.MovieObj = movie;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            // Lưu đơn hàng vào CSDL Somee
            var order = new HoaDon
            {
                NgayLap = DateTime.UtcNow.AddHours(7),
                TongTien = hoaDon.TongTien
            };

            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = ct.MaMovie,
                    SoLuong = ct.SoLuong
                });
            }

            order.MaKhachHang =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.HoaDons.Add(order);

            detail.ReleaseDate = order.NgayLap;

            _context.ShippingDetails.Add(detail);

            await _context.SaveChangesAsync();

            // Chỉ xóa Session của đơn hàng vừa thanh toán
            HttpContext.Session.Remove(sessionKey);

            // Soạn email xác nhận đơn hàng
            var culture =
                System.Globalization.CultureInfo.GetCultureInfo("vi-VN");

            var orderDate = order.NgayLap.ToString(
                "dd/MM/yyyy - HH:mm", culture);

            Func<string, string> enc =
                System.Net.WebUtility.HtmlEncode;

            StringBuilder body = new StringBuilder()

                .AppendLine(
                    "<div style='font-family: Times New Roman, serif; " +
                    "font-size: 18px; line-height: 1.6; color: #222222;'>")

                .AppendLine(
                    "<h2 style='color: #801b35; font-size: 26px;'>" +
                    "CINEVERSE</h2>")

                .AppendLine("<h3>Xác nhận đơn hàng</h3>")

                .AppendLine($"<p>Xin chào {enc(detail.Name)},</p>")

                .AppendLine(
                    "<p>Cảm ơn bạn đã lựa chọn CINEVERSE. " +
                    "Đơn hàng của bạn đã được tiếp nhận thành công.</p>")

                .AppendLine(
                    $"<p><strong>Ngày đặt hàng:</strong> {orderDate}</p>")

                .AppendLine("<hr />")

                .AppendLine("<h3>Chi tiết đơn hàng</h3>")

                .AppendLine("<ul>");

            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                var subtotal = ct.MovieObj.Price * ct.SoLuong;

                body.AppendLine(
                    $"<li><strong>{enc(ct.MovieObj.Title)}</strong><br/>" +
                    $"Số lượng: {ct.SoLuong}<br/>" +
                    $"Đơn giá: {ct.MovieObj.Price.ToString("N0", culture)} ₫<br/>" +
                    $"Thành tiền: {subtotal.ToString("N0", culture)} ₫</li>");
            }

            body.AppendLine("</ul>")

                .AppendLine(
                    $"<p style='color: #801b35; font-size: 20px;'>" +
                    $"<strong>Tổng tiền: {hoaDon.TongTien.ToString("N0", culture)} ₫</strong></p>")

                .AppendLine("<hr />")

                .AppendLine("<h3>Thông tin khách hàng</h3>")

                .AppendLine($"<p>Họ và tên: {enc(detail.Name)}<br/>")

                .AppendLine($"Email: {enc(detail.Email)}<br/>")

                .AppendLine($"Địa chỉ: {enc(detail.Address)}<br/>")

                .AppendLine($"Số điện thoại: {enc(detail.Mobile)}</p>")

                .AppendLine("<hr />")

                .AppendLine("<p>Cảm ơn bạn đã đồng hành cùng CINEVERSE!</p>")

                .AppendLine("<p>Trân trọng,<br/><strong>CINEVERSE</strong></p>")

                .AppendLine(
                    "<p style='font-size: 15px; color: #777777;'>" +
                    "Đây là email tự động. Vui lòng không trả lời email này.</p>")

                .AppendLine("</div>");

            var gmail = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];

            try
            {
                var emailSent = await EmailServiceNew.SendMailGoogleSmtp(
                    gmail,
                    detail.Email,
                    "CINEVERSE - Xác nhận đơn hàng",
                    body.ToString(),
                    gmail,
                    appPassword);

                if (!emailSent)
                {
                    TempData["EmailWarning"] =
                        "Đơn hàng đã được lưu nhưng chưa thể gửi email xác nhận.";
                }
            }
            catch (Exception)
            {
                TempData["EmailWarning"] =
                    "Đơn hàng đã được lưu nhưng chưa thể gửi email xác nhận.";
            }

            TempData["OrderPlacedAt"] = orderDate;

            TempData["OrderCompleted"] = true;

            return RedirectToAction(nameof(CheckoutCompleted));
        }

        // Hiển thị trang thanh toán thành công
        [HttpGet]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult CheckoutCompleted()
        {
            // Chỉ hiển thị sau khi đặt hàng thành công
            if (TempData["OrderCompleted"] is not true)
            {
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}