using System.ComponentModel.DataAnnotations;

namespace StudySpace.Models;

public class StudyNote : IEntity
{
    public int Id { get; set; }

    public string UserId { get; set; }

    [Required(ErrorMessage = "Title is required."), StringLength(150, ErrorMessage = "Title can be at most 150 characters.")]
    public string Title { get; set; }

    [StringLength(20000, ErrorMessage = "A note can be at most 20,000 characters.")]
    public string Content { get; set; }

    [StringLength(60, ErrorMessage = "Category can be at most 60 characters.")]
    public string Category { get; set; }

    [DbManaged]
    public DateTime CreatedAt { get; set; }

    [DbManaged]
    public DateTime UpdatedAt { get; set; }
}
