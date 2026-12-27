using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Enums;
using PartyHallProject.Domain.Helpers;
using PartyHallProject.Exceptions;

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
    IReadOnlyList<ContractedService>? services)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = id;
    public Client Client { get; private set; } = client ?? throw new ArgumentNullException(nameof(client));
    public DateOnly Date { get; private set; } = date;
    public TimeOnly Time { get; private set; } = time;
    public string Type
    {
        get;
        private set => field = ValidateRequiredText(value, "Type");
    } = ValidateRequiredText(type, "Type");
    public string ManagerId
    {
        get;
        private set => field = ValidateRequiredText(value, "ManagerId");
    } = ValidateRequiredText(managerId, "ManagerId");

    public decimal Deposit
    {
        get;
        private set => field = ValidateNonNegative(value);
    } = ValidateNonNegative(deposit);
    public EventStatus Status { get; private set; } = status;
    private readonly List<ContractedService> _services = services?.ToList() ?? [];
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

    public void AddService(ContractedService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (_services.Any(s => string.Equals(s.ServiceId.Trim(), service.ServiceId.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateEntityException($"Service '{service.Name}' is already added to event '{Id}'.");

        _services.Add(service);
    }

    public void RemoveService(string serviceId)
    {
        string trimmedId = (serviceId ?? string.Empty).Trim();
        ContractedService service = _services.FirstOrDefault(s =>
                string.Equals(s.ServiceId.Trim(), trimmedId, StringComparison.OrdinalIgnoreCase))
            ?? throw new EntityNotFoundException("contracted service", trimmedId, $"No service with ID '{trimmedId}' found in event.");

        _services.Remove(service);
    }

    public void UpdateServiceQuantity(string serviceId, int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity must be greater than zero.");

        string trimmedId = (serviceId ?? string.Empty).Trim();
        int index = _services.FindIndex(s =>
            string.Equals(s.ServiceId.Trim(), trimmedId, StringComparison.OrdinalIgnoreCase));

        if (index == -1)
            throw new EntityNotFoundException("contracted service", trimmedId, $"No service with ID '{trimmedId}' found in event.");

        _services[index] = _services[index] with { Quantity = newQuantity };
    }

    public void UpdateDetails(EventDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Client);

        DateOnly validatedDate = ValidateDate(dto.Date);
        string validatedType = ValidateRequiredText(dto.Type, "Type");
        string validatedManagerId = ValidateRequiredText(dto.ManagerId, "ManagerId");
        decimal validatedDeposit = ValidateNonNegative(dto.Deposit);
        
        Client = dto.Client;
        Date = validatedDate;
        Time = dto.Time;
        Type = validatedType;
        ManagerId = validatedManagerId;
        Deposit = validatedDeposit;
    }

    public override string ToString()
        => $"ID: {Id} | {Date:yyyy-MM-dd} {Time:HH:mm} | {Type} | Client: {Client.FullName} ({Client.Dni}) | ManagerId: {ManagerId} | Deposit: ${Deposit:N2} | Total: ${TotalAmount:N2} ({Status})";
    
    // ! Validate methods
    private static string ValidateRequiredText(string value, string fieldName)
    {
        string trimmed = (value ?? string.Empty).Trim();
        return string.IsNullOrWhiteSpace(trimmed)
            ? throw new ArgumentException($"{fieldName} field cannot be empty.")
            : trimmed;
    }

    private static decimal ValidateNonNegative(decimal value)
        => value < 0
            ? throw new ArgumentException($"Deposit field cannot be negative.")
            : value;
    
    private static DateOnly ValidateDate(DateOnly value)
        => value <= DateOnly.FromDateTime(DateTime.Today) 
            ? throw new BusinessRuleException("Event date must be in the future (after today).")
            : value;
}