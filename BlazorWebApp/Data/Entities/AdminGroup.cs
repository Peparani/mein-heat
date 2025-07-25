using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class AdminGroup {
    [Key] public Guid AdminGroupId { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; } = Guid.Empty;
    public User User { get; set; } = null!;
    public Guid GroupId { get; set; } = Guid.Empty;
    public Group Group { get; set; } = null!;
}