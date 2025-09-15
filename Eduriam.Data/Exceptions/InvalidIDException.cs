namespace Eduriam.Data.Exceptions
{
    public class InvalidIDException : Exception
    {
        public InvalidIDException(string? message) : base(message) { }
    }
}