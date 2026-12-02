namespace banco_api.Exceptions;

public class SaldoInsuficienteException : RegraNegocioException
{
    public SaldoInsuficienteException(string message) : base(message)
    {
        
    }
}