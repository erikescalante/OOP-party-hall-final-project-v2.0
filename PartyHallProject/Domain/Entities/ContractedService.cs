using System.Text.Json.Serialization;

namespace PartyHallProject.Domain.Entities;

public record ContractedService(
    string ServiceId, 
    string Name, 
    decimal UnitPrice, 
    int Quantity
    )
{
    [JsonIgnore]
    public decimal SubTotal => Quantity * UnitPrice;
    
    public static ContractedService FromService(Service service, int quantity)
    {
        return quantity <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.") 
            : new ContractedService(service.Id, service.Name, service.UnitPrice, quantity);
    }
}