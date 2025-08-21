using BlazorWebApp.Data;


namespace BlazorWebApp.Services;

public interface IUserService {
    Task<string> CreateAsync(string userName, string email, string password);
    Task<ApplicationUser?> GetByIdAsync(string userId);
    Task<bool> UpdateAsync(ApplicationUser updatedUser, string? newPassword = null);
    Task<bool> DeleteAsync(string userId);
}