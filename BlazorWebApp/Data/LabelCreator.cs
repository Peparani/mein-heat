namespace BlazorWebApp.Data;

public static class LabelCreator {
    // public static DateTime GetPreviousCleanTime(DateTime now, TimeInterval interval) {
    //     DateTime lastCleanTime;
    //     switch (interval) {
    //         case TimeInterval.FiveMinutes:
    //             var previous5Min = now.Minute / 5 * 5;
    //             lastCleanTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, previous5Min, 0);
    //             return lastCleanTime;
    //
    //         case TimeInterval.ThirtyMinutes:
    //             var previous30Min = now.Minute / 30 * 30;
    //             lastCleanTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, previous30Min, 0);
    //             return lastCleanTime;
    //
    //         case TimeInterval.ThreeHours:
    //             var previous3Hours = now.Hour / 3 * 3;
    //             lastCleanTime = new DateTime(now.Year, now.Month, now.Day, previous3Hours, 0, 0);
    //             return lastCleanTime;
    //
    //         default:
    //             throw new NotImplementedException("This TimeInterval case is not implemented yet.");
    //     }
    // }

    public static DateTime[] CreateLabels(DateTime start, DateTime stop, int intervals) {
        if (intervals <= 0)
            throw new ArgumentException("Intervals must be greater than 0.");

        var labels = new DateTime[intervals + 1];
        var totalDuration = stop - start;

        for (var i = 0; i <= intervals; i++)
            labels[i] = start + TimeSpan.FromTicks(totalDuration.Ticks * i / intervals);

        return labels;
    }
}