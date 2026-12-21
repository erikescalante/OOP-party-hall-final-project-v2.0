namespace PartyHallProject.Domain.Entities;

public class EventManager(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job, decimal salaryBonus) : Employee(firstName, lastName, dni, fileNumber, salary, job)
{
    // Fields
    public decimal SalaryBonus { get; private set; } = salaryBonus;
    
    // Methods
    public override decimal GetTotalSalary() => Salary + SalaryBonus;
}