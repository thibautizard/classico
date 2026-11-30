using Classico.Domain.Common;

namespace Classico.Domain.Guard;

internal static class Guard
{
  public static string NoEmpty(string? value, string fieldName)
  {
    if(string.IsNullOrWhiteSpace(value))
    {
      throw new DomainException($"{fieldName} est obligatoire");
    }

    return value.Trim();
  }
}