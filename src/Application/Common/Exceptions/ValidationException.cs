namespace EcommerceAzure.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Ocurrieron uno o más errores de validación")  
    {
        Errors = errors;
    }
}