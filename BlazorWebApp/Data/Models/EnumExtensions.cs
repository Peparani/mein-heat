using System.ComponentModel;


namespace BlazorWebApp.Data.Models;

public static class EnumExtensions {
    public static string GetDescription(this TimeInterval interval) {
        var field = interval.GetType().GetField(interval.ToString());
        var attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
        return attr?.Description ?? interval.ToString();
    }
}