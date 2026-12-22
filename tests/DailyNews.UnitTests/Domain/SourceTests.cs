using DailyNews.Domain.Entities;

namespace DailyNews.UnitTests.Domain.Entities;

public class SourceTests
{
    [Fact]
    public void Create_ShouldInitializeWithValidDefaults()
    {
        //Arrange
        var name = "Tecnoblog";
        var url = "https://tecnoblog.net";
        var feedUrl = "https://tecnoblog.net/feed/";
        var category = "technology";
        var language = "pt-BR";

        //Act
        var source = new Source(
            name, 
            url,
            feedUrl,
            category,
            language
        );

        //Assert
        Assert.NotEqual(Guid.Empty, source.Id);
        
        Assert.Equal(name, source.Name);
        Assert.Equal(url, source.Url);
        Assert.Equal(feedUrl, source.FeedUrl);
        Assert.Equal(category, source.Category);
        Assert.Equal(language, source.Language);

        Assert.True(source.IsActive);

        Assert.Null(source.LastFetchedAt);

        Assert.NotNull(source.Articles);

        Assert.Empty(source.Articles);
        
        Assert.True(source.CreatedAt <= DateTime.UtcNow);
    }
    
}