namespace PartyHallProject.Domain.DTOs;

public record EmployeeDto(
    string FirstName,
    string LastName,
    string Dni,
    string FileNumber,
    decimal Salary,
    string Job,
    decimal? SalaryBonus = null
    );