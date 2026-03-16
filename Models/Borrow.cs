using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KendiUygulamam.Models;

public class Borrow : BaseEntity
{
    [Required]
    public int BookId { get; set; }

    [ForeignKey(nameof(BookId))]
    public Book? Book { get; set; }

    [Required]
    public int MemberId { get; set; }

    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }

    [Display(Name = "Ödünç Tarihi")]
    public DateTime BorrowDate { get; set; }

    [Display(Name = "İade Tarihi")]
    public DateTime? ReturnDate { get; set; }

    [Display(Name = "İade Edildi Mi")]
    public bool IsReturned { get; set; }
}