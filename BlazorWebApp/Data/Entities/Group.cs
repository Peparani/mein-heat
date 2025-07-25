using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Entities;

public class Group {
    [Key] public Guid GroupId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    public List<AdminGroup> AdminGroups { get; set; } = new();
    public List<GroupUser> GroupUsers { get; set; } = new();
    public List<ArduinoGroup> ArduinoGroups { get; set; } = new();
}