using Classico.Application.Books;
using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Application.Tests.Fakes;
using Classico.Domain.Books;
using Classico.Domain.Common;

namespace Classico.Application.Tests.Books;

public class ImportBookFromSourceTests
{
    // 🕰️
    private static readonly DateOnly Today = new(2026, 12, 8);

    // ⬅️📕
    private static readonly ExternalBook Candide = new(
        "Candide",
        "Voltaire",
        1694,
        1778,
        "FR",
        [
            new ExternalChapter("Chapter 1", "Lorem ipsum"),
            new ExternalChapter("Chapter 2", "Lorem ipsum"),
        ]
    );

    // ⚙️
    private static (
        FakeBookSource Source,
        InMemoryBookRepository Repository,
        FakeClock Clock,
        ImportBookFromSource UseCase
    ) CreateSut()
    {
        var source = new FakeBookSource(BookSource.Wikisource);
        var repository = new InMemoryBookRepository();
        var clock = new FakeClock(Today);
        var useCase = new ImportBookFromSource([source], repository, clock);
        return (source, repository, clock, useCase);
    }

    // ✅
    [Fact]
    public async Task Importing_a_public_domain_book_saves_and_publishes_it()
    {
        // ARRANGE
        var (source, repository, _, importBookFromSource) = CreateSut();
        var externalId = "Candide";
        source.Books.Add(externalId, Candide);

        // ACT
        var result = await importBookFromSource.HandleAsync(
            new ImportBookCommand(source.Source, externalId)
        );

        // ASSERT
        var newBook = Assert.Single(repository.Books);
        Assert.True(newBook.IsPublished);
        Assert.Equal(newBook.Id, result.BookId);
        Assert.False(result.AlreadyImported);
    }

    // ✅
    [Fact]
    public async Task Importing_an_already_imported_book_returns_it_without_fetching_the_source()
    {
        // ARRANGE
        var (source, repository, _, importBookFromSource) = CreateSut();
        var externalId = "Candide";
        source.Books.Add(externalId, Candide);

        var author = new Author("Voltaire", 1694, 1778);
        var sourceReference = new SourceReference(source.Source, externalId);
        var book = new Book(Candide.Title, author, Candide.Language, sourceReference);

        repository.Books.Add(book);

        // ACT
        var result = await importBookFromSource.HandleAsync(
            new ImportBookCommand(source.Source, externalId)
        );

        // ASSERT
        Assert.Single(repository.Books);
        Assert.Equal(book.Id, result.BookId);
        Assert.True(result.AlreadyImported);
        Assert.Equal(0, source.FetchCount);
    }

    // ❌
    [Fact]
    public async Task Importing_a_book_missing_from_the_source_throws_not_found_and_saves_nothing()
    {
        // ARRANGE
        var (source, repository, _, importBookFromSource) = CreateSut();
        var externalId = "Livre_inexistant";

        // ACT / ASSERT
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            importBookFromSource.HandleAsync(new ImportBookCommand(source.Source, externalId))
        );

        // ASSERT
        Assert.Contains(externalId, exception.Message);
        Assert.Empty(repository.Books);
        Assert.Equal(1, source.FetchCount);
    }

    // ❌
    [Fact]
    public async Task Importing_a_copyrighted_book_is_refused_until_it_enters_the_public_domain()
    {
        // 31/12/2030 : denied
        // ARRANGE
        var (source, repository, clock, importBookFromSource) = CreateSut();
        clock.Today = new DateOnly(2030, 12, 31);

        var externalId = "L'Étranger";

        var externalChapter = new ExternalChapter("Chapitre 1", "Lorem ipsum");
        var authorFullname = "Albert Camus";
        var externalBook = new ExternalBook(
            "L'Étranger",
            authorFullname,
            1913,
            1960,
            "FR",
            [externalChapter]
        );

        source.Books.Add(externalId, externalBook);

        // ACT / ASSERT
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            importBookFromSource.HandleAsync(new ImportBookCommand(source.Source, externalId))
        );

        Assert.Contains(authorFullname, exception.Message);
        Assert.Empty(repository.Books);
        Assert.Equal(1, source.FetchCount);

        // ==============================
        // 01/01/2031 : accepted

        // ARRANGE
        clock.Today = new DateOnly(2031, 1, 1);

        // ACT / ASSERT
        var result = await importBookFromSource.HandleAsync(
            new ImportBookCommand(source.Source, externalId)
        );

        var book = Assert.Single(repository.Books);
        Assert.Equal(book.Id, result.BookId);
        Assert.Equal(2, source.FetchCount);
        Assert.False(result.AlreadyImported);
        Assert.True(book.IsPublished);
    }
}
