using Microsoft.AspNetCore.Identity;


namespace BlazorWebApp.Data.Entities;

/* [Index(nameof(UserName), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)] */
public class UserOld : IdentityUser {
    public string PasswordUnhashed { get; set; } = string.Empty;

    public List<AdminGroup> AdminGroups { get; set; } = new();
    public List<GroupUser> GroupUsers { get; set; } = new();
}