namespace Classico.Application.Ports;

public sealed record ExternalBook(
    string Title,
    string AuthorName,
    int? AuthorBirthYear,
    int? AuthorDeathYear,
    string Language,
    IReadOnlyList<ExternalChapter> Chapters
);

public sealed record ExternalChapter(string Title, string Content);
