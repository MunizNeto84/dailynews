namespace DailyNews.Application.DTOs;

public record CreateSourceRequest(
    string Name,
    string Url,
    string FeedUrl,
    string Category,
    string Language
);
