using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Application.Books;

public sealed record ImportBookCommand(BookSource Source, string ExternalId);

public sealed class ImportBookFromSource(
    IEnumerable<IBookSource> sources,
    IBookRepository repository,
    IClock clock
)
{
    private readonly IEnumerable<IBookSource> _sources = sources;
    private readonly IBookRepository _repository = repository;
    private readonly IClock _clock = clock;

    public async Task<ImportBookResult> HandleAsync(
        ImportBookCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var reference = new SourceReference(command.Source, command.ExternalId);

        // 🔍 Check first in repository
        var existing = await _repository.GetBySourceAsync(reference, cancellationToken);

        if (existing is not null)
            return new ImportBookResult(existing.Id, AlreadyImported: true);

        // ⛲
        var source = _sources.FirstOrDefault(s => s.Source == reference.Source)
            ?? throw new InvalidOperationException(
                $"Aucun adapter n'est configuré pour la source {reference.Source}."
            );

        // 🖥️ Try to fetch from external data source

        // 📕
        var externalBook = await source.FetchAsync(reference.ExternalId, cancellationToken)
            ?? throw new NotFoundException(
                $"L'œuvre « {reference.ExternalId} » est introuvable sur {reference.Source}."
            );

        // 👨
        var author = new Author(
            externalBook.AuthorName,
            externalBook.AuthorBirthYear,
            externalBook.AuthorDeathYear
        );

        // 📕
        var book = new Book(externalBook.Title, author, externalBook.Language, reference);

        // 📑
        foreach (var chapter in externalBook.Chapters)
            book.AddChapter(chapter.Title, chapter.Content);

        book.Publish(_clock.Today);

        // ⏳⬇️
        await _repository.AddAsync(book, cancellationToken);

        return new ImportBookResult(book.Id, AlreadyImported: false);
    }
}

public sealed record ImportBookResult(BookId BookId, bool AlreadyImported);
