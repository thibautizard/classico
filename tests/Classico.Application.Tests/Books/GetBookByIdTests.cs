using Classico.Application.Books;
using Classico.Application.Common;
using Classico.Application.Tests.Fakes;
using Classico.Domain.Books;

namespace Classico.Application.Tests.Books;

public class GetBookByIdTests
{
    private static readonly Author Voltaire = new("Voltaire", 1694, 1778);
    private static readonly SourceReference Source = new(BookSource.Wikisource, "1");
    private readonly Book _candide = new("Candide", Voltaire, "fr", Source);
    private readonly InMemoryBookRepository _repository = new InMemoryBookRepository();

    // ✅
    [Fact]
    public async Task Get_an_existing_book_by_its_id()
    {
        // ARRANGE
        _candide.AddChapter("Chapter 1", "Lorem ipsum");
        _candide.AddChapter("Chapter 2", "Lorem ipsum");

        await _repository.AddAsync(_candide);
        var getBookById = new GetBookById(_repository);

        // ACT
        var bookDetails = await getBookById.HandleAsync(_candide.Id);

        // ASSERT
        Assert.Equal(_candide.Id.Value, bookDetails.Id);
        Assert.Equal("Candide", bookDetails.Title);
        Assert.Equal("Voltaire", bookDetails.AuthorName);
        Assert.Equal("fr", bookDetails.Language);
        Assert.Collection(
            bookDetails.Chapters,
            first =>
            {
                Assert.Equal("Chapter 1", first.Title);
                Assert.Equal(1, first.Number);
            },
            second =>
            {
                Assert.Equal("Chapter 2", second.Title);
                Assert.Equal(2, second.Number);
            }
        );
    }

    // ❌
    [Fact]
    public async Task Getting_a_missing_book_throws_not_found()
    {
        // ARRANGE
        await _repository.AddAsync(_candide);
        var unknownBookId = BookId.New();
        var getBookById = new GetBookById(_repository);

        // ACT / ASSERT
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            getBookById.HandleAsync(unknownBookId)
        );

        // ASSERT
        Assert.Contains(unknownBookId.Value.ToString(), exception.Message);
    }
}
