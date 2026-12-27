namespace PartyHallProject.Exceptions;

public class DateAlreadyBookedException : VenueException
{
    public DateOnly Date { get; }

    public DateAlreadyBookedException(DateOnly date)
        : base($"An event is already booked for the date '{date:yyyy-MM-dd}'.")
    {
        Date = date;
    }

    public DateAlreadyBookedException(DateOnly date, string message)
        : base(message)
    {
        Date = date;
    }
}
