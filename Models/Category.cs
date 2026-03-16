using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Models;

public class Category : BaseEntity
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Kategori Adı")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Aktif Mi")]
    public bool IsActive { get; set; } = true;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}