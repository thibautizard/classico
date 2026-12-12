using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Infrastructure.Sources;

public sealed class SampleBookSource : IBookSource
{
    private static readonly Dictionary<string, ExternalBook> Catalogue = new()
    {
        ["Candide"] = new ExternalBook(
            "Candide, ou l'Optimisme",
            "Voltaire",
            1694,
            1778,
            "fr",
            [
                new ExternalChapter(
                    "Comment Candide fut élevé dans un beau château, et comment il fut chassé d'icelui",
                    "Il y avait en Vestphalie, dans le château de M. le baron de Thunder-ten-tronckh, un jeune garçon à qui la nature avait donné les mœurs les plus douces."
                ),
                new ExternalChapter(
                    "Ce que devint Candide parmi les Bulgares",
                    "Candide, chassé du paradis terrestre, marcha longtemps sans savoir où, pleurant, levant les yeux au ciel."
                ),
            ]
        ),
        ["L'Étranger"] = new ExternalBook(
            "L'Étranger",
            "Albert Camus",
            1913,
            1960,
            "fr",
            [new ExternalChapter("Première partie", "(contenu non disponible)")]
        ),
    };

    public BookSource Source => BookSource.Wikisource;

    public Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    )
    {
        var externalBook = Catalogue.GetValueOrDefault(externalId);
        return Task.FromResult(externalBook);
    }
}
