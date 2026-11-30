namespace Classico.Domain.Books;

using Classico.Domain.Common;

public sealed class Book
{
  public BookId Id { get; }
  public string Title {get; }
  public Author Author {get; }
  public string Language { get;}
  public SourceReference SourceReference { get; }
  public bool IsPublished { get; private set; }

  public Book(string title, Author author, string language, SourceReference source)
  {
    ArgumentNullException.ThrowIfNull(author);
    ArgumentNullException.ThrowIfNull(source);

    Id = BookId.New();
    Title = Guard.NotEmpty(title, "Le titre");
    Author = author;
    Language = Guard.NotEmpty(language, "La langue").ToLowerInvariant();
    SourceReference = source;
  }
}