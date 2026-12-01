using HelpDeskIA2.Dtos;
using HelpDeskIA2.Models;

namespace HelpDeskIA2.Services;

public interface ITicketService
{
    Task<Ticket> CreateAsync(string userId, string title, string description, int statusId, int priorityId, DateTime? dueDate, CancellationToken cancellationToken = default);
    Task<Ticket?> GetForUserAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task<Ticket?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetForUserListAsync(string userId, CancellationToken cancellationToken = default);
}
