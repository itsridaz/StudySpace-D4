using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudySpace.Controllers;

/// <summary>
/// Base class for every page that needs a logged-in student.
/// [Authorize] protects all child controllers, and UserId is always taken from the login cookie
/// (never from the browser), so a student can only ever see their own data.
/// </summary>
[Authorize]
public abstract class BaseController : Controller
{
    protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected string[] ModelErrors() =>
        ModelState.Values.SelectMany(v => v.Errors)
                         .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage)
                         .ToArray();
}
