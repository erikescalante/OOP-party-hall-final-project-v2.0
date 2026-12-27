namespace PartyHallProject.Exceptions;

public class DuplicateEntityException : VenueException
{
    public DuplicateEntityException(string message) : base(message) { }
}
