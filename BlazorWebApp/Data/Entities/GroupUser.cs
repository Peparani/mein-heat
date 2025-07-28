using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class GroupUser {
    [Key] public Guid GroupUserId { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; } = Guid.Empty;
    public User User { get; set; } = null!;
    public Guid GroupId { get; set; } = Guid.Empty;
    public Group Group { get; set; } = null!;
}