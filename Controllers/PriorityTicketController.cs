using HelpDeskIA2.Data;
using HelpDeskIA2.Models;
using HelpDeskIA2.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA2.Controllers;

[Authorize(Roles = "Admin")]
public sealed class PriorityTicketController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.PriorityTickets.AsNoTracking().OrderBy(x => x.Name).ToListAsync());
    [HttpGet] public IActionResult Create() => View(new CatalogViewModel());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(CatalogViewModel model) { if (!ModelState.IsValid) return View(model); if (await db.PriorityTickets.AnyAsync(x => x.Name == model.Name)) ModelState.AddModelError(nameof(model.Name), "El nombre ya existe."); if (!ModelState.IsValid) return View(model); db.PriorityTickets.Add(new PriorityTicket { Name = model.Name.Trim(), CreatedAt = DateTime.UtcNow }); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [HttpGet] public async Task<IActionResult> Edit(int id) { var item = await db.PriorityTickets.FindAsync(id); return item is null ? NotFound() : View(new CatalogViewModel { Id = id, Name = item.Name }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(CatalogViewModel model) { if (!ModelState.IsValid) return View(model); var item = await db.PriorityTickets.FindAsync(model.Id); if (item is null) return NotFound(); if (await db.PriorityTickets.AnyAsync(x => x.Id != model.Id && x.Name == model.Name)) ModelState.AddModelError(nameof(model.Name), "El nombre ya existe."); if (!ModelState.IsValid) return View(model); item.Name = model.Name.Trim(); item.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
}
