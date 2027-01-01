namespace BuildingBlocks.Application.Abstractions.Validation;

public sealed record ValidationError(string Field, string Message);