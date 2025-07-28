using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class User {
    [Key] public Guid UserId { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public List<AdminGroup> AdminGroups { get; set; } = new();
    public List<GroupUser> GroupUsers { get; set; } = new();
}