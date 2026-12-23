using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using _87252020341_DuongNgocTrucQuynh.Validation;

namespace _87252020341_DuongNgocTrucQuynh.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tên phim")]
    [Required(ErrorMessage = "Vui lòng nhập tên phim.")]
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "Tên phim phải có từ 3 đến 200 ký tự.")]
    public string Title { get; set; }

    [Display(Name = "Nội dung phim")]
    [StringLength(int.MaxValue, MinimumLength = 3,
        ErrorMessage = "Nội dung phim phải có ít nhất 3 ký tự.")]
    public string Summary { get; set; }

    [Display(Name = "Ngày khởi chiếu")]
    [Required(ErrorMessage = "Vui lòng nhập ngày khởi chiếu.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    [CheckDateGreaterThanTodayAttribute(
        ErrorMessage = "Ngày khởi chiếu phải là ngày trong tương lai.")]
    public DateTime ReleaseDate { get; set; }

    [Display(Name = "Thể loại")]
    [Required(ErrorMessage = "Vui lòng chọn thể loại phim.")]
    [StringLength(10,
    ErrorMessage = "Mã thể loại không hợp lệ.")]
    [GenreAttribute]
    public string Genre { get; set; }

    [ForeignKey("GenreObj")]
    public int? GenreID { get; set; }

    public virtual Genre GenreObj { get; set; }

    [Display(Name = "Giá bán")]
    [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
    [Range(5000, double.MaxValue,
        ErrorMessage = "Giá bán phải từ 5.000 VNĐ trở lên.")]
    [DisplayFormat(DataFormatString = "{0:0,000}")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Đánh giá phim")]
    [Required(ErrorMessage = "Vui lòng chọn mức đánh giá phim.")]
    [Range(1.0, 5.0,
    ErrorMessage = "Đánh giá phim phải từ 1 đến 5 sao.")]
    public double Rated { get; set; }
    public string PicturePath { get; set; }

    [NotMapped]
    [Display(Name = "Hình ảnh")]
    public IFormFile PictureUpload { get; set; }
}
