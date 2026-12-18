using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Application.Books;

public sealed record BookDetails(
    Guid Id,
    string Title,
    string AuthorName,
    string Language,
    IReadOnlyList<ChapterSummary> Chapters
);

public sealed record ChapterSummary(int Number, string Title);

public sealed class GetBookById(IBookRepository repository)
{
    private readonly IBookRepository _repository = repository;

    public async Task<BookDetails> HandleAsync(
        BookId bookId,
        CancellationToken cancellationToken = default
    )
    {
        // 🔍 Get from repository
        var book = await _repository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new NotFoundException($"Le livre « {bookId.Value} » est introuvable.");

        return new BookDetails(
            Id: book.Id.Value,
            Title: book.Title,
            AuthorName: book.Author.FullName,
            Language: book.Language,
            Chapters: book.Chapters.Select(chapter => new ChapterSummary(
                    Number: chapter.Number,
                    Title: chapter.Title
                ))
                .ToList()
        );
    }
}
