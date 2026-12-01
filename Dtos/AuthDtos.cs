using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA2.Dtos;

public sealed class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc);

public sealed class CreateTicketRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int StatusId { get; set; }

    [Range(1, int.MaxValue)]
    public int PriorityId { get; set; }

    public DateTime? DueDate { get; set; }
}

public sealed record TicketResponse(
    int Id,
    string TicketNumber,
    string Title,
    string Description,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DueDate,
    string CreatedById,
    string? AssignedToId);
