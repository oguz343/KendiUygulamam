using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Dtos.Books;

public class UpdateBookDto
{
    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Kitap adı en fazla 200 karakter olabilir.")]
    public string BookName { get; set; } = string.Empty;

    [Range(0, 9999, ErrorMessage = "Stok 0 ile 9999 arasında olmalıdır.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Kategori seçilmelidir.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Yazar seçilmelidir.")]
    public int AuthorId { get; set; }

    public bool IsActive { get; set; } = true;
}