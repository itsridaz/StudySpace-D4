namespace StudySpace.Models.ViewModels;

public class StatCardsViewModel
{
    public TaskStats Tasks { get; set; } = new();
    public SessionStats Sessions { get; set; } = new();
}
