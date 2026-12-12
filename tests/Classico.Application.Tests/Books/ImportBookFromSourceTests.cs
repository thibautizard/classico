using Classico.Application.Books;
using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Application.Tests.Fakes;
using Classico.Domain.Books;
using Classico.Domain.Common;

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

        // ACT / ASSERT
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            importBookFromSource.HandleAsync(new ImportBookCommand(bookSource, externalId))
        );

        // ASSERT
        Assert.Contains(externalId, exception.Message);
        Assert.Empty(repository.Books);
        Assert.Equal(1, source.FetchCount);
    }

    [Fact]
    public async Task Importing_a_copyrighted_book_is_refused_until_it_enters_the_public_domain()
    {
        // 31/12/2030 : denied
        // ARRANGE
        var bookSource = BookSource.Wikisource;
        var source = new FakeBookSource(bookSource);
        var externalId = "L'Étranger";
        var repository = new InMemoryBookRepository();
        var clock = new FakeClock(new DateOnly(2030, 12, 31));

        var author = new Author("Albert Camus", 1913, 1960);
        var externalChapter = new ExternalChapter("Chapitre 1", "Lorem ipsum");
        var externalBook = new ExternalBook(
            "L'Étranger",
            author.FullName,
            author.BirthYear,
            author.DeathYear,
            "FR",
            [externalChapter]
        );

        source.Books.Add(externalId, externalBook);

        var importBookFromSource = new ImportBookFromSource([source], repository, clock);

        // ACT / ASSERT
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            importBookFromSource.HandleAsync(new ImportBookCommand(bookSource, externalId))
        );

        Assert.Contains(author.FullName, exception.Message);
        Assert.Empty(repository.Books);
        Assert.Equal(1, source.FetchCount);

        // ==============================
        // 01/01/2031 : accepted

        // ARRANGE
        clock.Today = new DateOnly(2031, 1, 1);

        // ACT / ASSERT
        var bookId = await importBookFromSource.HandleAsync(
            new ImportBookCommand(bookSource, externalId)
        );

        var book = Assert.Single(repository.Books);
        Assert.Equal(book.Id, bookId);
        Assert.Equal(2, source.FetchCount);
        Assert.True(book.IsPublished);
    }
}
