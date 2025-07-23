using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Data.Services;

public interface IUserService {
    Task<IEnumerable<User>> GetAll();
    Task<User?> GetById(Guid id);
    Task<User?> GetIdByName(string name);
}