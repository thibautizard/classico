using Classico.Application.Books;
using Classico.Domain.Books;
using Microsoft.AspNetCore.Mvc;

namespace Classico.Api.Controllers;

[ApiController]
[Route("books")]
public sealed class BooksController(GetBookById getBookById) : ControllerBase
{
    private readonly GetBookById _getBookById = getBookById;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDetails>> GetById(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        var bookId = new BookId(id);
        var bookDetails = await _getBookById.HandleAsync(bookId, cancellationToken);

        return Ok(bookDetails);
    }
}
