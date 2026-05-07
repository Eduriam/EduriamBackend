namespace Eduriam.Application.Exceptions;

public class HandledException : Exception, IHasErrorCode
{
    public HandledException(string code)
        : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}
