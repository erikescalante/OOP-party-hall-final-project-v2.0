namespace PartyHallProject.Exceptions;

public class BusinessRuleException : VenueException
{
    public BusinessRuleException(string message) : base(message) { }
}
