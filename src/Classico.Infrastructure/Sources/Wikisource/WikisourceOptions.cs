using System.ComponentModel.DataAnnotations;

namespace Classico.Infrastructure.Sources.Wikisource;

public sealed class WikisourceOptions
{
    public const string SectionName = "Wikisource";

    [Required, Url]
    public string BaseAddress { get; set; } = string.Empty;

    [Required]
    public string UserAgent { get; set; } = string.Empty;
}
