using System.ComponentModel.DataAnnotations;
using _87252020341_DuongNgocTrucQuynh.Data;

namespace _87252020341_DuongNgocTrucQuynh.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(
        object value,
        ValidationContext validationContext)
    {
        if (value == null ||
            !int.TryParse(value.ToString(), out int genreID))
        {
            return new ValidationResult(
                ErrorMessage ?? "Vui lòng chọn thể loại phim hợp lệ.");
        }

        var context = (ApplicationDbContext)validationContext
            .GetService(typeof(ApplicationDbContext));

        if (context != null &&
            context.Genres.Any(x => x.ID == genreID))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? "Thể loại phim không tồn tại.");
    }
}