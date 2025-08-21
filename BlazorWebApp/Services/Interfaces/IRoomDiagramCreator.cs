using BlazorWebApp.Data.Models;
using ChartJs.Blazor.LineChart;


namespace BlazorWebApp.Services.Interfaces;

public interface IRoomDiagramCreator {
    Task<LineConfig?> GenerateConfig(IInfluxService influxService, IRelationshipService relationshipService,
        TimeInterval timeInterval, Guid groupGuid);
}