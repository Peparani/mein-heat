using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Data.Models;
using BlazorWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;


namespace BlazorWebApp.Services.Implementations;

public class UserService : IUserService {
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(ApplicationDbContext db, UserManager<ApplicationUser> userManager) {
        _db = db;
        _userManager = userManager;
    }

    public async Task<string> CreateAsync(string userName, string email, string password) {
        var existingUser = await _userManager.FindByNameAsync(userName);
        if (existingUser != null)
            return string.Empty;

        var existingEmailUser = await _userManager.FindByEmailAsync(email);
        if (existingEmailUser != null)
            return string.Empty;

        var user = new ApplicationUser {
            UserName = userName,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, password);
        await _db.SaveChangesAsync();

        if (!result.Succeeded)
            foreach (var error in result.Errors)
                Console.WriteLine(error.Description);

        if (result.Succeeded)
            return user.Id;

        return string.Empty;
    }

    public async Task<ApplicationUser?> GetByIdAsync(string id) {
        return await _db.Users.FindAsync(id);
        //return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<bool> DeleteAsync(string userId) {
        var userToDelete = await GetByIdAsync(userId);
        if (userToDelete == null) return false;

        var result = await _userManager.DeleteAsync(userToDelete);
        return result.Succeeded;
    }


    public async Task<bool> UpdateAsync(ApplicationUser newUser, string? newPassword = null) {
        var userToUpdate = await GetByIdAsync(newUser.Id);
        if (userToUpdate == null) return false;

        if (!string.IsNullOrWhiteSpace(newUser.UserName)) userToUpdate.UserName = newUser.UserName;
        if (!string.IsNullOrWhiteSpace(newUser.Email)) userToUpdate.Email = newUser.Email;

        var updateResult = await _userManager.UpdateAsync(userToUpdate);
        if (!updateResult.Succeeded) return false;

        // Change password if new password is set
        if (!string.IsNullOrWhiteSpace(newPassword)) {
            var removeResult = await _userManager.RemovePasswordAsync(userToUpdate);
            if (!removeResult.Succeeded)
                return false;

            var pwResult = await _userManager.AddPasswordAsync(userToUpdate, newPassword);
            if (!pwResult.Succeeded)
                return false;
        }

        return true;
    }
}