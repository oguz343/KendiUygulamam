using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Dtos.Members;

public class UpdateMemberDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad 2 ile 100 karakter arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Soyad 2 ile 100 karakter arasında olmalıdır.")]
    public string Surname { get; set; } = string.Empty;

    [Required(ErrorMessage = "TC zorunludur.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC 11 haneli olmalıdır.")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "TC sadece 11 rakam içermelidir.")]
    public string TC { get; set; } = string.Empty;

    [Required(ErrorMessage = "Okul numarası zorunludur.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Okul numarası 2 ile 20 karakter arasında olmalıdır.")]
    public string SchoolNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [StringLength(15, MinimumLength = 14, ErrorMessage = "Telefon formatı geçersiz.")]
    [RegularExpression(@"^\(\d{3}\)\s\d{3}\s\d{2}\s\d{2}$", ErrorMessage = "Telefon formatı (5xx) xxx xx xx şeklinde olmalıdır.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sınıf zorunludur.")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "Sınıf 1 ile 20 karakter arasında olmalıdır.")]
    public string Class { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}