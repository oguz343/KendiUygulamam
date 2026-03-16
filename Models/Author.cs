using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Models;

public class Author : BaseEntity
{
    [Required(ErrorMessage = "Yazar adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Ad")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar soyadı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Soyad 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Soyad")]
    public string Surname { get; set; } = string.Empty;

    [Display(Name = "Aktif Mi")]
    public bool IsActive { get; set; } = true;

    public ICollection<Book> Books { get; set; } = new List<Book>();

    public string FullName => $"{Name} {Surname}";
}