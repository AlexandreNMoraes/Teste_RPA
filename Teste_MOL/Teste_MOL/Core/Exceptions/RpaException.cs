namespace Teste_MOL.Core.Exceptions;
public class RpaException : Exception
{
    public RpaException(string message, Exception inner)
        : base(message, inner)
    {
    }
}

