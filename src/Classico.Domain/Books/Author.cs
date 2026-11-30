using System.Linq.Expressions;
using Classico.Domain.Common;
namespace Classico.Domain.Books;

public sealed record Author
{
  public const int PublicDomainDelayInYears = 70;
  public string FullName { get; }
  public int? BirthYear { get; }
  public int? DeathYear { get; }

public Author(string fullname, int? birthyear = null, int? deathyear = null)
  {
   if(birthyear is not null && deathyear is not null && deathyear < birthyear) throw new Exception("L'année de décès ne peut précéder l'année de naissance");

   FullName = Guard.NotEmpty(fullname, "Le nom de l'auteur");
   BirthYear = birthyear;
   DeathYear = deathyear;
  }

  public bool IsInPublicDomain(DateOnly today) => DeathYear is int death && today.Year > death + PublicDomainDelayInYears;

}