namespace StudySpace.Models.ViewModels;

public class TaskStats
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Overdue { get; set; }

    public int CompletionRate => Total == 0 ? 0 : (int)Math.Round(100.0 * Completed / Total);
}

public class SessionStats
{
    public int TotalSessions { get; set; }
    public int TotalMinutes { get; set; }
    public int TodaySessions { get; set; }
    public int TodayMinutes { get; set; }
    public int WeekMinutes { get; set; }
}

/// <summary>One point of a daily chart (a date and a number).</summary>
public class DayValue
{
    public DateTime Date { get; set; }
    public int Value { get; set; }

    /// <summary>Returns exactly <paramref name="days"/> items (oldest first); days without data get 0.</summary>
    public static List<DayValue> FillDays(IEnumerable<DayValue> rows, int days)
    {
        var map = rows.ToDictionary(r => r.Date.Date, r => r.Value);
        var list = new List<DayValue>();
        for (int i = days - 1; i >= 0; i--)
        {
            var day = DateTime.Today.AddDays(-i);
            list.Add(new DayValue { Date = day, Value = map.TryGetValue(day, out var v) ? v : 0 });
        }
        return list;
    }
}

public static class TimeFormat
{
    /// <summary>90 -> "1h 30m", 25 -> "25m".</summary>
    public static string Duration(int minutes)
    {
        if (minutes < 60) return $"{minutes}m";
        var h = minutes / 60;
        var m = minutes % 60;
        return m == 0 ? $"{h}h" : $"{h}h {m}m";
    }
}
