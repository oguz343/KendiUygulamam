namespace KendiUygulamam.Dtos.Members;

public class MemberDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string TC { get; set; } = string.Empty;
    public string SchoolNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}