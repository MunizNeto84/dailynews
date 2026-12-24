namespace DailyNews.Application.DTOs;

public record SourceResponse(
    Guid Id,
    string Name,
    string Url,
    string FeedUrl,
    string Category,
    string Language,
    bool IsActive,
    DateTime? LastFetchedAt,
    DateTime CreatedAt
);