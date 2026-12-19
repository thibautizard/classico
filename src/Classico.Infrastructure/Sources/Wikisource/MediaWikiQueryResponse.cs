namespace Classico.Infrastructure.Sources.Wikisource;

internal sealed record MediaWikiQueryResponse(MediaWikiQuery Query);

internal sealed record MediaWikiQuery(IReadOnlyList<MediaWikiPage> Pages);

internal sealed record MediaWikiPage(string Title, bool Missing);
