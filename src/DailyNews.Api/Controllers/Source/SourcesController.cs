using DailyNews.Application.DTOs;
using DailyNews.Application.Interfaces.Repositories;
using DailyNews.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DailyNews.Api.Controllers; 

[ApiController]
[Route("api/v1/[controller]")]
public class SourceController: ControllerBase
{
    private readonly ISourceRepository _sourceRepository;
    private readonly IValidator<CreateSourceRequest> _createValidator;

    public SourceController(
        ISourceRepository sourceRepository,
        IValidator<CreateSourceRequest> createValidator
    )
    {
        _sourceRepository = sourceRepository;
        _createValidator = createValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SourceResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var sources = await _sourceRepository.GetAllAsync(cancellationToken);
        
        var responses = sources.Select(MapToResponse);

        return Ok(responses);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SourceResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var source = await _sourceRepository.GetByIdAsync(id ,cancellationToken);
        
        if (source is null)
            return NotFound();

        return Ok(MapToResponse(source));
    }

    [HttpPost]
    public async Task<ActionResult<SourceResponse>> Create(
        CreateSourceRequest request, CancellationToken cancellationToken
    )
    {
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(
                validationResult.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                })
            );
        }

        var existing = await _sourceRepository.GetByFeedUrlAsync(request.FeedUrl, cancellationToken);
        
        if (existing is not null)
            return Conflict(new { message = "A source with this feed URL already exists." });

        var source = new Source(
            request.Name,
            request.Url,
            request.FeedUrl,
            request.Category,
            request.Language
        );

        await _sourceRepository.AddAsync(source, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = source.Id},
            MapToResponse(source)
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var source = await _sourceRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (source is null)
            return NotFound();

        await _sourceRepository.DeleteAsync(
            source,
            cancellationToken);

        return NoContent();
    }

    private static SourceResponse MapToResponse(Source source) => new
    (
        source.Id,
        source.Name!,
        source.Url!,
        source.FeedUrl!,
        source.Category!,
        source.Language!,
        source.IsActive,
        source.LastFetchedAt,
        source.CreatedAt
    );
}