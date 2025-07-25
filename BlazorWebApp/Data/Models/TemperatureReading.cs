namespace BlazorWebApp.Data.Entities;

public class TemperatureReading {
    //WIP: this structure is just for testing purposes
    public DateTime Time { get; set; }
    public string Sensor { get; set; } = string.Empty;
    public float Temperature { get; set; }
}