using BlazorWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;


namespace BlazorWebApp.Data.Services;

public class UserService : IUserService {
    private readonly ApplicationDbContext _db;
    private readonly ILogger<UserService> _logger;

    public UserService(ApplicationDbContext db, ILogger<UserService> logger) {
        _db = db;
        _logger = logger;
    }


    public async Task<IEnumerable<User>> GetAll() {
        try {
            return await _db.Users.ToListAsync();
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Fehler beim Laden der User.");
            throw;
        }
    }

    public async Task<User?> GetById(Guid id) {
        return await _db.Users.FindAsync(id);
    }

    public async Task<User?> GetIdByName(string name) {
        return await _db.Users.FirstOrDefaultAsync(u => u.Name == name);
    }
}