using Classico.Domain.Common;

namespace Classico.Domain.Books;

public sealed record Author
{
    public const int PublicDomainDelayInYears = 70;
    public string FullName { get; }
    public int? BirthYear { get; }
    public int? DeathYear { get; }

    public Author(string fullName, int? birthYear = null, int? deathYear = null)
    {
        if (birthYear is not null && deathYear is not null && deathYear <= birthYear)
            throw new DomainException(
                "L'année de décès doit être postérieure à l'année de naissance"
            );

        FullName = Guard.NotEmpty(fullName, "Le nom de l'auteur");
        BirthYear = birthYear;
        DeathYear = deathYear;
    }

    public bool IsInPublicDomain(DateOnly today) =>
        DeathYear is int death && today.Year > death + PublicDomainDelayInYears;
}
