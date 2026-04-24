using Microsoft.AspNetCore.Mvc;
using TicketAPI.Models;
using TicketAPI.Services;

namespace TicketAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ICommentService _commentService;

    public TicketsController(ITicketService ticketService, ICommentService commentService)
    {
        _ticketService = ticketService;
        _commentService = commentService;
    }

    // Create Ticket
    [HttpPost]
    [ProducesResponseType(typeof(Ticket), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Title is required." });
        }

        var created = await _ticketService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetTicketById), new { id = created.Id }, created);
    }

    // Get All Tickets
    [HttpGet]
    [ProducesResponseType(typeof(List<Ticket>), StatusCodes.Status200OK)]
    public Task<List<Ticket>> GetAllTickets(CancellationToken cancellationToken)
    {
        return _ticketService.GetAllAsync(cancellationToken);
    }

    // (Helpful for CreatedAtAction)
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Ticket), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTicketById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    // Update Ticket Status
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(Ticket), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateTicketStatus(
        [FromRoute] int id,
        [FromBody] UpdateTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await _ticketService.UpdateStatusAsync(id, request.Status, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    // Delete Ticket
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTicket([FromRoute] int id, CancellationToken cancellationToken)
    {
        var deleted = await _ticketService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    // Add Comment to Ticket
    [HttpPost("{id:int}/comments")]
    [ProducesResponseType(typeof(Comment), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddCommentToTicket(
        [FromRoute] int id,
        [FromBody] AddCommentRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Message is required." });
        }

        var created = await _commentService.AddToTicketAsync(id, request.Message, cancellationToken);
        if (created is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetCommentsForTicket), new { id }, created);
    }

    // Get Comments for a Ticket
    [HttpGet("{id:int}/comments")]
    [ProducesResponseType(typeof(List<Comment>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCommentsForTicket([FromRoute] int id, CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetForTicketAsync(id, cancellationToken);
        return comments is null ? NotFound() : Ok(comments);
    }
}
