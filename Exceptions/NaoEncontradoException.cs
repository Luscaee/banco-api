namespace banco_api.Exceptions;

public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string message) : base(message) { }
}