using PartyHallProject.Domain.DTOs;

namespace PartyHallProject.Domain.Entities;

public class EventManager(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job, decimal salaryBonus) : Employee(firstName, lastName, dni, fileNumber, salary, job)
{
    /**** FIELDS ****/
    public decimal SalaryBonus { get; private set; } = salaryBonus;
    
    /**** METHODS ****/
    public override decimal GetTotalSalary() => Salary + SalaryBonus;

    public override void UpdateInfo(EmployeeDto employeeDto)
    {
        decimal newBonus = employeeDto.SalaryBonus ?? 
                           throw new NullReferenceException("Salary bonus cannot be null");
        
        base.UpdateInfo(employeeDto);
        SalaryBonus = newBonus;
    }
}