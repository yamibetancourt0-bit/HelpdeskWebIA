using System.Security.Cryptography;
using HelpDeskIA2.Data;
using HelpDeskIA2.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA2.Services;

public sealed class TicketService(AppDbContext db, ILogger<TicketService> logger) : ITicketService
{
    public async Task<Ticket> CreateAsync(string userId, string title, string description, int statusId, int priorityId, DateTime? dueDate, CancellationToken cancellationToken = default)
    {
        var ticket = new Ticket
        {
            TicketNumber = await GenerateNumberAsync(cancellationToken),
            Title = title.Trim(),
            Description = description.Trim(),
            StatusId = statusId,
            PriorityId = priorityId,
            DueDate = dueDate?.ToUniversalTime(),
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Ticket {TicketNumber} created by {UserId}", ticket.TicketNumber, userId);
        return await db.Tickets.Include(x => x.Status).Include(x => x.Priority).FirstAsync(x => x.Id == ticket.Id, cancellationToken);
    }

    public Task<Ticket?> GetForUserAsync(int id, string userId, CancellationToken cancellationToken = default) =>
        Query().FirstOrDefaultAsync(x => x.Id == id && x.CreatedById == userId, cancellationToken);

    public Task<Ticket?> GetAsync(int id, CancellationToken cancellationToken = default) => Query().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Query().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetForUserListAsync(string userId, CancellationToken cancellationToken = default) =>
        await Query().Where(x => x.CreatedById == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    private IQueryable<Ticket> Query() => db.Tickets.AsNoTracking().Include(x => x.Status).Include(x => x.Priority).Include(x => x.CreatedBy).Include(x => x.AssignedTo);

    private async Task<string> GenerateNumberAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            Span<byte> bytes = stackalloc byte[2];
            RandomNumberGenerator.Fill(bytes);
            var candidate = $"T-{DateTime.UtcNow:yyyyMMdd}-{Convert.ToHexString(bytes)}";
            if (!await db.Tickets.AnyAsync(x => x.TicketNumber == candidate, cancellationToken)) return candidate;
        }
        throw new InvalidOperationException("No se pudo generar un número de ticket único.");
    }
}
