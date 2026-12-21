using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

public class Service(string name, string description, decimal unitPrice)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = Utils.GenerateId();
    public string Name { get; private set; } = name;
    public string Description { get; private set; } = description;
    public decimal UnitPrice { get; private set; } = unitPrice;
    public bool IsActive { get; private set; } = true;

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