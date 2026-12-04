using Classico.Domain.Books;

namespace Classico.Domain.Tests.Books;

public class BookTests
{
    [Fact]
    public void New_book_is_not_published()
    {
        // Arrange
        var author = new Author("Victor Hugo", 1802, 1885);
        var source = new SourceReference(BookSource.Wikisource, "Les_Miserables");

        // Act
        var book = new Book("Les Misérables", author, "fr", source);

        // Assert
        Assert.False(book.IsPublished);
    }
}
