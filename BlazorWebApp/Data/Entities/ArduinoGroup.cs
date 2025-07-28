using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class ArduinoGroup {
    [Key] public Guid ArduinoGroupId { get; set; } = Guid.NewGuid();
    public Guid ArduinoId { get; set; } = Guid.Empty;
    public Arduino Arduino { get; set; } = null!;
    public Guid GroupId { get; set; } = Guid.Empty;
    public Group Group { get; set; } = null!;
}