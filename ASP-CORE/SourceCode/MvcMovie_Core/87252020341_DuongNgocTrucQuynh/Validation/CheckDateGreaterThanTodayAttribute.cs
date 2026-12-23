using System.ComponentModel.DataAnnotations;

namespace _87252020341_DuongNgocTrucQuynh.Validation;

public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(
        object value,
        ValidationContext validationContext)
    {
        var today = DateTime.UtcNow.AddHours(7).Date;

        if (value is DateTime dt && dt.Date > today)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ??
            "Ngày khởi chiếu phải là ngày trong tương lai.");
    }
}