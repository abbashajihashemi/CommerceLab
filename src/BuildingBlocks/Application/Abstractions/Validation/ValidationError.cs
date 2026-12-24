namespace Application.Abstractions.Validation;

public sealed record ValidationError(string Field, string Message);