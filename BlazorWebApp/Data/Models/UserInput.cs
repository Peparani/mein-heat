using System.ComponentModel.DataAnnotations;


namespace BlazorWebApp.Data.Models;

public class UserInput {
    [Required] public string? SSID { get; set; }

    [Required] public string? Password { get; set; }

    [Required] public string? MqttUser { get; set; }

    [Required] public string? MqttPass { get; set; }

    [Required] public string? Broker { get; set; }

    [Required] public string? Topic { get; set; }

    [Required] public string? RoomName { get; set; }

    [Required] public string? RoomDescription { get; set; }
}