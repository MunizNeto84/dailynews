namespace DailyNews.Domain.Entities;

public class ArticleImage
{
    public Guid Id { get; private set; }
    public Guid ArticleId { get; private set; }
    public Article? Article { get; private set; }
    public string? PromptUsed { get; private set; }
    public string? ImagePath { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public ArticleImage(Guid articleId, string promptUsed, string imagePath)
    {
        Id = Guid.NewGuid();
        ArticleId = articleId;
        PromptUsed = promptUsed;
        ImagePath = imagePath;
        CreatedAt = DateTime.UtcNow;
    }
    protected ArticleImage (){}
}