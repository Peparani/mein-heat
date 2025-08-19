using System.ComponentModel;


namespace BlazorWebApp.Data.Models;

public enum TimeInterval {
    [Description("5 Minutes")] FiveMinutes,

    [Description("30 Minutes")] ThirtyMinutes,

    [Description("3 Hours")] ThreeHours
}