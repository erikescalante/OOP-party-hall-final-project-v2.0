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
    public decimal UnitPrice { get; private set; } = unitPrice;
    public bool IsActive { get; private set; } = isActive;

    /**** CONSTRUCTOR ****/
    public Service(string name, string description, decimal unitPrice) :
        this(Utils.GenerateId(), name, description, unitPrice, true) {}
    
    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public void UpdateDetails(ServiceDto serviceDto)
    {
        Name = serviceDto.Name;
        Description = serviceDto.Description;
        UnitPrice = serviceDto.UnitPrice;
    }
}