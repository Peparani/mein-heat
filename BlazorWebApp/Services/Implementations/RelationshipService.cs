using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Data.Models;
using BlazorWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace BlazorWebApp.Services.Implementations;

public class RelationshipService : IRelationshipService {
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserService _userService;

    public RelationshipService(ApplicationDbContext db, IUserService userService,
        UserManager<ApplicationUser> userManager) {
        _db = db;
        _userService = userService;
        _userManager = userManager;
    }


    /* AdminGroup */

    public async Task<List<ApplicationUser>> GetAllAdminsInGroupAsync(Guid groupId) {
        return await _db.AdminGroups.Where(ag => ag.GroupId == groupId).Select(ag => ag.User).ToListAsync();
    }

    public async Task<List<Group>> GetAllGroupsWhereUserIsAdminAsync(string userId) {
        return await _db.AdminGroups.Where(ag => ag.UserId == userId).Select(ag => ag.Group).ToListAsync();
    }

    public async Task<bool> AddAdminToGroupAsync(Guid groupId, string userId) {
        var userExists = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        var groupExists = await _db.Groups.AnyAsync(g => g.GroupId == groupId);
        var exists = await _db.AdminGroups.AnyAsync(ag => ag.GroupId == groupId && ag.UserId == userId);

        if (userExists == null || !groupExists || exists) return false;

        var newAdminGroup = new AdminGroup {
            GroupId = groupId,
            UserId = userId
        };

        _db.AdminGroups.Add(newAdminGroup);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<bool> RemoveAdminFromGroupAsync(Guid groupId, string userId) {
        var exists = await _db.AdminGroups.AnyAsync(ag => ag.GroupId == groupId && ag.UserId == userId);
        if (!exists) return false;

        var entryToBeDeleted =
            await _db.AdminGroups.FirstOrDefaultAsync(ag => ag.GroupId == groupId && ag.UserId == userId);
        _db.AdminGroups.Remove(entryToBeDeleted);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }


    /* GroupUser */

    public async Task<List<ApplicationUser>> GetAllUsersInGroupAsync(Guid groupId) {
        return await _db.GroupUsers.Where(gu => gu.GroupId == groupId).Select(gu => gu.User).ToListAsync();
    }

    public async Task<List<Group>> GetAllGroupsWhereUserIsIncludedAsync(string userId) {
        return await _db.GroupUsers.Where(gu => gu.UserId == userId).Select(gu => gu.Group).ToListAsync();
    }

    public async Task<bool> AddUserToGroupAsync(Guid groupId, string userId) {
        var userExists = await _userService.GetByIdAsync(userId);
        var groupExists = await _db.Groups.AnyAsync(g => g.GroupId == groupId);
        var exists = await _db.GroupUsers.AnyAsync(gu => gu.GroupId == groupId && gu.UserId == userId);

        if (userExists == null || !groupExists || exists) return false;

        var newGroupUser = new GroupUser {
            GroupId = groupId,
            UserId = userId
        };

        _db.GroupUsers.Add(newGroupUser);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<bool> RemoveUserFromGroupAsync(Guid groupId, string userId) {
        var exists = await _db.GroupUsers.AnyAsync(gu => gu.GroupId == groupId && gu.UserId == userId);
        if (!exists) return false;

        var entryToBeDeleted =
            await _db.GroupUsers.FirstOrDefaultAsync(gu => gu.GroupId == groupId && gu.UserId == userId);
        _db.GroupUsers.Remove(entryToBeDeleted);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }


    /* ArduinoGroup */

    public async Task<List<Group>> GetAllGroupsWhereArduinoIsIncludedAsync(Guid arduinoId) {
        return await _db.ArduinoGroups.Where(ag => ag.ArduinoId == arduinoId).Select(ag => ag.Group).ToListAsync();
    }

    public async Task<List<Arduino>> GetAllArduinosInGroup(Guid groupId) {
        return await _db.ArduinoGroups.Where(ag => ag.GroupId == groupId).Select(ag => ag.Arduino).ToListAsync();
    }

    public async Task<bool> AddArduinoToGroupAsync(Guid groupId, Guid arduinoId) {
        var arduinoExists = await _db.Arduinos.AnyAsync(a => a.ArduinoId == arduinoId);
        var groupExists = await _db.Groups.AnyAsync(g => g.GroupId == groupId);
        var exists = await _db.ArduinoGroups.AnyAsync(ag => ag.GroupId == groupId && ag.ArduinoId == arduinoId);

        if (!arduinoExists || !groupExists || exists) return false;

        var newArduinoGroup = new ArduinoGroup {
            GroupId = groupId,
            ArduinoId = arduinoId
        };

        _db.ArduinoGroups.Add(newArduinoGroup);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<bool> RemoveArduinoFromGroupAsync(Guid groupId, Guid arduinoId) {
        var exists = await _db.ArduinoGroups.AnyAsync(ag => ag.GroupId == groupId && ag.ArduinoId == arduinoId);
        if (!exists) return false;

        var entryToBeDeleted =
            await _db.ArduinoGroups.FirstOrDefaultAsync(ag => ag.GroupId == groupId && ag.ArduinoId == arduinoId);
        _db.ArduinoGroups.Remove(entryToBeDeleted);

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }
}