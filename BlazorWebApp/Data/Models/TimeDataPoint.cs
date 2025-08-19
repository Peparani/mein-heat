namespace BlazorWebApp.Data.Models;

public class TimeDataPoint<T> {
    public TimeDataPoint(DateTime x, T y) {
        X = x;
        Y = y;
    }

    public DateTime X { get; set; }
    public T Y { get; set; }
}