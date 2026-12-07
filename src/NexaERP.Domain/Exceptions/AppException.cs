
namespace NexaERP.Domain.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }

    protected AppException(int statusCode, string errorCode, string message) : base(message)
    {
        this.StatusCode = statusCode;
        this.ErrorCode = errorCode;
    }
}


