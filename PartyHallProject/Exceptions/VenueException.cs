namespace PartyHallProject.Exceptions;

public abstract class VenueException : Exception
{
    protected VenueException(string message) : base(message) { }
    protected VenueException(string message, Exception innerException) : base(message, innerException) { }
}
