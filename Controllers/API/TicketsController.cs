using System.Security.Claims;
using HelpDeskIA2.Dtos;
using HelpDeskIA2.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA2.Controllers.API;

[ApiController]
[Route("api/tickets")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class TicketsController(ITicketService tickets) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetAll(CancellationToken cancellationToken) => Ok((await tickets.GetForUserListAsync(UserId(), cancellationToken)).Select(Map));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetForUserAsync(id, UserId(), cancellationToken);
        return ticket is null ? NotFound() : Ok(Map(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await tickets.CreateAsync(UserId(), request.Title, request.Description, request.StatusId, request.PriorityId, request.DueDate, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, Map(ticket));
    }

    private static TicketResponse Map(HelpDeskIA2.Models.Ticket ticket) => new(ticket.Id, ticket.TicketNumber, ticket.Title, ticket.Description, ticket.Status.Name, ticket.Priority.Name, ticket.CreatedAt, ticket.UpdatedAt, ticket.DueDate, ticket.CreatedById, ticket.AssignedToId);
    private string UserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("JWT sin identificador de usuario.");
}
