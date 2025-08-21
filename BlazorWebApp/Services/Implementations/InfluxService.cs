using System.Text;
using BlazorWebApp.Data.Models;
using BlazorWebApp.Services.Interfaces;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;


namespace BlazorWebApp.Services.Implementations;

public class InfluxService : IInfluxService, IDisposable {
    private readonly string _bucket;
    private readonly InfluxDBClient _client;
    private readonly DeleteApi _deleteApi;
    private readonly string _org;
    private readonly QueryApi _queryApi;
    private readonly WriteApiAsync _writeApi;

    public InfluxService(IConfiguration config) {
        var host = config["InfluxDB:Host"] ??
                   throw new InvalidOperationException("InfluxDB Host is required.");
        var token = config["InfluxDB:Token"] ??
                    throw new InvalidOperationException("InfluxDB Token is required.");
        _bucket = config["InfluxDB:Bucket"] ??
                  throw new InvalidOperationException("InfluxDB Bucket is required.");
        _org = config["InfluxDB:Org"] ??
               throw new InvalidOperationException("InfluxDB Org is required.");
        _client = new InfluxDBClient(host, token);
        _writeApi = _client.GetWriteApiAsync();
        _queryApi = _client.GetQueryApi();
        _deleteApi = _client.GetDeleteApi();
    }

    public void Dispose() {
        _client?.Dispose();
    }

    public async Task<string?> CustomFlux(string flux) {
        var result = await _queryApi.QueryAsync(flux, _org);

        return result?.ToString();
    }

    public async Task<string> GetTestTime() {
        var flux = @"
        from(bucket: ""heattracker"")
          |> range(start: 2025-07-31T11:00:00Z, stop: 2025-08-06T12:00:00Z)
          |> filter(fn: (r) => r._measurement == ""mqtt_consumer"")
          |> filter(fn: (r) => r._field == ""value_0"")
          |> aggregateWindow(every: 1h, fn: mean, createEmpty: false)
          |> yield(name: ""mean"")
        ";

        var sb = new StringBuilder();

        var fluxTables = await _queryApi.QueryAsync(flux, _org);
        Console.Write("bucket: ");
        Console.WriteLine(_bucket);
        Console.Write("org: ");
        Console.WriteLine(_org);
        foreach (var table in fluxTables)
        foreach (var record in table.Records)
            sb.AppendLine($"{record.GetTime()}: {record.GetValue()}");


        Console.WriteLine("Result: ");
        Console.Write(sb.ToString());
        return sb.ToString();
    }

    public async Task WritePointAsync(InfluxPoint point) {
        var pd = PointData.Measurement(point.Measurement);
        pd = point.Tags.Aggregate(pd, (current, tag) => current.Tag(tag.Key, tag.Value));
        pd = point.Fields.Aggregate(pd, (current, field) => current.Field(field.Key, field.Value));
        pd = pd.Timestamp(point.Timestamp, WritePrecision.Ns);

        await _writeApi.WritePointAsync(pd, point.Bucket, _org);
    }


    public async Task<IEnumerable<InfluxPoint>> QueryAsync(string flux) {
        var tables = await _queryApi.QueryAsync(flux, _org);
        var results = new List<InfluxPoint>();

        foreach (var table in tables)
        foreach (var fluxRecord in table.Records) {
            var measurement = fluxRecord.GetMeasurement() ?? "unknown";
            var bucket = _bucket; // bucket isn't in query results

            var tags = fluxRecord.Values
                .Where(kv => kv.Key != "_value" && kv.Key != "_field" && kv.Key != "_measurement" && kv.Key != "_time")
                .ToDictionary(kv => kv.Key, kv => kv.Value?.ToString() ?? "");

            var fields = new Dictionary<string, object> {
                { fluxRecord.GetField(), fluxRecord.GetValue()! }
            };

            var time = fluxRecord.GetTimeInDateTime().GetValueOrDefault();

            results.Add(new InfluxPoint(bucket, measurement, tags, fields, time));
        }

        return results;
    }

    public async Task UpdatePointAsync(InfluxPoint oldPoint, InfluxPoint newPoint) {
        await DeletePointsAsync(
            oldPoint.Measurement,
            oldPoint.Timestamp,
            oldPoint.Timestamp.AddTicks(1),
            oldPoint.Tags,
            oldPoint.Bucket
        );
        await WritePointAsync(newPoint);
    }

    public async Task DeletePointsAsync(string measurement, DateTime start, DateTime stop,
        Dictionary<string, string>? tagFilters = null,
        string? bucket = null) {
        var predicate = $"_measurement=\"{measurement}\"";

        if (tagFilters != null && tagFilters.Any())
            predicate += " AND " + string.Join(" AND ", tagFilters.Select(t => $"{t.Key}=\"{t.Value}\""));

        await _deleteApi.Delete(start, stop, predicate, bucket ?? _bucket, _org);
    }


    public async Task<IEnumerable<InfluxPoint>> QueryMeasurementAsync(string measurement, string field, DateTime start,
        Guid arduinoGuid,
        DateTime? stop = null,
        string? bucket = null) {
        var stopTime = stop ?? DateTime.UtcNow;
        var useBucket = bucket ?? _bucket;

        var flux = $@"
            from(bucket: ""{useBucket}"")
              |> range(start: {start:O}, stop: {stopTime:O})
              |> filter(fn: (r) => r._measurement == ""{measurement}"" and r._field == ""{field}"")
              |> filter(fn: (r) => r[""topic""] == ""dhbw/ai/si2023/3/temp/{arduinoGuid}"")
        ";

        return await QueryAsync(flux);
    }
}