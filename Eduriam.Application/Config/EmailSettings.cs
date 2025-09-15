namespace Eduriam.Application.Config
{
    public class EmailSettings
    {
        public string Address { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string ResetPasswordUrl { get; set; }
        public string ChangeEmailUrl { get; set; }
    }
}
