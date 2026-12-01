using System.ComponentModel.DataAnnotations;
using HelpDeskIA2.Models;

namespace HelpDeskIA2.ViewModels;

public class TicketFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(4000)] public string Description { get; set; } = string.Empty;
    [Required] public int StatusId { get; set; }
    [Required] public int PriorityId { get; set; }
    public DateTime? DueDate { get; set; }
    public string? AssignedToId { get; set; }
    public IEnumerable<TicketStatus> Statuses { get; set; } = [];
    public IEnumerable<PriorityTicket> Priorities { get; set; } = [];
    public IEnumerable<User> Users { get; set; } = [];
}
