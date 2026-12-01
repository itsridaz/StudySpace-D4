namespace StudySpace.Models;

/// <summary>Every table row that belongs to a student has an Id and the owner's UserId.</summary>
public interface IEntity
{
    int Id { get; set; }
    string UserId { get; set; }
}

/// <summary>Marks a column the database fills in itself (defaults, timestamps), so the generic INSERT/UPDATE skips it.</summary>
[AttributeUsage(AttributeTargets.Property)]
public class DbManagedAttribute : Attribute
{
}
