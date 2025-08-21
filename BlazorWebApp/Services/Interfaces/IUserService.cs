using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Data.Models;


namespace BlazorWebApp.Services.Interfaces;

public interface IUserService {
    Task<string> CreateAsync(string userName, string email, string password);
    Task<ApplicationUser?> GetByIdAsync(string userId);
    Task<bool> UpdateAsync(ApplicationUser updatedUser, string? newPassword = null);
    Task<bool> DeleteAsync(string userId);
}