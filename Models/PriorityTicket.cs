namespace HelpDeskIA2.Models;

public class PriorityTicket
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = [];
}
