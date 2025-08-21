using BlazorWebApp.Data.Models;


namespace BlazorWebApp.Services.Interfaces;

public interface IInfluxService {
    Task<string?> CustomFlux(string flux);
    Task<string> GetTestTime();


    Task WritePointAsync(InfluxPoint point);
    Task<IEnumerable<InfluxPoint>> QueryAsync(string flux);

    Task<IEnumerable<InfluxPoint>> QueryMeasurementAsync(string measurement, string field, DateTime start,
        Guid arduinoGuid,
        DateTime? stop = null, string? bucket = null);

    // (Delete + Re-insert)
    Task UpdatePointAsync(InfluxPoint oldPoint, InfluxPoint newPoint);

    Task DeletePointsAsync(string measurement, DateTime start, DateTime stop,
        Dictionary<string, string>? tagFilters = null, string? bucket = null);
}