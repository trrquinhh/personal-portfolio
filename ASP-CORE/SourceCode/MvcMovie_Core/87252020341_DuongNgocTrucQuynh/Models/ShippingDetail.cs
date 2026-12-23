using System.ComponentModel.DataAnnotations;

namespace _87252020341_DuongNgocTrucQuynh.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    public string Name { get; set; }

    [Display(Name = "Địa chỉ")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    public string Address { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    public string Email { get; set; }

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(
        @"0[35789][0-9]{8}",
        ErrorMessage = "Vui lòng nhập số điện thoại hợp lệ gồm 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09.")]
    public string Mobile { get; set; }

    // Sử dụng kiểu string để không làm mất số 0 ở đầu số điện thoại.

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(
        DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }
}