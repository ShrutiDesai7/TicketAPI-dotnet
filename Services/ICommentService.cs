using TicketAPI.Models;

namespace TicketAPI.Services;

public interface ICommentService
{
    Task<Comment?> AddToTicketAsync(int ticketId, string message, CancellationToken cancellationToken = default);
    Task<List<Comment>?> GetForTicketAsync(int ticketId, CancellationToken cancellationToken = default);
}

