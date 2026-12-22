using DailyNews.Domain.Enums;

namespace DailyNews.Domain.Entities;

public class Article
{
    public Guid Id { get; private set; }
    public Guid SourceId { get; private set; }
    public Source? Source { get; private set; }
    public string? OriginalTitle { get; private set; } 
    public string? OriginalUrl { get; private set; }
    public string? OriginalContent { get; private set; }
    public string? OriginalLanguage { get; private set; }
    public DateTime PublishedAt { get; private set; }
    public ArticleStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public ICollection<ArticleLevel> Levels { get; private set; } = new List<ArticleLevel>();

    public ArticleImage? Image { get; private set; }

    public Article(
        Guid sourceId,
        string originalTitle, 
        string originalUrl,
        string originalContent,
        string originalLanguage
        )
    {
        Id = Guid.NewGuid();
        SourceId = sourceId;
        OriginalTitle = originalTitle;
        OriginalUrl = originalUrl;
        OriginalContent = originalContent;
        OriginalLanguage = originalLanguage;
        CreatedAt = DateTime.UtcNow;
        Status = ArticleStatus.Pending;
        PublishedAt = DateTime.UtcNow;
    }
    protected Article (){}
}

