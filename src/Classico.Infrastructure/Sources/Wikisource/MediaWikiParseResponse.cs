namespace Classico.Infrastructure.Sources.Wikisource;

internal sealed record MediaWikiParseResponse(MediaWikiParse? Parse, MediaWikiError? Error);

internal sealed record MediaWikiParse(string Title, string Text);

internal sealed record MediaWikiError(string Code, string Info);
