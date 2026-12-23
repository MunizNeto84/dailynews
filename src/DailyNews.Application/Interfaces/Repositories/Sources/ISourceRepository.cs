using DailyNews.Domain.Entities;

namespace DailyNews.Application.Interfaces.Repositories;

public interface ISourceRepository
{
    Task<IReadOnlyList<Source>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Source?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Source?> GetByFeedUrlAsync(string feedUrl, CancellationToken cancellationToken = default);
    Task AddAsync(Source source, CancellationToken cancellationToken = default);
    Task UpdateAsync(Source source, CancellationToken cancellationToken = default);
    Task DeleteAsync(Source source, CancellationToken cancellationToken = default);
}