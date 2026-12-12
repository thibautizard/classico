namespace Classico.Domain.Common;

internal static class Guard
{
    public static string NotEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} est obligatoire");
        }

        return value.Trim();
    }
}
