namespace Eduriam.Application.Exceptions;

public class UnauthorizedException : Exception, IHasErrorCode
{
    public UnauthorizedException(string code)
        : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}
