using Eduriam.Application.Errors;

namespace Eduriam.Application.Identity;

internal static class IdentityErrorMapper
{
    public static string ToAppErrorCode(string code)
        => code switch
        {
            "DuplicateUserName" => ErrorCodes.Auth.UserNameTaken,
            "DuplicateEmail" => ErrorCodes.Auth.EmailAddressTaken,
            "PasswordTooShort" => ErrorCodes.Auth.PasswordTooShort,
            "InvalidEmail" => ErrorCodes.Auth.InvalidEmailAddress,
            "InvalidUserName" => ErrorCodes.Auth.InvalidUserName,
            _ => code,
        };
}
