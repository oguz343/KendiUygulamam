namespace KendiUygulamam.Dtos.Categories;

public class CategoryDetailDto
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}