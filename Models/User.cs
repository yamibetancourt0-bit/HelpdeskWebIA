using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA2.Models;

public class User : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Ticket> CreatedTickets { get; set; } = [];
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<Ticket> ResolvedTickets { get; set; } = [];
    public ICollection<Ticket> ClosedTickets { get; set; } = [];
}
