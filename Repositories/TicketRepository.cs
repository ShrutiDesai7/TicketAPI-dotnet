using Microsoft.EntityFrameworkCore;
using TicketAPI.Data;
using TicketAPI.Models;

namespace TicketAPI.Repositories;

public sealed class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _dbContext;

    public TicketRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Ticket?> GetByIdAsync(int id, bool includeComments = false, CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> query = _dbContext.Tickets;

        if (includeComments)
        {
            query = query.Include(t => t.Comments);
        }

        return query.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.Tickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.Tickets.Update(ticket);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.Tickets.Remove(ticket);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}

