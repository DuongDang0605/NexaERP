
namespace NexaERP.Domain.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(statusCode: 404, errorCode: "NOT_FOUND", message)
    {
    }
    public NotFoundException(string entityName, object key) : base(404, "NOT_FOUND", $"Entity \"{entityName}\" ({key}) was not found.")
    {
    }
}
