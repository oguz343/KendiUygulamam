using System.ComponentModel.DataAnnotations;

namespace KendiUygulamam.Dtos.Borrows;

public class CreateBorrowDto
{
    [Required(ErrorMessage = "Kitap seçilmelidir.")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Üye seçilmelidir.")]
    public int MemberId { get; set; }
}