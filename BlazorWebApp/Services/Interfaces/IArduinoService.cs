using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Services.Interfaces;

public interface IArduinoService {
    Task<Guid> CreateAsync(string arduinoName, string description, Guid? arduinoId = null);
    Task<Arduino?> GetByIdAsync(Guid arduinoId);
    Task<bool> UpdateAsync(Arduino arduino);
    Task<bool> DeleteAsync(Guid arduinoId);
}