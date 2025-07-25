using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Data.Services;

//WIP
public interface IUserService {
    Task<IEnumerable<User>> GetAll();
    Task<User?> GetById(Guid id);
    Task<User?> GetIdByName(string name);

    //Task<List<GroupUser>> GetJoinedGroupsAsync(Guid userId);
    //Task<List<AdminGroup>> GetAllAdministeredGroupsAsync(Guid userId);
}