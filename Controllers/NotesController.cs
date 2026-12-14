using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VTest.Db.Entities;
using VTest.Db.Repositories.Interfaces;
using VTest.Models;

namespace VTest.Controllers;

[Authorize, AutoValidateAntiforgeryToken]
public class NotesController(INoteRepository notes, ITagRepository tags, IUserRepository users) : Controller
{
    private const int PageSize = 10;

    public async Task<IActionResult> Index(int page = 1)
    {
        var userId = await GetUserIdAsync();
        var pageCount = Math.Max(1, (await notes.CountAsync(userId) + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, pageCount);

        return View(new NoteListViewModel
        {
            Notes = await notes.GetPageAsync(userId, page, PageSize),
            Page = page,
            PageCount = pageCount,
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var note = await notes.GetAsync(id, await GetUserIdAsync());
        return note is null ? NotFound() : View("Note", ToModel(note, NoteMode.View));
    }

    public Task<IActionResult> Create() => Form(new NoteViewModel { Mode = NoteMode.Create });

    [HttpPost]
    public async Task<IActionResult> Create(NoteViewModel model)
    {
        model.Mode = NoteMode.Create;
        if (!ModelState.IsValid)
        {
            return await Form(model);
        }

        var note = new NoteEntity { Name = "", Content = "", UserId = await GetUserIdAsync() };
        await ApplyAsync(model, note);
        notes.Add(note);
        await notes.SaveAsync();
        return RedirectToAction(nameof(Details), new { id = note.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var note = await notes.GetAsync(id, await GetUserIdAsync());
        return note is null ? NotFound() : await Form(ToModel(note, NoteMode.Edit));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, NoteViewModel model)
    {
        var note = await notes.GetAsync(id, await GetUserIdAsync());
        if (note is null)
        {
            return NotFound();
        }

        model.Id = id;
        model.Mode = NoteMode.Edit;
        if (!ModelState.IsValid)
        {
            return await Form(model);
        }

        await ApplyAsync(model, note);
        await notes.SaveAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await notes.GetAsync(id, await GetUserIdAsync());
        if (note is null)
        {
            return NotFound();
        }

        notes.Remove(note);
        await notes.SaveAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Form(NoteViewModel model)
    {
        model.AllTags = await tags.GetNamesAsync();
        return View("Note", model);
    }

    private async Task ApplyAsync(NoteViewModel model, NoteEntity note)
    {
        note.Name = model.Name!.Trim();
        note.Content = model.Content ?? "";

        var wanted = await tags.GetOrCreateAsync(model.Tags.Select(t => t.Trim()));
        note.NoteTags.RemoveAll(nt => !wanted.Contains(nt.Tag));
        note.NoteTags.AddRange(wanted
            .Where(tag => note.NoteTags.All(nt => nt.Tag != tag))
            .Select(tag => new NoteTagEntity { Tag = tag })
            .ToList());
    }

    private static NoteViewModel ToModel(NoteEntity note, NoteMode mode) => new()
    {
        Id = note.Id,
        Mode = mode,
        Name = note.Name,
        Content = note.Content,
        Tags = note.NoteTags.Select(nt => nt.Tag.Name).Order().ToList(),
    };

    private Task<int> GetUserIdAsync() => users.GetOrCreateIdAsync(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        User.FindFirstValue(ClaimTypes.Email) ?? User.Identity!.Name!);
}
