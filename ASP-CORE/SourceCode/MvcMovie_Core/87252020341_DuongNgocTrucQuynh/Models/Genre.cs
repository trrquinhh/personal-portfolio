using System.ComponentModel.DataAnnotations;

namespace _87252020341_DuongNgocTrucQuynh.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên thể loại")]
    [Required(ErrorMessage = "Vui lòng nhập tên thể loại.")]
    [StringLength(200)]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; }
}
