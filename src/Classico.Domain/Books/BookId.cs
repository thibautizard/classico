namespace Classico.Domain.Books;

public readonly record struct BookId(Guid Value)
{
    public static BookId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
