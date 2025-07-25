using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Data.Services;

//WIP
public interface IGroupService {
    Task<List<User>> GetGroupAdminsAsync(Guid groupId);
    Task<List<User>> GetUsersInGroupAsync(int groupId);
    Task<List<ArduinoGroup>> GetAllArduinosInGroupAsync(Guid groupId);
}