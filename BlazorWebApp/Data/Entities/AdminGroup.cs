using System.ComponentModel.DataAnnotations;
using BlazorWebApp.Data.Models;


namespace BlazorWebApp.Data.Entities;

public class AdminGroup {
    [Key] public Guid AdminGroupId { get; set; } = Guid.Empty;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public Guid GroupId { get; set; } = Guid.Empty;
    public Group Group { get; set; } = null!;
}