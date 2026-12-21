namespace PartyHallProject.Domain.Entities;

public class EventManager(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job, decimal salaryBonus) : Employee(firstName, lastName, dni, fileNumber, salary, job)
{
    /**** FIELDS ****/
    public decimal SalaryBonus { get; private set; } = salaryBonus;
    
    /**** METHODS ****/
    public override decimal GetTotalSalary() => Salary + SalaryBonus;
}