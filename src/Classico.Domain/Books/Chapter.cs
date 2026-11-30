using Classico.Domain.Common;

namespace Classico.Domain.Books;

public sealed class Chapter
{
    public int Number { get; }
    public string Title { get; }
    public string Content { get; }

    internal Chapter(int number, string title, string content)
    {
        Number = number;
        Title = Guard.NotEmpty(title, "Le titre du chapitre");
        Content = Guard.NotEmpty(content, "Le contenu du chapitre");
    }
}
