namespace BuildingBlocks.Application.Exceptions;

public sealed class NotFoundException(string resource, object key)
    : Exception($"{resource} with key '{key}' was not found.");