using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Data.Services;

//WIP
public interface IArduinoService {
    Task<Guid> AddArduinoAsync(Guid arduinoId);
    Task<List<ArduinoGroup>> GetAllGroupsWhereArduinoIncludedAsync(Guid arduinoId);
}