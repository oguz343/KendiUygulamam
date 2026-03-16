using KendiUygulamam.Models;

namespace KendiUygulamam.ViewModels;

public class MemberListViewModel
{
    public PagedResult<Member> PagedMembers { get; set; } = new();
    public string? SearchTerm { get; set; }
}