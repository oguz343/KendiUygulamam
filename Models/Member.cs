using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Models;

public class Member : BaseEntity
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Ad")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Soyad 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Soyad")]
    public string Surname { get; set; } = string.Empty;

    [Required(ErrorMessage = "TC zorunludur.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC 11 haneli olmalıdır.")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "TC sadece 11 rakam içermelidir.")]
    [Display(Name = "TC")]
    public string TC { get; set; } = string.Empty;

    [Required(ErrorMessage = "Okul numarası zorunludur.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Okul numarası 2 ile 20 karakter arasında olmalıdır.")]
    [Display(Name = "Okul Numarası")]
    public string SchoolNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [StringLength(15, MinimumLength = 14, ErrorMessage = "Telefon formatı geçersiz.")]
    [RegularExpression(@"^\(\d{3}\)\s\d{3}\s\d{2}\s\d{2}$", ErrorMessage = "Telefon formatı (5xx) xxx xx xx şeklinde olmalıdır.")]
    [Display(Name = "Telefon")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sınıf zorunludur.")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "Sınıf 1 ile 20 karakter arasında olmalıdır.")]
    [Display(Name = "Sınıf")]
    public string Class { get; set; } = string.Empty;
    [Display(Name = "Aktif Mi")]
    public bool IsActive { get; set; } = true;  

    public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
    public ICollection<BookHistory> BookHistories { get; set; } = new List<BookHistory>();

    public string FullName => $"{Name} {Surname}";
    
}