using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Controllers;

public class SettingsController : BaseController
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public SettingsController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");
        return View(BuildViewModel(user, null));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Profile")] ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid) return View("Index", BuildViewModel(user, model));

        user.FullName = model.FullName.Trim();
        user.University = string.IsNullOrWhiteSpace(model.University) ? null : model.University.Trim();
        user.Major = string.IsNullOrWhiteSpace(model.Major) ? null : model.Major.Trim();
        user.DailyGoalMinutes = model.DailyGoalMinutes;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            ViewData["ProfileErrors"] = result.Errors.Select(e => e.Description).ToList();
            return View("Index", BuildViewModel(user, model));
        }

        await _signInManager.RefreshSignInAsync(user); // refreshes the FullName claim in the cookie
        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "PasswordForm")] ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid) return View("Index", BuildViewModel(user, null));

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            ViewData["PasswordErrors"] = result.Errors.Select(e => e.Description).ToList();
            return View("Index", BuildViewModel(user, null));
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }

    private static SettingsViewModel BuildViewModel(ApplicationUser user, ProfileViewModel profile) => new()
    {
        Email = user.Email,
        MemberSince = user.CreatedAt,
        Profile = profile ?? new ProfileViewModel
        {
            FullName = user.FullName,
            University = user.University,
            Major = user.Major,
            DailyGoalMinutes = user.DailyGoalMinutes
        }
    };
}
