using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Enums;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

[method: JsonConstructor]
public class Event(
    string id,
    Client client,
    DateOnly date,
    TimeOnly time,
    string type,
    string managerId,
    decimal deposit,
    EventStatus status,
    List<ContractedService> services)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = id;
    public Client Client { get; private set; } = client;
    public DateOnly Date
    {
        get;
        private set => field = ValidateDate(value);
    } = ValidateDate(date);
    public TimeOnly Time { get; private set; } = time;
    public string Type { get; private set; } = type;
    public string ManagerId { get; private set; } = managerId;

    public decimal Deposit
    {
        get;
        private set => field = ValidateNonNegative(value);
    } = ValidateNonNegative(deposit);
    public EventStatus Status { get; private set; } = status;
    private readonly List<ContractedService> _services = services ?? [];
    [JsonInclude] public IReadOnlyList<ContractedService> Services => _services.AsReadOnly();
    [JsonIgnore] public decimal TotalAmount => _services.Sum(s => s.SubTotal);
    
    /**** CONSTRUCTOR ****/ 
    public Event(Client client, DateOnly date, TimeOnly time, string type, string managerId, decimal deposit)
        : this(Utils.GenerateId(), client, date, time, type, managerId, deposit, EventStatus.Confirmed, [])
    {
    }

    /**** METHODS ****/
    public void MarkAsConfirmed()
    {
        if (Status == EventStatus.Confirmed) throw new InvalidOperationException("Event already marked as Confirmed");
        Status = EventStatus.Confirmed;
    }
    public void MarkAsCancelled()
    {
        if (Status == EventStatus.Cancelled) throw new InvalidOperationException("Event already marked as Cancelled");
        Status = EventStatus.Cancelled;
    }
    public void AddService(ContractedService service) => _services.Add(service);

    public void RemoveService(string serviceId)
    {
        ContractedService service = Services.FirstOrDefault(s => s.ServiceId == serviceId)
                                    ?? throw new KeyNotFoundException(
                                        $"No service with ID '{serviceId}' found in event");

        _services.Remove(service);
    }

    public void UpdateDetails(EventDto dto)
    {
        Client = dto.Client;
        Date = dto.Date;
        Time = dto.Time;
        Type = dto.Type;
        ManagerId = dto.ManagerId;
        Deposit = dto.Deposit;
    }
    
    // ! Validate methods
    private static decimal ValidateNonNegative(decimal value)
        => value < 0
            ? throw new ArgumentException($"Deposit field cannot be negative.")
            : value;
    
    private static DateOnly ValidateDate(DateOnly value)
        => value <= DateOnly.FromDateTime(DateTime.Now) 
            ? throw new InvalidOperationException()
            : value;
}