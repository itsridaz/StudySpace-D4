using Microsoft.AspNetCore.Mvc;
using StudySpace.Interfaces;
using StudySpace.Models;

namespace StudySpace.Controllers;

public class NotesController : BaseController
{
    private readonly INoteRepository _notes;

    public NotesController(INoteRepository notes) => _notes = notes;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> List(string search, string category)
    {
        var notes = await _notes.GetAllAsync(UserId, search, category);
        var categories = await _notes.GetCategoriesAsync(UserId);
        return Json(new { notes, categories });
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] StudyNote model)
    {
        if (model == null || !ModelState.IsValid)
            return BadRequest(new { errors = model == null ? new[] { "No data received." } : ModelErrors() });

        model.UserId = UserId;
        model.Title = model.Title.Trim();
        model.Content = string.IsNullOrWhiteSpace(model.Content) ? null : model.Content;
        model.Category = string.IsNullOrWhiteSpace(model.Category) ? null : model.Category.Trim();

        if (model.Id == 0)
        {
            model.Id = await _notes.AddAsync(model);
        }
        else if (!await _notes.UpdateAsync(model))
        {
            return NotFound(new { errors = new[] { "Note not found." } });
        }

        return Json(new { success = true, id = model.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _notes.DeleteAsync(id, UserId))
            return NotFound(new { errors = new[] { "Note not found." } });
        return Json(new { success = true });
    }
}
