using TicketAPI.Models;
using TicketAPI.Repositories;

namespace TicketAPI.Services;

public sealed class CommentService : ICommentService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ICommentRepository _commentRepository;

    public CommentService(ITicketRepository ticketRepository, ICommentRepository commentRepository)
    {
        _ticketRepository = ticketRepository;
        _commentRepository = commentRepository;
    }

    public async Task<Comment?> AddToTicketAsync(int ticketId, string message, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, includeComments: false, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        var comment = new Comment
        {
            TicketId = ticketId,
            Message = message.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        return await _commentRepository.AddAsync(comment, cancellationToken);
    }

    public async Task<List<Comment>?> GetForTicketAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, includeComments: false, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        return await _commentRepository.GetByTicketIdAsync(ticketId, cancellationToken);
    }
}

