namespace KendiUygulamam.ViewModels;

public class ReportViewModel
{
    public List<BookBorrowReportItem> TopBorrowedBooks { get; set; } = new();
    public List<MemberActivityReportItem> MostActiveMembers { get; set; } = new();
    public List<CategoryBookReportItem> CategoryBookCounts { get; set; } = new();
    public List<MonthlyBorrowReportItem> MonthlyBorrows { get; set; } = new();
}

public class BookBorrowReportItem
{
    public string BookName { get; set; } = string.Empty;
    public int BorrowCount { get; set; }
}

public class MemberActivityReportItem
{
    public string MemberName { get; set; } = string.Empty;
    public int BorrowCount { get; set; }
}

public class CategoryBookReportItem
{
    public string CategoryName { get; set; } = string.Empty;
    public int BookCount { get; set; }
}

public class MonthlyBorrowReportItem
{
    public string Month { get; set; } = string.Empty;
    public int Count { get; set; }
}