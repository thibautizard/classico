using Classico.Domain.Books;
using Classico.Domain.Common;

namespace Classico.Domain.Tests.Books;

public class SourceReferenceTests
{
    [Fact]
    public void Source_references_with_same_source_and_id_are_equal()
    {
        var source = new SourceReference(BookSource.Gutenberg, "1");
        var sameSource = new SourceReference(BookSource.Gutenberg, "1");
        Assert.Equal(source, sameSource);
        Assert.True(source == sameSource);
    }

    [Fact]
    public void Source_references_with_different_source_are_not_equal()
    {
        var sourceReference1 = new SourceReference(BookSource.Gutenberg, "1");
        var sourceReference2 = new SourceReference(BookSource.Wikisource, "1");
        Assert.NotEqual(sourceReference1, sourceReference2);
    }

    [Fact]
    public void Source_references_with_different_id_are_not_equal()
    {
        var sourceReference1 = new SourceReference(BookSource.Gutenberg, "1");
        var sourceReference2 = new SourceReference(BookSource.Gutenberg, "2");
        Assert.NotEqual(sourceReference1, sourceReference2);
    }

    [Fact]
    public void Source_references_with_same_names_but_extra_whitespaces_are_equal()
    {
        var sourceReference1 = new SourceReference(BookSource.Gutenberg, "Candide");
        var sourceReference2 = new SourceReference(BookSource.Gutenberg, "   Candide  ");
        Assert.Equal(sourceReference1, sourceReference2);
    }

    [Theory]
    [InlineData("")] // Empty externalId
    [InlineData("    ")] // Empty externalId with whitespaces
    public void Empty_external_id_is_refused(string externalId)
    {
        var exception = Assert.Throws<DomainException>(() =>
            new SourceReference(BookSource.Gutenberg, externalId: externalId)
        );

        Assert.Contains("L'identifiant", exception.Message);
    }
}
