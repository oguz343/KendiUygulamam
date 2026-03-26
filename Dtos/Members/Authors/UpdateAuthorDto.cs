using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Dtos.Authors;

public class UpdateAuthorDto
{
    [Required(ErrorMessage = "Yazar adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad 2 ile 100 karakter arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar soyadı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Soyad 2 ile 100 karakter arasında olmalıdır.")]
    public string Surname { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}