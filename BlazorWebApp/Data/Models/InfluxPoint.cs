namespace BlazorWebApp.Data.Models;

public record InfluxPoint(
    string Bucket,
    string Measurement,
    Dictionary<string, string> Tags,
    Dictionary<string, object> Fields,
    DateTime Timestamp
);