namespace Eduriam.Application.Exceptions;

public class NotFoundException : Exception, IHasErrorCode
{
    public NotFoundException(string code)
        : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}
