using Classico.Domain.Books;
using Classico.Domain.Common;

namespace Classico.Domain.Tests.Books;

public class BookTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);
    private static readonly Author Hugo = new Author("Victor Hugo", 1802, 1885);

    private static Book NewBook(Author? author = null) =>
        new(
            "Les Misérables",
            author ?? Hugo,
            "fr",
            new SourceReference(BookSource.Wikisource, "Les_Miserables")
        );

    [Fact]
    public void New_book_is_not_published()
    {
        var book = NewBook();
        Assert.False(book.IsPublished);
    }

    [Fact]
    public void Add_chapters_in_order()
    {
        var book = NewBook();

        book.AddChapter("Fantine", "Text de Fantine...");
        book.AddChapter("Cosette", "Text de Cosette...");

        Assert.Equal([1, 2], book.Chapters.Select(c => c.Number));
    }

    [Fact]
    public void Publish_without_chapter_is_refused()
    {
        var book = NewBook();
        var exception = Assert.Throws<DomainException>(() => book.Publish(Today));

        Assert.Contains("chapitre", exception.Message);
        Assert.False(book.IsPublished);
    }

    [Fact]
    public void Publish_book_still_under_copyright_is_forbidden()
    {
        var camus = new Author("Albert Camus", 1913, 1960);
        var book = NewBook(camus);
        book.AddChapter("Chapter 1", "Aujourd'hui maman est morte");
        var exception = Assert.Throws<DomainException>(() => book.Publish(Today));

        Assert.Contains("domaine public", exception.Message);
        Assert.False(book.IsPublished);
    }

    [Fact]
    public void Publish_valid_books_succeeds()
    {
        var book = NewBook();
        book.AddChapter("Fantine", "Texte de Fantine...");
        book.Publish(Today);
        Assert.True(book.IsPublished);
    }
}
