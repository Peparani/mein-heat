using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Data.Models;


namespace BlazorWebApp.Services.Interfaces;

public interface IRelationshipService {
    //AdminGroup
    Task<List<ApplicationUser>> GetAllAdminsInGroupAsync(Guid groupId); //A group needs at least one admin
    Task<List<Group>> GetAllGroupsWhereUserIsAdminAsync(string userId);

    Task<bool> AddAdminToGroupAsync(Guid groupId, string userId);
    Task<bool> RemoveAdminFromGroupAsync(Guid groupId, string userId);


    //GroupUser
    Task<List<ApplicationUser>> GetAllUsersInGroupAsync(Guid groupId);
    Task<List<Group>> GetAllGroupsWhereUserIsIncludedAsync(string userId);

    Task<bool> AddUserToGroupAsync(Guid groupId, string userId);
    Task<bool> RemoveUserFromGroupAsync(Guid groupId, string userId);

    //ArduinoGroup
    Task<List<Group>> GetAllGroupsWhereArduinoIsIncludedAsync(Guid arduinoId);
    Task<List<Arduino>> GetAllArduinosInGroup(Guid groupId);

    Task<bool> AddArduinoToGroupAsync(Guid groupId, Guid arduinoId);
    Task<bool> RemoveArduinoFromGroupAsync(Guid groupId, Guid arduinoId);
}