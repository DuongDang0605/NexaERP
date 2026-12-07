
namespace NexaERP.Domain.Exceptions;

public class ConflictException : AppException
{
    public ConflictException(string message) : base(statusCode: 409, errorCode: "CONFLICT", message)
    {
    }

}
