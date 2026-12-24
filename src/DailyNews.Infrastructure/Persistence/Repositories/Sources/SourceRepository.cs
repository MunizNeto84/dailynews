using Microsoft.EntityFrameworkCore;

using DailyNews.Application.Interfaces.Repositories;
using DailyNews.Domain.Entities;

namespace DailyNews.Infrastructure.Persistence.Repositories;

public class SourceRepository : ISourceRepository
{
    private readonly DailyNewsDbContext _context;
    public SourceRepository(DailyNewsDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<IReadOnlyList<Source>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sources
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Source?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sources
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Source?> GetByFeedUrlAsync(string feedUrl, CancellationToken cancellationToken = default)
    {
        return await _context.Sources
            .FirstOrDefaultAsync(s => s.FeedUrl == feedUrl, cancellationToken);
    }

    public async Task AddAsync(Source source, CancellationToken cancellationToken = default)
    {
        await _context.Sources.AddAsync(source, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Source source, CancellationToken cancellationToken = default)
    {
        _context.Sources.Update(source);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Source source, CancellationToken cancellationToken = default)
    {
        _context.Sources.Remove(source);
        await _context.SaveChangesAsync(cancellationToken);
    }
}