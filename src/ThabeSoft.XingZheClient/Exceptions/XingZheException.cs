namespace ThabeSoft.XingZheClient.Exceptions;


public class XingZheException : Exception
{
    public XingZheException()
    {
    }

    public XingZheException(string? message) : base(message)
    {
    }

    public XingZheException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
