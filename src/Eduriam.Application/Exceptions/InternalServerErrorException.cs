using Eduriam.Application.Errors;

namespace Eduriam.Application.Exceptions;

public class InternalServerErrorException : Exception, IHasErrorCode
{
    public InternalServerErrorException()
        : this(ErrorCodes.Common.InternalServerError)
    {
    }

    public InternalServerErrorException(string code)
        : base(code)
    {
        Code = code;
    }

    public InternalServerErrorException(string code, Exception innerException)
        : base(code, innerException)
    {
        Code = code;
    }

    public string Code { get; }
}
