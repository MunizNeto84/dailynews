using DailyNews.Application.DTOs;
using DailyNews.Application.Validators;

namespace DailyNews.UnitTests.Application.Validators;

public class CreateSourceRequestValidatorTests
{
    private readonly CreateSourceRequestValidator _validator = new(); 

    [Fact]
    public void Validate_ShouldSucceed_WhenRequestIsValid()
    {
        //arrange
        var request = new CreateSourceRequest
        (
            Name: "Tecnoblog",
            Url: "https://tecnoblog.net",
            FeedUrl: "https://tecnoblog.net/feed/",
            Category: "technology",
            Language: "pt-BR"
        );

        //Act
        var result = _validator.Validate(request);

        //Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
        
    }

    [Fact]
    public void Validate_ShouldFail_WhenNameIsEmpty()
    {
        var request = new CreateSourceRequest
        (
            Name: "",
            Url: "https://tecnoblog.net",
            FeedUrl: "https://tecnoblog.net/feed/",
            Category: "technology",
            Language: "pt-BR"
        );
        

        //Act
        var result = _validator.Validate(request);

        //assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSourceRequest.Name));
    }

    [Fact]
    public void Validate_ShouldFail_WhenUrlIsInvalid()
    {
        var request = new CreateSourceRequest
        (
            Name: "Tecnoblog",
            Url: "non-a-url",
            FeedUrl: "https://tecnoblog.net/feed/",
            Category: "technology",
            Language: "pt-BR"
        );
        

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSourceRequest.Url));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFeedIsInvalid()
    {        
        var request = new CreateSourceRequest
        (
            Name: "Tecnoblog",
            Url: "https://tecnoblog.net",
            FeedUrl: "ftp://[example.com/feed](https://example.com/feed)",
            Category: "technology",
            Language: "pt-BR"
        );
        //Act
        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSourceRequest.FeedUrl));
    }
}