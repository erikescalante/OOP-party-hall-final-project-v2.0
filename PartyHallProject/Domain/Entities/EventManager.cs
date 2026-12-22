using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

[method: JsonConstructor]
public class EventManager(
    string id,
    string firstName, 
    string lastName, 
    string dni, 
    string fileNumber, 
    decimal salary, 
    string job,
    bool isActive,
    decimal salaryBonus) : 
    Employee(
        id,
        firstName, 
        lastName, 
        dni, 
        fileNumber, 
        salary, 
        job,
        isActive)
{
    /**** FIELDS ****/
    public decimal SalaryBonus { get; private set; } = salaryBonus > 0
        ? salaryBonus
        : throw new ArgumentException("The SalaryBonus field cannot be negative.");
    
    /**** CONSTRUCTOR ****/
    public EventManager(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job, decimal salaryBonus) : 
        this(Utils.GenerateId(), firstName, lastName, dni, fileNumber, salary, job, true, salaryBonus) {}
    
    /**** METHODS ****/
    public override decimal GetTotalSalary() => Salary + SalaryBonus;

    public override void UpdateInfo(EmployeeDto dto)
    {
        decimal newBonus = dto.SalaryBonus 
                           ?? throw new InvalidOperationException("Salary bonus cannot be null for an event manager.");
        
        base.UpdateInfo(dto);
        SalaryBonus = newBonus;
    }
}