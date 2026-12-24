using DailyNews.Domain.Entities;
using DailyNews.Domain.Enums;

namespace DailyNews.UnitTests.Domain.Entities;

public class ArticleTests
{
    [Fact]
    public void Create_ShouldInitializeWithPendingStatus()
    {
        //Arrange
        var sourceId = Guid.NewGuid();
        var originalTitle = "Titulo do artigo";
        var originalUrl = "http://sitedoartigo.com/titulo-do-artigo";
        var originalContent = "Conteudo do artigo completo";
        var originalLanguage = "pt-BR";

        //Act
        var article = new Article(
            sourceId, 
            originalTitle,
            originalUrl,
            originalContent,
            originalLanguage
        );

        //Assert
        Assert.NotEqual(Guid.Empty, article.Id);
        
        Assert.Equal(sourceId, article.SourceId);
        Assert.Equal(originalTitle, article.OriginalTitle);
        Assert.Equal(originalUrl, article.OriginalUrl);
        Assert.Equal(originalContent, article.OriginalContent);

        Assert.Equal(ArticleStatus.Pending, article.Status);

        Assert.Null(article.UpdatedAt);

        Assert.Null(article.Image);

        Assert.NotNull(article.Levels);
        
        Assert.Empty(article.Levels);
    }
    
}