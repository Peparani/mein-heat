using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Services.Interfaces;

public interface IGroupService {
    Task<Guid> CreateAsync(string groupName);
    Task<Group?> GetByIdAsync(Guid groupId);
    Task<bool> UpdateAsync(Group updatedGroup);
    Task<bool> DeleteAsync(Guid groupId);
}