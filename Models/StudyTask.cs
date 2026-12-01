using System.ComponentModel.DataAnnotations;

namespace StudySpace.Models;

public class StudyTask : IEntity
{
    public int Id { get; set; }

    public string UserId { get; set; }

    [Required(ErrorMessage = "Title is required."), StringLength(150, ErrorMessage = "Title can be at most 150 characters.")]
    public string Title { get; set; }

    [StringLength(1000, ErrorMessage = "Description can be at most 1000 characters.")]
    public string Description { get; set; }

    [StringLength(60, ErrorMessage = "Subject can be at most 60 characters.")]
    public string Subject { get; set; }

    [Required, RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium or High.")]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }

    [DbManaged]
    public bool IsCompleted { get; set; }

    [DbManaged]
    public DateTime CreatedAt { get; set; }

    [DbManaged]
    public DateTime? CompletedAt { get; set; }
}
