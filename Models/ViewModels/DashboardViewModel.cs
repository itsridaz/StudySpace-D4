namespace StudySpace.Models.ViewModels;

public class DashboardViewModel
{
    public string FullName { get; set; }
    public string Greeting { get; set; }
    public int DailyGoalMinutes { get; set; }
    public int NoteCount { get; set; }

    public TaskStats Tasks { get; set; } = new();
    public SessionStats Sessions { get; set; } = new();

    public List<StudyTask> Recent { get; set; } = new();
    public List<StudySession> TodaySessions { get; set; } = new();
    public List<DayValue> WeeklyMinutes { get; set; } = new();

    public int GoalPercent => DailyGoalMinutes <= 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * Sessions.TodayMinutes / DailyGoalMinutes));
}
