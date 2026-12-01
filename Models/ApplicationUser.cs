using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StudySpace.Models;

/// <summary>Customised Identity user: a student account with extra profile fields.</summary>
public class ApplicationUser : IdentityUser
{
    [PersonalData, StringLength(100)]
    public string FullName { get; set; }

    [PersonalData, StringLength(120)]
    public string University { get; set; }

    [PersonalData, StringLength(100)]
    public string Major { get; set; }

    /// <summary>Daily focus goal in minutes (shown on the dashboard and focus page).</summary>
    public int DailyGoalMinutes { get; set; } = 120;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
