using System.ComponentModel.DataAnnotations;
using BlazorWebApp.Data.Models;


namespace BlazorWebApp.Data.Entities;

public class GroupUser {
    [Key] public Guid GroupUserId { get; set; } = Guid.Empty;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public Guid GroupId { get; set; } = Guid.Empty;
    public Group Group { get; set; } = null!;
}