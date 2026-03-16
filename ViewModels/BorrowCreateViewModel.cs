using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KendiUygulamam.ViewModels;

public class BorrowCreateViewModel
{
    [Required(ErrorMessage = "Kitap seçiniz.")]
    [Display(Name = "Kitap")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Üye seçiniz.")]
    [Display(Name = "Üye")]
    public int MemberId { get; set; }

    public List<SelectListItem> Books { get; set; } = new();
    public List<SelectListItem> Members { get; set; } = new();
}