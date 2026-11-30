using Classico.Domain.Common;

namespace Classico.Domain.Books;

public sealed record SourceReference
{
    public BookSource Source { get; }
    public string ExternalId { get; }

    public SourceReference(BookSource source, string externalId)
    {
        Source = source;
        ExternalId = Guard.NotEmpty(externalId, "L'identifiant de la source");
    }
}
