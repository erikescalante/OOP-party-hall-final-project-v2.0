namespace PartyHallProject.Domain.DTOs;

public record ServiceDto(
    string Name, 
    string Description, 
    decimal UnitPrice
    );