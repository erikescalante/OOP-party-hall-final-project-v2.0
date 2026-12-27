namespace PartyHallProject.Exceptions;

public class EntityNotFoundException : VenueException
{
    public string EntityName { get; }
    public string Identifier { get; }

    public EntityNotFoundException(string entityName, string identifier)
        : base($"No {entityName} with ID '{identifier}' was found.")
    {
        EntityName = entityName;
        Identifier = identifier;
    }

    public EntityNotFoundException(string entityName, string identifier, string message)
        : base(message)
    {
        EntityName = entityName;
        Identifier = identifier;
    }
}
