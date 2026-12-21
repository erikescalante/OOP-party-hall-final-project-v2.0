using PartyHallProject.Domain.Entities;

namespace PartyHallProject.Domain.DTOs;

public record EventDto(
    Client Client, 
    DateOnly Date, 
    TimeOnly Time, 
    string Type, 
    string ManagerId, 
    decimal Deposit
    );