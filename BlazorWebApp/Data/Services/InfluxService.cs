using BlazorWebApp.Data.Entities;
using InfluxDB3.Client;
using InfluxDB3.Client.Write;


namespace BlazorWebApp.Data.Services;

public class InfluxService {
    private readonly string _bucket;

    private readonly InfluxDBClient _client;

    public InfluxService(IConfiguration config) {
        var host = config["InfluxDB:Host"];
        var token = config["InfluxDB:Token"];
        var bucket = config["InfluxDB:Bucket"];
        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(bucket))
            throw new Exception("InfluxDB Host, Token and Bucket are required. Please add them in a .env file.");
        _client = new InfluxDBClient(host, token, database: bucket);
    }


    //This function inserts a test value into the influx database
    public async Task InsertTemperatureAsync(string sensor, double temperature) {
        //var record = "temperatures,sensor=sensor01 temperature=999.9";
        var point = PointData.Measurement("temperatures")
            .SetTag("sensor", sensor)
            .SetField("temperature", temperature)
            .SetTimestamp(DateTime.UtcNow);
        await _client.WritePointAsync(point);
        Console.WriteLine("Successfully inserted temperature");
    }

    //This function sends a query to the influx database
    public async Task<List<TemperatureReading>> TestSelectTemperature() {
        const string sql = "select time,sensor,temperature from temperatures order by time desc limit 10";
        var readings = new List<TemperatureReading>();
        await foreach (var row in _client.Query(sql)) {
            var nanosString = row[0]?.ToString() ?? "0";
            long nano = 0;
            long.TryParse(nanosString, out nano);

            readings.Add(new TemperatureReading {
                Time = DateTimeOffset.FromUnixTimeMilliseconds(nano / 1_000_000).UtcDateTime,
                Sensor = row[1]?.ToString() ?? "unknown",
                Temperature = float.Parse(row[2]?.ToString() ?? "-99.9")
            });
        }

        return readings;
    }
}