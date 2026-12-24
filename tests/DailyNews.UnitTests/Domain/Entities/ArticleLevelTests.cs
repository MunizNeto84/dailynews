using DailyNews.Domain.Entities;
using DailyNews.Domain.Enums;

namespace DailyNews.UnitTests.Domain.Entities;

public class ArticleLevelTests
{
    [Fact]
    public void Create_ShouldInitializeWithoutAudio()
    {
        //Arrange
        var articleId = Guid.NewGuid();
        var level = EnglishLevel.B1_B2;
        var title = "titulo do artigo";
        var content = "Conteudo do artigo completo";
        var keyVocabulary = "[]";

        //Act
        var articleLevel = new ArticleLevel(
            articleId, 
            level,
            title,
            content,
            keyVocabulary
        );

        //Assert
        Assert.NotEqual(Guid.Empty, articleLevel.Id);
        
        Assert.Equal(articleId, articleLevel.ArticleId);
        Assert.Equal(level, articleLevel.Level);
        Assert.Equal(title, articleLevel.Title);
        Assert.Equal(content, articleLevel.Content);
        Assert.Equal(keyVocabulary, articleLevel.KeyVocabulary);

        Assert.Null(articleLevel.AudioPath);

        Assert.Null(articleLevel.AudioDurationSeconds);
    }
    
}