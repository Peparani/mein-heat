using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class Arduino {
    [Key] public Guid ArduinoId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public List<ArduinoGroup> ArduinoGroups { get; set; } = new();
}