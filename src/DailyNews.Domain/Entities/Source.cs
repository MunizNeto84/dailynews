namespace DailyNews.Domain.Entities;

public class Source
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Url { get; private set; }
    public string? FeedUrl { get; private set; }  
    public string? Category { get; private set; }   
    public string? Language { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastFetchedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public ICollection<Article> Articles { get; private set; } = new List<Article>();

    public Source(
        string name,
        string url,
        string feedUrl,
        string category,
        string language
    )
    {
        Id = Guid.NewGuid();
        Name = name;
        Url = url;
        FeedUrl = feedUrl;
        Category = category;
        Language = language;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
    protected Source (){}
}