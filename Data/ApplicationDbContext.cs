using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudySpace.Models;

namespace StudySpace.Data;

/// <summary>
/// EF Core context used only for ASP.NET Core Identity tables (AspNetUsers, AspNetRoles, ...).
/// All StudySpace data (tasks, notes, sessions) is accessed with Dapper repositories.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
}
