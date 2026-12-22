using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Employee), "employee")]
[JsonDerivedType(typeof(EventManager), "eventManager")]
[method: JsonConstructor]
public class Employee(
    string id,
    string firstName,
    string lastName,
    string dni,
    string fileNumber,
    decimal salary,
    string job,
    bool isActive)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = id;
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string Dni { get; private set; } = dni;
    public string FileNumber { get; private set; } = fileNumber;
    public decimal Salary { get; private set; } = salary;
    public string Job { get; private set; } = job;
    public bool IsActive { get; private set; } = isActive;

    /**** CONSTRUCTOR ****/
    public Employee(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job) : 
        this(Utils.GenerateId(), firstName, lastName, dni, fileNumber, salary, job, true) {}

    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public virtual decimal GetTotalSalary() => Salary;

    public virtual void UpdateInfo(EmployeeDto employeeDto)
    {
        if(GetType() == typeof(Employee) && employeeDto.SalaryBonus != null)
            throw new InvalidOperationException($"SalaryBonus field ({nameof(employeeDto.SalaryBonus)}) not supported by non-manager employees");
        
        FirstName = employeeDto.FirstName;
        LastName = employeeDto.LastName;
        Dni = employeeDto.Dni;
        FileNumber = employeeDto.FileNumber;
        Salary = employeeDto.Salary;
        Job = employeeDto.Job;
    }
}