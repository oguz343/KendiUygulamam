using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Dtos.Categories;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2 ile 100 karakter arasında olmalıdır.")]
    public string CategoryName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}