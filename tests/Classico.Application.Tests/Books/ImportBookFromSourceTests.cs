using Classico.Application.Books;
using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Application.Tests.Fakes;
using Classico.Domain.Books;

namespace Classico.Application.Tests.Books;

public class ImportBookFromSourceTests
{
    private static readonly DateOnly Today = new(2026, 12, 8);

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

    [Fact]
    public async Task Importing_a_public_domain_book_saves_and_publishes_it()
    {
        var source = new FakeBookSource(BookSource.Wikisource);
        var externalId = "Candide";
        source.Books.Add(externalId, Candide);
        var repository = new InMemoryBookRepository();
        var clock = new FakeClock(Today);
        var importBookFromSource = new ImportBookFromSource([source], repository, clock);

        var bookId = await importBookFromSource.HandleAsync(
            new ImportBookCommand(BookSource.Wikisource, externalId)
        );

        var newBook = Assert.Single(repository.Books);
        Assert.True(newBook.IsPublished);
        Assert.Equal(newBook.Id, bookId);
    }

    [Fact]
    public async Task Importing_an_already_imported_book_returns_it_without_fetching_the_source()
    {
        // ARRANGE
        var bookSource = BookSource.Wikisource;
        var source = new FakeBookSource(bookSource);
        var externalId = "Candide";
        source.Books.Add(externalId, Candide);
        var repository = new InMemoryBookRepository();
        var clock = new FakeClock(Today);

        var author = new Author("Voltaire", 1694, 1778);
        var sourceReference = new SourceReference(bookSource, externalId);
        var book = new Book(Candide.Title, author, Candide.Language, sourceReference);

        var importBookFromSource = new ImportBookFromSource([source], repository, clock);

        repository.Books.Add(book);

        // ACT
        var bookId = await importBookFromSource.HandleAsync(
            new ImportBookCommand(bookSource, externalId)
        );

        // ASSERT
        Assert.Single(repository.Books);
        Assert.Equal(book.Id, bookId);
        Assert.Equal(0, source.FetchCount);
    }

    [Fact]
    public async Task Importing_a_book_missing_from_the_source_throws_not_found_and_saves_nothing()
    {
        // ARRANGE
        var bookSource = BookSource.Wikisource;
        var source = new FakeBookSource(bookSource);
        var externalId = "Livre_inexistant";
        var repository = new InMemoryBookRepository();
        var clock = new FakeClock(Today);

        var importBookFromSource = new ImportBookFromSource([source], repository, clock);

        // ACT
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            importBookFromSource.HandleAsync(new ImportBookCommand(bookSource, externalId))
        );

        // ASSERT
        Assert.Contains(externalId, exception.Message);
        Assert.Empty(repository.Books);
        Assert.Equal(1, source.FetchCount);
    }
}
