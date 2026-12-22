using DailyNews.Domain.Enums;

namespace DailyNews.Domain.Entities;

public class ArticleLevel
{
    public Guid Id { get; private set; }
    public Guid ArticleId { get; private set; }
    public Article? Article { get; private set; }
    public EnglishLevel Level { get; private set; } 
    public string? Title { get; private set; }
    public string? Content { get; private set; }
    public string? KeyVocabulary { get; private set; }
    public string? AudioPath { get; private set; }
    public int? AudioDurationSeconds { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public ArticleLevel(
        Guid articleId,
        EnglishLevel level,
        string title,
        string content,
        string keyVocabulary
    )
    {
        Id = Guid.NewGuid();
        ArticleId = articleId;
        Level = level;
        Title = title;
        Content = content;
        KeyVocabulary = keyVocabulary;
        AudioPath = null;
        AudioDurationSeconds = null;
        CreatedAt = DateTime.UtcNow;
    }
    protected ArticleLevel (){}
}
