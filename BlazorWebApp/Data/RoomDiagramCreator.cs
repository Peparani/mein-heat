using BlazorWebApp.Data.Models;
using BlazorWebApp.Data.Services;
using ChartJs.Blazor.Common;
using ChartJs.Blazor.Common.Axes;
using ChartJs.Blazor.Common.Axes.Ticks;
using ChartJs.Blazor.Common.Enums;
using ChartJs.Blazor.Common.Time;
using ChartJs.Blazor.LineChart;
using ChartJs.Blazor.Util;


namespace BlazorWebApp.Data;

public interface IRoomDiagramCreator {
    Task<LineConfig?> GenerateConfig(TimeInterval timeInterval, Guid groupGuid);
}

public class RoomDiagramCreator : IRoomDiagramCreator {
    private readonly IInfluxService _influxService;
    private readonly IRelationshipService _relationshipService;

    public RoomDiagramCreator(IInfluxService influxService, IRelationshipService relationshipService) {
        _influxService = influxService;
        _relationshipService = relationshipService;
    }

    public async Task<LineConfig?> GenerateConfig(TimeInterval timeInterval, Guid groupGuid) {
        var arduinos = await _relationshipService.GetAllArduinosInGroup(groupGuid);
        if (arduinos.Count != 1) return null;
        var roomId = arduinos[0].ArduinoId;
        var lineConfig = new LineConfig {
            Options = new LineOptions {
                Responsive = true,
                Title = new OptionsTitle {
                    Display = true,
                    Text = timeInterval.GetDescription()
                },
                Scales = new Scales {
                    XAxes = new List<CartesianAxis> {
                        new TimeAxis {
                            Time = new TimeOptions {
                                Unit = TimeMeasurement.Hour
                            },
                            Ticks = new TimeTicks {
                                AutoSkip = true
                            }
                        }
                    },
                    YAxes = new List<CartesianAxis> {
                        new LinearCartesianAxis {
                            ScaleLabel = new ScaleLabel {
                                Display = true,
                                LabelString = "Temperature (°C)"
                            }
                        }
                    }
                }
            }
        };

        // dataset
        string queryBucket;
        DateTime startDateTime;
        switch (timeInterval) {
            case TimeInterval.FiveMinutes:
                queryBucket = "5min";
                startDateTime = DateTime.UtcNow.AddDays(-1);
                break;

            case TimeInterval.ThirtyMinutes:
                queryBucket = "30min";
                startDateTime = DateTime.UtcNow.AddDays(-30);
                break;

            case TimeInterval.ThreeHours:
                queryBucket = "3h";
                startDateTime = DateTime.UtcNow.AddDays(-180);
                break;

            default:
                throw new NotImplementedException("This TimeInterval case is not implemented yet.");
        }

        var queryResult = await _influxService.QueryMeasurementAsync(
            "mqtt_consumer",
            "value_0",
            startDateTime,
            roomId,
            bucket: queryBucket);

        var dataPoints = queryResult
            .Select(p => new TimeDataPoint<float>(
                p.Timestamp,
                float.Parse(p.Fields["value_0"].ToString())
            ))
            .ToList();

        var dataset = new LineDataset<TimeDataPoint<float>>(dataPoints) {
            Label = "Temperature",
            BorderColor = ColorUtil.ColorHexString(75, 192, 192),
            Fill = false
        };

        lineConfig.Data.Datasets.Add(dataset);
        return lineConfig;
    }
}