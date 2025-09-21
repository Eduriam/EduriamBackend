namespace Eduriam.Application.Exceptions.Auth;

public class SignupErrorException(string message) : Exception(ModifyMessage(message))
{
    private static string ModifyMessage(string message)
        => message switch
        {
            "DuplicateUserName" => "USERNAME_TAKEN",
            "DuplicateEmail" => "EMAIL_ADDRESS_TAKEN",
            "PasswordTooShort" => "PASSWORD_TOO_SHORT",
            "InvalidEmail" => "INVALID_EMAIL_ADDRESS",
            "InvalidUserName" => "INVALID_USERNAME",
            _ => message,
        };
}
