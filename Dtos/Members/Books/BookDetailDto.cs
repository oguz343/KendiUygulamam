namespace KendiUygulamam.Dtos.Books;

public class BookDetailDto
{
    public int Id { get; set; }
    public string BookName { get; set; } = string.Empty;
    public int Stock { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public int AuthorId { get; set; }
    public string AuthorFullName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}