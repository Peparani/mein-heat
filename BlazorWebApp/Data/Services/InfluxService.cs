using InfluxDB.Client;


namespace BlazorWebApp.Data.Services;

public class InfluxService : IDisposable {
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
        var token = config["InfluxDB:Token"] ??
                    throw new InvalidOperationException("InfluxDB Token is required.");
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

        _client = InfluxDBClientFactory.Create(host, token.ToCharArray());
        _writeApi = _client.GetWriteApiAsync();
        _queryApi = _client.GetQueryApi();
        _deleteApi = _client.GetDeleteApi();
    }

    public void Dispose() {
        _client.Dispose();
    }

    public static async Task testing() {
        var Token = "";
        using var client = new InfluxDBClient("http://localhost:8086", Token);

        var flux = "from(bucket:\"temperature-sensors\") |> range(start: 0)";

        var queryApi = client.GetQueryApi();

        //
        // QueryData
        //
        var tables = await queryApi.QueryAsync(flux, "org_id");
        tables.ForEach(table => {
            table.Records.ForEach(record => {
                Console.WriteLine($"{record.GetTime()}: {record.GetValueByKey("_value")}");
            });
        });
    }
}