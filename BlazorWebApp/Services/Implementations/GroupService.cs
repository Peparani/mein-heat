using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Services.Interfaces;


namespace BlazorWebApp.Services.Implementations;

public class GroupService : IGroupService {
    private readonly ApplicationDbContext _db;

    public GroupService(ApplicationDbContext db) {
        _db = db;
    }

    public async Task<Guid> CreateAsync(string groupName) {
        var group = new Group {
            Name = groupName
        };

        _db.Groups.Add(group);
        try {
            await _db.SaveChangesAsync();
            return group.GroupId;
        }
        catch {
            return Guid.Empty;
        }
    }

    public async Task<Group?> GetByIdAsync(Guid id) {
        return await _db.Groups.FindAsync(id);
    }

    public async Task<bool> UpdateAsync(Group newGroup) {
        var groupToUpdate = await GetByIdAsync(newGroup.GroupId);
        if (groupToUpdate == null) return false;

        if (!string.IsNullOrWhiteSpace(newGroup.Name)) groupToUpdate.Name = newGroup.Name;
        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(Guid groupId) {
        var groupToDelete = await GetByIdAsync(groupId);
        if (groupToDelete == null) return false;
        _db.Groups.Remove(groupToDelete);
        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }
}