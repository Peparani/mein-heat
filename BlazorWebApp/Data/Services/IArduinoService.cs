using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Data.Services;

public interface IArduinoService {
    Task<Guid> CreateAsync(string arduinoName, string description);
    Task<Arduino?> GetByIdAsync(Guid arduinoId);
    Task<bool> UpdateAsync(Arduino arduino);
    Task<bool> DeleteAsync(Guid arduinoId);
}