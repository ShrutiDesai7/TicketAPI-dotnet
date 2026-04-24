using TicketAPI.Models;
using TicketAPI.Repositories;

namespace TicketAPI.Services;

public sealed class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public Task<List<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _ticketRepository.GetAllAsync(cancellationToken);
    }

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _ticketRepository.GetByIdAsync(id, includeComments: false, cancellationToken);
    }

    public Task<Ticket> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Status = TicketStatus.Open,
            Priority = request.Priority,
            CreatedAt = DateTime.UtcNow
        };

        return _ticketRepository.AddAsync(ticket, cancellationToken);
    }

    public async Task<Ticket?> UpdateStatusAsync(int id, TicketStatus status, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, includeComments: false, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        ticket.Status = status;
        await _ticketRepository.UpdateAsync(ticket, cancellationToken);

        return ticket;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, includeComments: false, cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        await _ticketRepository.DeleteAsync(ticket, cancellationToken);
        return true;
    }
}
