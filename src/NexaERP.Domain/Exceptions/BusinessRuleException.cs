
namespace NexaERP.Domain.Exceptions;

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(statusCode: 400, errorCode: "BUSINESS_RULE_VIOLATION", message)
    {
    }

}
