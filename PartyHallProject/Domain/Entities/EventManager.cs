using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;
using PartyHallProject.Exceptions;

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
    public decimal SalaryBonus
    {
        get;
        private set => field = ValidateNonNegative(value, "SalaryBonus");
    } = ValidateNonNegative(salaryBonus, "SalaryBonus");
    
    /**** CONSTRUCTOR ****/
    public EventManager(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job, decimal salaryBonus) : 
        this(Utils.GenerateId(), firstName, lastName, dni, fileNumber, salary, job, true, salaryBonus) {}
    
    /**** METHODS ****/
    public override decimal GetTotalSalary() => Salary + SalaryBonus;

    public override void UpdateInfo(EmployeeDto dto)
    {
        decimal newBonus = dto.SalaryBonus 
                           ?? throw new BusinessRuleException("SalaryBonus cannot be null for an event manager.");
        
        ValidateNonNegative(newBonus, "SalaryBonus");
        
        base.UpdateInfo(dto);
        SalaryBonus = newBonus;
    }

    public override string ToString()
    {
        string status = IsActive ? "Active" : "Inactive";
        return $"[{FileNumber}] ID: {Id} | DNI: {Dni} | {LastName}, {FirstName} | {Job} (Manager) | Salary: ${Salary:N2} + Bonus: ${SalaryBonus:N2} = ${GetTotalSalary():N2} ({status})";
    }
}