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

public class TimeDataPoint<T> {
    public TimeDataPoint(DateTime x, T y) {
        X = x;
        Y = y;
    }

    public DateTime X { get; set; }
    public T Y { get; set; }
}

public interface IRoomDiagramCreator {
    Task<LineConfig> GenerateConfig(TimeInterval timeInterval, int roomId);
}

public class RoomDiagramCreator : IRoomDiagramCreator {
    private readonly IInfluxService _influxService;

    public RoomDiagramCreator(IInfluxService service) {
        _influxService = service;
    }

    public async Task<LineConfig> GenerateConfig(TimeInterval timeInterval, int roomId) {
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
        switch (timeInterval) {
            case TimeInterval.FiveMinutes:
                queryBucket = "5min";
                break;

            case TimeInterval.ThirtyMinutes:
                queryBucket = "30min";
                break;

            case TimeInterval.ThreeHours:
                queryBucket = "3h";
                break;

            default:
                throw new NotImplementedException("This TimeInterval case is not implemented yet.");
        }

        var queryResult =
            await _influxService.QueryMeasurementAsync("mqtt_consumer", "value_0", DateTime.UtcNow.AddHours(-1),
                roomId, bucket: queryBucket);
        var points = queryResult.Select(p =>
            new TimeDataPoint<float>(p.Timestamp, float.Parse(p.Fields["value_0"].ToString())));
        var dataPoints = new List<TimeDataPoint<float>>();
        foreach (var point in points) {
            var timestamp = point.X;
            var value = point.Y;

            // x = timestamp, y = temperature
            dataPoints.Add(new TimeDataPoint<float>(timestamp, value));
        }

        var dataset = new LineDataset<TimeDataPoint<float>>(dataPoints) {
            Label = "Temperature",
            BorderColor = ColorUtil.ColorHexString(75, 192, 192),
            Fill = false
        };
        lineConfig.Data.Datasets.Add(dataset);
        return lineConfig;
    }
}