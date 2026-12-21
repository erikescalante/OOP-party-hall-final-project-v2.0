using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Enums;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

public class Event(Client client, DateOnly date, TimeOnly time, string type, string managerId, decimal deposit)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = Utils.GenerateId();
    public Client Client { get; private set; } = client;
    public DateOnly Date { get; private set; } = date;
    public TimeOnly Time { get; private set; } = time;
    public string Type { get; private set; } = type;
    public string ManagerId { get; private set; } = managerId;
    private List<ContractedService> Services { get; } = [];
    public decimal TotalAmount => Services.Sum(s => s.Quantity);
    public decimal Deposit { get; private set; } = deposit;
    public EventStatus? Status { get; private set; } = EventStatus.Confirmed;

    /**** METHODS ****/
    public void MarkAsConfirmed() => Status = EventStatus.Confirmed;
    public void MarkAsCancelled() => Status = EventStatus.Cancelled;
    public List<ContractedService> GetServices() => [.. Services];
    public void AddService(ContractedService service) => Services.Add(service);

    public void RemoveService(string serviceId)
    {
        ContractedService service = Services.FirstOrDefault(s => s.ServiceId == serviceId)
                                    ?? throw new KeyNotFoundException($"No service with ID '{serviceId}' found in event");

        Services.Remove(service);
    }
    public void UpdateDetails(EventDto eventDto)
    {
        Client = eventDto.Client;
        Date = eventDto.Date;
        Time = eventDto.Time;
        Type = eventDto.Type;
        ManagerId = eventDto.ManagerId;
        Deposit = eventDto.Deposit;
    } 
}