namespace Eduriam.Application.Exceptions;

public class ForbiddenException : Exception, IHasErrorCode
{
    public ForbiddenException(string code)
        : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}
