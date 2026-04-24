using TicketAPI.Models;

namespace TicketAPI.Services;

public interface ITicketService
{
    Task<Ticket> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Ticket?> UpdateStatusAsync(int id, TicketStatus status, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
