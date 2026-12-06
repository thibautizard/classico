using Classico.Domain.Books;
using Classico.Domain.Common;

namespace Classico.Domain.Tests.Books;

public class AuthorTests
{
    private static Author NewAuthor(int? birthYear = null, int? deathYear = null) =>
        new("Nom d'auteur", birthYear, deathYear);

    private static readonly DateOnly today = new(2026, 12, 6);

    [Fact]
    public void Author_dead_more_than_70_years_ago_is_in_public_domain()
    {
        var authorDeadLongTimeAgo = NewAuthor(1805, 1882);
        Assert.True(authorDeadLongTimeAgo.IsInPublicDomain(today));
    }

    [Fact]
    public void Living_author_is_not_in_public_domain()
    {
        var authorNotDead = NewAuthor(1992);
        Assert.False(authorNotDead.IsInPublicDomain(today));
    }

    [Fact]
    public void Author_with_unknown_death_year_is_not_in_public_domain()
    {
        var unknownAuthor = NewAuthor();
        Assert.False(unknownAuthor.IsInPublicDomain(today));
    }

    [Theory]
    [InlineData(2025, 12, 31, false)] // public domain entry monitoring
    [InlineData(2026, 1, 1, true)]
    public void Public_domain_starts_on_january_first_after_70_years(
        int year,
        int month,
        int day,
        bool expected
    )
    {
        var today = new DateOnly(year, month, day);
        var author = NewAuthor(deathYear: 1955);
        Assert.Equal(expected, author.IsInPublicDomain(today));
    }

    [Theory]
    [InlineData(2026, 1955)] // death year before birth year
    [InlineData(2000, 2000)] // death year is birth year
    public void Death_year_before_or_at_birth_year_is_refused(int birthYear, int deathYear)
    {
        var exception = Assert.Throws<DomainException>(() =>
            NewAuthor(birthYear: birthYear, deathYear: deathYear)
        );
        Assert.Contains("année", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_is_refused(string fullName)
    {
        var exception = Assert.Throws<DomainException>(() => new Author(fullName: fullName));
        Assert.Contains("nom", exception.Message);
    }
}
