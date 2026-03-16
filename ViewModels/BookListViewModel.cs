using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KendiUygulamam.ViewModels;

public class BookListViewModel
{
    public PagedResult<Book> PagedBooks { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();
    public List<SelectListItem> Authors { get; set; } = new();
}