namespace banco_api.Exceptions;

public class ConflitoException : Exception
{
    public ConflitoException(string message) : base(message) { }
}