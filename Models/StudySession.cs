using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudySpace.Models;

/// <summary>A completed focus (Pomodoro) session.</summary>
public class StudySession : IEntity
{
    public int Id { get; set; }

    public string UserId { get; set; }

    public int? TaskId { get; set; }

    [Range(1, 180, ErrorMessage = "Duration must be between 1 and 180 minutes.")]
    public int DurationMinutes { get; set; }

    [DbManaged]
    public DateTime CompletedAt { get; set; }

    /// <summary>Filled by a JOIN when listing sessions; not a column of StudySessions.</summary>
    [NotMapped]
    public string TaskTitle { get; set; }
}
