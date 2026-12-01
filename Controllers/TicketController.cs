using System.Security.Claims;
using HelpDeskIA2.Data;
using HelpDeskIA2.Services;
using HelpDeskIA2.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA2.Controllers;

[Authorize]
public sealed class TicketController(ITicketService tickets, AppDbContext db) : Controller
{
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index() => View(await tickets.GetAllAsync());

    public async Task<IActionResult> MyTickets() => View(await tickets.GetForUserListAsync(UserId()));

    [Authorize(Roles = "Admin")]
    [HttpGet] public async Task<IActionResult> Create() => View(await FormAsync(new TicketFormViewModel()));

    [HttpGet] public async Task<IActionResult> CreateUserTicket() => View(await FormAsync(new TicketFormViewModel()));

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(TicketFormViewModel model) => CreateCore(model, "Create");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> CreateUserTicket(TicketFormViewModel model) => CreateCore(model, "CreateUserTicket");

    [Authorize(Roles = "Admin")]
    [HttpGet] public async Task<IActionResult> Edit(int id) { var ticket = await tickets.GetAsync(id); return ticket is null ? NotFound() : View(await FormAsync(new TicketFormViewModel { Id = id, Title = ticket.Title, Description = ticket.Description, StatusId = ticket.StatusId, PriorityId = ticket.PriorityId, DueDate = ticket.DueDate, AssignedToId = ticket.AssignedToId })); }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TicketFormViewModel model)
    {
        if (!ModelState.IsValid) return View(await FormAsync(model));
        var ticket = await db.Tickets.FirstOrDefaultAsync(x => x.Id == model.Id);
        if (ticket is null) return NotFound();
        ticket.Title = model.Title.Trim(); ticket.Description = model.Description.Trim(); ticket.StatusId = model.StatusId; ticket.PriorityId = model.PriorityId; ticket.DueDate = model.DueDate?.ToUniversalTime(); ticket.AssignedToId = model.AssignedToId; ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { var ticket = await db.Tickets.FindAsync(id); if (ticket is null) return NotFound(); db.Tickets.Remove(ticket); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = User.IsInRole("Admin") ? await tickets.GetAsync(id) : await tickets.GetForUserAsync(id, UserId());
        return ticket is null ? NotFound() : View(ticket);
    }

    private async Task<IActionResult> CreateCore(TicketFormViewModel model, string view)
    {
        if (!ModelState.IsValid) return View(view, await FormAsync(model));
        await tickets.CreateAsync(UserId(), model.Title, model.Description, model.StatusId, model.PriorityId, model.DueDate);
        return RedirectToAction(User.IsInRole("Admin") ? nameof(Index) : nameof(MyTickets));
    }
    private async Task<TicketFormViewModel> FormAsync(TicketFormViewModel model) { model.Statuses = await db.TicketStatuses.AsNoTracking().OrderBy(x => x.Name).ToListAsync(); model.Priorities = await db.PriorityTickets.AsNoTracking().OrderBy(x => x.Name).ToListAsync(); model.Users = await db.Users.AsNoTracking().OrderBy(x => x.FullName).ToListAsync(); return model; }
    private string UserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Usuario no autenticado.");
}
