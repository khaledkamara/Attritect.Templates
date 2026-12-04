namespace AttritectApp.Domain;

/// <summary>A domain rule was broken. The web layer answers it with 422 and the message.</summary>
public class DomainException : Exception
{
    public DomainException() { }

    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}
