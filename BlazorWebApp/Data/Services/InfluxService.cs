using System.Text;
using InfluxDB.Client;


namespace BlazorWebApp.Data.Services;

public interface IInfluxService {
    Task Testing();
    Task<string?> CustomFlux(string flux);
    Task<string> GetTestTime();
}

public class InfluxService : IInfluxService, IDisposable {
    // public async Task InsertMeasurementAsync(string measurement, double value) {
    //     // Write by Point
    //     var point = PointData.Measurement(measurement)
    //         .Tag()
    //         .Field("value", value)
    //         .Timestamp(DateTime.UtcNow, WritePrecision.Ns);
    //
    //     _writeApi.WritePoint(point, _bucket, _org);
    //     // Write by LineProtocol
    //     // _writeApi.WriteRecord($"{temperature},value={value}", WritePrecision.Ns, _bucket, _org);
    //     // Write by POCO
    //     var temperature = new Temperature { Value = value, Time = DateTime.UtcNow };
    //     _writeApi.WriteMeasurement(temperature, WritePrecision.Ns, _bucket, _org);
    // }
    private readonly string _bucket;
    private readonly InfluxDBClient _client;
    private readonly DeleteApi _deleteApi;
    private readonly string _org;
    private readonly QueryApi _queryApi;
    private readonly WriteApiAsync _writeApi;

    public InfluxService(IConfiguration config) {
        var host = config["InfluxDB:Host"] ??
                   throw new InvalidOperationException("InfluxDB Host is required.");
        // var token = config["InfluxDB:Token"] ??
        //             throw new InvalidOperationException("InfluxDB Token is required.");
        var token = "9B5wBBRhffkzrDxz015xl9YHtJNKKSSLq14hMaL4km8oVxkoxWVKXqXnueQLOV49cny3srmH_i5rmy7-WcaKTQ==";
        _bucket = config["InfluxDB:Bucket"] ??
                  throw new InvalidOperationException("InfluxDB Bucket is required.");
        _org = config["InfluxDB:Org"] ??
               throw new InvalidOperationException("InfluxDB Org is required.");

        // var host = Environment.GetEnvironmentVariable("InfluxDB_Host") ??
        //            throw new InvalidOperationException("InfluxDB Host is required.");
        // var token = Environment.GetEnvironmentVariable("InfluxDB_Token") ??
        //             throw new InvalidOperationException("InfluxDB Token is required.");
        // _bucket = Environment.GetEnvironmentVariable("InfluxDB_Bucket") ??
        //           throw new InvalidOperationException("InfluxDB Bucket is required.");
        // _org = Environment.GetEnvironmentVariable("InfluxDB_Org") ??
        //        throw new InvalidOperationException("InfluxDB Org is required.");

        _client = new InfluxDBClient(host, token);
        _writeApi = _client.GetWriteApiAsync();
        _queryApi = _client.GetQueryApi();
        _deleteApi = _client.GetDeleteApi();
    }

    public void Dispose() {
        _client.Dispose();
    }

    public async Task Testing() {
        var flux = "from(bucket:\"temperature-sensors\") |> range(start: 0)";

        // var queryApi = _client.GetQueryApi();
        //
        // //
        // // QueryData
        // //
        // var tables = await queryApi.QueryAsync(flux, "org_id");
        // tables.ForEach(table => {
        //     table.Records.ForEach(record => {
        //         Console.WriteLine($"{record.GetTime()}: {record.GetValueByKey("_value")}");
        //     });
        // });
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
}