namespace Eduriam.Api.IntegrationTests.Infrastructure;

internal static class TestRoutes
{
    internal static class ApiAuth
    {
        internal const string SignUp = "/api/auth/signup";
        internal const string SignUpConfirm = "/api/auth/signup-confirm";
        internal const string SignIn = "/api/auth/signin";
        internal const string RefreshToken = "/api/auth/refresh-token";
        internal const string ResetPassword = "/api/auth/reset-password";
        internal const string ResetPasswordConfirm = "/api/auth/reset-password-confirm";
        internal const string ChangeEmail = "/api/auth/change-email";
        internal const string ChangeEmailConfirm = "/api/auth/change-email-confirm";
    }

    internal static class Cms
    {
        internal const string AuthToken = "/cms-api/auth/token";
        internal const string Atoms = "/cms-api/atoms";
    }

    internal static class Internal
    {
        internal const string AuthToken = "/internal-api/auth/token";
        internal const string TournamentSettlement = "/internal-api/tournaments/settlement";
    }

    internal static class Users
    {
        internal const string MeFeedMarkSeen = "/api/users/me/feed/mark-seen";
    }
}

