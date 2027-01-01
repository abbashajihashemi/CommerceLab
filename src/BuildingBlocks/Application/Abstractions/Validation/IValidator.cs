namespace BuildingBlocks.Application.Abstractions.Validation;

public interface IValidator<in TRequest>
{
    IEnumerable<ValidationError> Validate(TRequest request);
}