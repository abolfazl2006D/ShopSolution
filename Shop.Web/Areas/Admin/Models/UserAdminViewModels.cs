namespace Shop.Web.Areas.Admin.Models;

public class UserListViewModel
{
    public List<UserRow> Users { get; set; } = new();
}

public class UserRow
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime RegisteredAt { get; set; }
    public int OrderCount { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool IsAdmin => Roles.Contains("Admin");
}