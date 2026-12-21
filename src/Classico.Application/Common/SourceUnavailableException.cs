namespace Classico.Application.Common;

public sealed class SourceUnavailableException(string message, Exception innerException)
    : Exception(message, innerException);
