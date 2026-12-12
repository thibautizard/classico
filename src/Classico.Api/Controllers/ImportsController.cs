using Classico.Application.Books;
using Classico.Domain.Books;
using Microsoft.AspNetCore.Mvc;

namespace Classico.Api.Controllers;

[ApiController]
[Route("imports")]
public sealed class ImportsController : ControllerBase
{
    private readonly ImportBookFromSource _importBook;

    public ImportsController(ImportBookFromSource importBook)
    {
        _importBook = importBook;
    }

    [HttpPost]
    public async Task<ActionResult<ImportBookResponse>> Import(
        ImportBookRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new ImportBookCommand(request.Source, request.ExternalId);
        var bookId = await _importBook.HandleAsync(command, cancellationToken);
        return Ok(new ImportBookResponse(bookId.Value));
    }
}

// ⬆️
public sealed record ImportBookRequest(BookSource Source, string ExternalId);

// ⬇️
public sealed record ImportBookResponse(Guid BookId);
