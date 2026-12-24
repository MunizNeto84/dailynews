using DailyNews.Application.DTOs;
using FluentValidation;

namespace DailyNews.Application.Validators;

public class CreateSourceRequestValidator : AbstractValidator<CreateSourceRequest>
{
    private static bool BeValidUrl(string url) =>
    Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    public CreateSourceRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);
        
        RuleFor(x => x.Url)
            .NotEmpty()
            .MaximumLength(500)
            .Must(BeValidUrl);

        RuleFor(x => x.FeedUrl)
            .NotEmpty()
            .MaximumLength(500)
            .Must(BeValidUrl);

        RuleFor(x => x.Category)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Language)
            .NotEmpty()
            .MaximumLength(20);           
    }
}