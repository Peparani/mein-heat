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
    Task<LineConfig> CreateLineChart();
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

        // // labels
        // var startTime = LabelCreator.GetPreviousCleanTime(DateTime.Now, timeInterval);
        // DateTime stopTime;
        // int intervals;
        // switch (timeInterval) {
        //     case TimeInterval.FiveMinutes:
        //         stopTime = startTime.AddDays(-1);
        //         intervals = 24;
        //         break;
        //
        //     case TimeInterval.ThirtyMinutes:
        //         stopTime = startTime.AddDays(-30);
        //         intervals = 30;
        //         break;
        //
        //     case TimeInterval.ThreeHours:
        //         stopTime = startTime.AddMonths(-12);
        //         intervals = 12;
        //         break;
        //
        //     default:
        //         throw new NotImplementedException("This TimeInterval case is not implemented yet.");
        // }
        //
        // var dateTimeLabels = LabelCreator.CreateLabels(startTime, stopTime, intervals);
        // foreach (var label in dateTimeLabels) lineConfig.Data.Labels.Add(label.ToString());

        // dataset

        // Query your data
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
        Console.WriteLine(queryResult.ToString());
        Console.WriteLine("post query");
        var points = queryResult.Select(p =>
            new TimeDataPoint<float>(p.Timestamp, float.Parse(p.Fields["value_0"].ToString())));
        Console.WriteLine("post query select");
        var dataPoints = new List<TimeDataPoint<float>>();
        Console.WriteLine("post datapoints init");
        foreach (var point in points) {
            Console.WriteLine("Pre timestamp");
            var timestamp = point.X;
            Console.WriteLine("Post timestamp");
            var value = point.Y;
            Console.WriteLine("Post value");

            // x = timestamp, y = temperature
            Console.WriteLine("   pre adding elem");
            dataPoints.Add(new TimeDataPoint<float>(timestamp, value));
            Console.WriteLine("   pot adding elem");
        }

        Console.WriteLine("post datapoints add");
        var dataset = new LineDataset<TimeDataPoint<float>>(dataPoints) {
            Label = "Temperature",
            BorderColor = ColorUtil.ColorHexString(75, 192, 192),
            Fill = false
        };
        Console.WriteLine("post data set");
        lineConfig.Data.Datasets.Add(dataset);
        Console.WriteLine("post adding dataset");
        return lineConfig;
    }

    // public async Task<LineConfig> CreateLineChart() {
    //     var lineConfig = new LineConfig {
    //         Options = new LineOptions {
    //             Responsive = true,
    //             Title = new OptionsTitle {
    //                 Display = true,
    //                 Text = "Fixed Text" // timeInterval.GetDescription()
    //             },
    //             Scales = new Scales {
    //                 XAxes = new List<CartesianAxis> {
    //                     new TimeAxis {
    //                         Time = new TimeOptions {
    //                             Unit = TimeMeasurement.Hour
    //                         },
    //                         Ticks = new TimeTicks {
    //                             AutoSkip = true
    //                         }
    //                     }
    //                 },
    //                 YAxes = new List<CartesianAxis> {
    //                     new LinearCartesianAxis {
    //                         ScaleLabel = new ScaleLabel {
    //                             Display = true,
    //                             LabelString = "Temperature (°C)"
    //                         }
    //                     }
    //                 }
    //             }
    //         }
    //     };
    //
    //     // Add labels
    //     // foreach (var index in new[] { "0", "1", "2", "3" }) lineConfig.Data.Labels.Add(index);
    //
    //     // Create dataset
    //
    //     var data = new[] { 22.3f, 12.4f, 15.5f, 16.7f };
    //
    //     var timeDataPoints = new TimeDataPoint<float>;
    //     var dataset = new LineDataset<float> {
    //         Label = "Line Label",
    //         BorderColor = ColorUtil.ColorHexString(75, 192, 192)
    //     };
    //
    //     lineConfig.Data.Datasets.Add(dataset);
    //
    //     return lineConfig;
    // }

    public async Task<LineConfig> CreateLineChart() {
        var lineConfig = new LineConfig {
            Options = new LineOptions {
                Responsive = true,
                Title = new OptionsTitle {
                    Display = true,
                    Text = "Fixed Text" // timeInterval.GetDescription()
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

        var currentTime = DateTime.Now.AddHours(-4);
        var data = new[] { 22.3f, 12.4f, 15.5f, 16.7f };
        var timeDataPoints = new List<TimeDataPoint<float>>();
        foreach (var point in data) {
            timeDataPoints.Add(new TimeDataPoint<float>(currentTime, point));
            currentTime = currentTime.AddHours(1);
        }

        var dataset = new LineDataset<TimeDataPoint<float>>(timeDataPoints) {
            Label = "Line Label",
            BorderColor = ColorUtil.ColorHexString(75, 192, 192),
            Fill = false
        };

        lineConfig.Data.Datasets.Add(dataset);

        return lineConfig;
    }
}