using BlazorWebApp.Data.Entities;
using Microsoft.AspNetCore.Identity;


namespace BlazorWebApp.Data.Models;

public class ApplicationUser : IdentityUser {
    public List<AdminGroup> AdminGroups { get; set; } = new();
    public List<GroupUser> GroupUsers { get; set; } = new();
}