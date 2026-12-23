using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

[method: JsonConstructor]
public class Service(
    string id, 
    string name, 
    string description, 
    decimal unitPrice, 
    bool isActive)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = id;
    public string Name { get; private set; } = name;
    public string Description { get; private set; } = description;
    public bool IsActive { get; private set; } = isActive;
    public decimal UnitPrice
    {
        get;
        private set => field = ValidateNonNegative(value);
    } = ValidateNonNegative(unitPrice);

    /**** CONSTRUCTOR ****/
    public Service(string name, string description, decimal unitPrice) :
        this(Utils.GenerateId(), name, description, unitPrice, true) {}
    
    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public void UpdateDetails(ServiceDto dto)
    {
        ValidateNonNegative(dto.UnitPrice);
        
        Name = dto.Name;
        Description = dto.Description;
        UnitPrice = dto.UnitPrice;
    }
    
    public override string ToString()
    { 
        string status = IsActive ? "Active" : "Inactive";
        return $"ID: {Id} | Name: {Name} | Description: {Description} | Unit Price: ${UnitPrice:N2} ({status})";
    }
    // ! Validation
    private static decimal ValidateNonNegative(decimal value)
        => value < 0
            ? throw new ArgumentException($"UnitPrice field cannot be negative.")
            : value;
}