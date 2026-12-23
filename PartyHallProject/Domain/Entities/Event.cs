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
    public DateOnly Date { get; private set; } = date;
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
        : this(Utils.GenerateId(), client, ValidateDate(date), time, type, managerId, deposit, EventStatus.Confirmed, [])
    {
    }

    /**** METHODS ****/
    public void MarkAsConfirmed() => Status = EventStatus.Confirmed;
    public void MarkAsCancelled() => Status = EventStatus.Cancelled;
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
        ValidateDate(dto.Date);
        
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
        => value <= DateOnly.FromDateTime(DateTime.Today) 
            ? throw new InvalidOperationException("Cannot book an event for a past date.")
            : value;
}