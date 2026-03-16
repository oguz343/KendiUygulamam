namespace KendiUygulamam.ViewModels;

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalMembers { get; set; }
    public int TotalCategories { get; set; }
    public int TotalAuthors { get; set; }
    public int BorrowedBooks { get; set; }
    public int ReturnedBooks { get; set; }
    public int InStockBooks { get; set; }

    public List<string> CategoryLabels { get; set; } = new();
    public List<int> CategoryBookCounts { get; set; } = new();

    public List<string> MonthlyBorrowLabels { get; set; } = new();
    public List<int> MonthlyBorrowCounts { get; set; } = new();

    public List<string> TopBookLabels { get; set; } = new();
    public List<int> TopBookCounts { get; set; } = new();

    public List<string> ActiveMemberLabels { get; set; } = new();
    public List<int> ActiveMemberCounts { get; set; } = new();
}