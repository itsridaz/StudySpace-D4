namespace StudySpace.Models.ViewModels;

public class FocusViewModel
{
    public List<StudyTask> PendingTasks { get; set; } = new();
    public SessionStats Stats { get; set; } = new();
    public List<StudySession> Recent { get; set; } = new();
    public int DailyGoalMinutes { get; set; }
    public int? SelectedTaskId { get; set; }

    public int GoalPercent => DailyGoalMinutes <= 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * Stats.TodayMinutes / DailyGoalMinutes));
}
