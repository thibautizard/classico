using Classico.Domain.Common;
namespace Classico.Domain.Books;


public sealed class Book
{
  // ✨

  private readonly List<Chapter> _chapters = [];
  public BookId Id { get; }
  public string Title {get; }
  public Author Author {get; }
  public string Language { get;}
  public SourceReference Source { get; }
  public bool IsPublished { get; private set; }

  //  📖
  public IReadOnlyList<Chapter> Chapters => _chapters.AsReadOnly();

  // 🔧
  public Book(string title, Author author, string language, SourceReference source)
  {
    ArgumentNullException.ThrowIfNull(author);
    ArgumentNullException.ThrowIfNull(source);

    Id = BookId.New();
    Title = Guard.NotEmpty(title, "Le titre");
    Author = author;
    Language = Guard.NotEmpty(language, "La langue").ToLowerInvariant();
    Source = source;
  }

  //  📖
  public Chapter AddChapter(string title, string content)
  {
    var newChapter = new Chapter(_chapters.Count + 1, title, content);
    _chapters.Add(newChapter);
    return newChapter;
  }

}