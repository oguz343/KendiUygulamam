using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KendiUygulamam.Models;

public class BookHistory : BaseEntity
{
    [Required]
    public int BookId { get; set; }

    [ForeignKey(nameof(BookId))]
    public Book? Book { get; set; }

    [Required]
    public int MemberId { get; set; }

    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }

    [Required]
    [StringLength(20)]
    public string TransactionType { get; set; } = string.Empty; // Borrowed / Returned

    public DateTime BorrowDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public DateTime CreatedAt { get; set; }
}