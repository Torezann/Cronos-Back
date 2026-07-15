namespace Cronos.Application.Common;

public sealed class NotFoundException(string entityName, Guid id)
    : Exception($"{entityName} '{id}' não foi encontrado(a).");
