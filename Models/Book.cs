using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Models;

public class Book : BaseEntity
{
    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Kitap adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Kitap Adı")]
    public string BookName { get; set; } = string.Empty;

    [Range(0, 9999, ErrorMessage = "Stok 0 ile 9999 arasında olmalıdır.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Kategori seçilmelidir.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required(ErrorMessage = "Yazar seçilmelidir.")]
    [Display(Name = "Yazar")]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    [Display(Name = "Aktif Mi")]
    public bool IsActive { get; set; } = true;  

    public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
    public ICollection<BookHistory> BookHistories { get; set; } = new List<BookHistory>();
}