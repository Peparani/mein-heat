using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Services.Interfaces;


namespace BlazorWebApp.Services.Implementations;

public class ArduinoService : IArduinoService {
    private readonly ApplicationDbContext _db;

    public ArduinoService(ApplicationDbContext db) {
        _db = db;
    }

    public async Task<Guid> CreateAsync(string arduinoName, string description, Guid? arduinoId) {
        var id = arduinoId == null || arduinoId == Guid.Empty
            ? Guid.NewGuid()
            : arduinoId.Value;

        var arduino = new Arduino {
            ArduinoId = id,
            Name = arduinoName,
            Description = description
        };

        _db.Arduinos.Add(arduino);
        try {
            await _db.SaveChangesAsync();
            return arduino.ArduinoId;
        }
        catch {
            return Guid.Empty;
        }
    }

    public async Task<Arduino?> GetByIdAsync(Guid id) {
        return await _db.Arduinos.FindAsync(id);
    }

    public async Task<bool> UpdateAsync(Arduino newArduino) {
        var arduinoToUpdate = await GetByIdAsync(newArduino.ArduinoId);
        if (arduinoToUpdate == null) return false;

        if (!string.IsNullOrWhiteSpace(newArduino.Name)) arduinoToUpdate.Name = newArduino.Name;
        if (!string.IsNullOrWhiteSpace(newArduino.Description)) arduinoToUpdate.Description = newArduino.Description;

        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(Guid arduinoId) {
        var arduinoToDelete = await GetByIdAsync(arduinoId);
        if (arduinoToDelete == null) return false;
        _db.Arduinos.Remove(arduinoToDelete);
        try {
            await _db.SaveChangesAsync();
            return true;
        }
        catch {
            return false;
        }
    }
}