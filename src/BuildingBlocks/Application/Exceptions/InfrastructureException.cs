namespace BuildingBlocks.Application.Exceptions;

public sealed class InfrastructureException : Exception
{
    public InfrastructureException()
        : base("An infrastructure error occurred.")
    {
    }

    public InfrastructureException(string message)
        : base(message)
    {
    }

    public InfrastructureException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
