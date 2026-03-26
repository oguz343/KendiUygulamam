namespace KendiUygulamam.Dtos.Categories;

public class CategoryListDto
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}