using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class TodosController(AppDbContext db) : Controller
{
    // GET /Todos : lista; ato që nuk janë kryer shfaqen të parat
    public async Task<IActionResult> Index()
    {
        var items = await db.Todos
            .OrderBy(t => t.IsDone)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(items);
    }

    // GET /Todos/Create : forma e zbrazët
    public IActionResult Create() => View();

    // POST /Todos/Create : ruan detyrën e re (Bind kufizon fushat që pranohen nga forma)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Notes")] TodoItem item)
    {
        if (!ModelState.IsValid) return View(item);

        db.Todos.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Todos/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Todos.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    // POST /Todos/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Title,Notes")] TodoItem input)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        if (!ModelState.IsValid) return View(item);

        item.Title = input.Title;
        item.Notes = input.Notes;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Toggle/5 : e shënon si të kryer / të pakryer
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();

        item.IsDone = !item.IsDone;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is not null)
        {
            db.Todos.Remove(item);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
