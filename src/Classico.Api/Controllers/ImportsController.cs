using Classico.Application.Books;
using Classico.Domain.Books;
using Microsoft.AspNetCore.Mvc;

namespace Classico.Api.Controllers;

[ApiController]
[Route("imports")]
public sealed class ImportsController(ImportBookFromSource importBookFromSource) : ControllerBase
{
    private readonly ImportBookFromSource _importBook = importBookFromSource;

    [HttpPost]
    public async Task<ActionResult<ImportBookResponse>> Import(
        ImportBookRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new ImportBookCommand(request.Source, request.ExternalId);
        var result = await _importBook.HandleAsync(command, cancellationToken);
        var response = new ImportBookResponse(result.BookId.Value);

        if (result.AlreadyImported)
        {
            return Ok(response);
        }

        return CreatedAtAction(
            nameof(BooksController.GetById),
            "Books",
            new { id = response.BookId },
            response
        );
    }
}

// ⬆️
public sealed record ImportBookRequest(BookSource Source, string ExternalId);

// ⬇️
public sealed record ImportBookResponse(Guid BookId);
