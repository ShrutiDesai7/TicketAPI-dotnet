using TicketAPI.Models;

namespace TicketAPI.Repositories;

public interface ICommentRepository
{
    Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken = default);
    Task<List<Comment>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default);
}

