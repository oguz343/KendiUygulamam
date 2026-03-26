namespace KendiUygulamam.Dtos.Borrows;

public class BorrowDetailDto
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public string BookName { get; set; } = string.Empty;

    public int MemberId { get; set; }
    public string MemberFullName { get; set; } = string.Empty;

    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public bool IsReturned { get; set; }
}