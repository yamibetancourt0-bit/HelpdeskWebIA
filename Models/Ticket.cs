namespace HelpDeskIA2.Models;

public class Ticket
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public int PriorityId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public string CreatedById { get; set; } = string.Empty;
    public string? AssignedToId { get; set; }
    public string? ResolvedById { get; set; }
    public string? ClosedById { get; set; }

    public TicketStatus Status { get; set; } = null!;
    public PriorityTicket Priority { get; set; } = null!;
    public User CreatedBy { get; set; } = null!;
    public User? AssignedTo { get; set; }
    public User? ResolvedBy { get; set; }
    public User? ClosedBy { get; set; }
}
