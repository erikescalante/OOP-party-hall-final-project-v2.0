using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(Employee), "Employee")]
[JsonDerivedType(typeof(EventManager), "EventManager")]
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
    public string Dni
    {
        get;
        private set => field = ValidateDni(value);
    } = ValidateDni(dni);
    public string FileNumber { get; private set; } = fileNumber;
    public decimal Salary
    {
        get;
        private set => field = ValidateNonNegative(value, "Salary");
    } = ValidateNonNegative(salary, "Salary");
    public string Job { get; private set; } = job;
    public bool IsActive { get; private set; } = isActive;

    /**** CONSTRUCTOR ****/
    public Employee(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job) : 
        this(Utils.GenerateId(), firstName, lastName, dni, fileNumber, salary, job, true) {}

    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public virtual decimal GetTotalSalary() => Salary;

    public virtual void UpdateInfo(EmployeeDto dto)
    {
        ValidateNonNegative(dto.Salary, "Salary");
        ValidateDni(dto.Dni);
        
        if(GetType() == typeof(Employee) && dto.SalaryBonus != null)
            throw new InvalidOperationException($"SalaryBonus field not supported by non-manager employees.");
        
        FirstName = dto.FirstName;
        LastName = dto.LastName;
        Dni = dto.Dni;
        FileNumber = dto.FileNumber;
        Salary = dto.Salary;
        Job = dto.Job;
    }

    public override string ToString()
    {
        string status = IsActive ? "Active" : "Inactive";
        return $"[{FileNumber}] ID: {Id} | DNI: {Dni} | {LastName}, {FirstName} | {Job} | Salary: ${GetTotalSalary():N2} ({status})";
    }
    
    // ! Validation methods
    protected static decimal ValidateNonNegative(decimal value, string fieldName)
        => value < 0
            ? throw new ArgumentException($"{fieldName} field cannot be negative.")
            : value;
    
    protected static string ValidateDni(string value)
        => string.IsNullOrWhiteSpace(value) || value.Length > 8
            ? throw new ArgumentException("DNI field cannot be empty or exceed 8 characters.")
            : value;
}