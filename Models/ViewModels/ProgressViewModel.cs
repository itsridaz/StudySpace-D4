namespace StudySpace.Models.ViewModels;

public class ProgressViewModel
{
    public TaskStats Tasks { get; set; } = new();
    public SessionStats Sessions { get; set; } = new();
    public List<DayValue> FocusPerDay { get; set; } = new();
    public List<DayValue> TasksCompletedPerDay { get; set; } = new();
    public List<StudySession> RecentSessions { get; set; } = new();
}
