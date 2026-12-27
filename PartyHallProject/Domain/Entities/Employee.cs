using System.Text.Json.Serialization;
using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;
using PartyHallProject.Exceptions;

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
    public string FirstName
    {
        get;
        private set => field = ValidateRequiredText(value, "FirstName");
    } = ValidateRequiredText(firstName, "FirstName");
    public string LastName
    {
        get;
        private set => field = ValidateRequiredText(value, "LastName");
    } = ValidateRequiredText(lastName, "LastName");
    public string Dni
    {
        get;
        private set => field = ValidateDni(value);
    } = ValidateDni(dni);
    public string FileNumber
    {
        get;
        private set => field = ValidateRequiredText(value, "FileNumber");
    } = ValidateRequiredText(fileNumber, "FileNumber");
    public decimal Salary
    {
        get;
        private set => field = ValidateNonNegative(value, "Salary");
    } = ValidateNonNegative(salary, "Salary");
    public string Job
    {
        get;
        private set => field = ValidateRequiredText(value, "Job");
    } = ValidateRequiredText(job, "Job");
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
        if (GetType() == typeof(Employee) && dto.SalaryBonus != null)
            throw new BusinessRuleException("SalaryBonus field not supported by non-manager employees.");

        string validatedFirstName = ValidateRequiredText(dto.FirstName, "FirstName");
        string validatedLastName = ValidateRequiredText(dto.LastName, "LastName");
        string validatedDni = ValidateDni(dto.Dni);
        string validatedFileNumber = ValidateRequiredText(dto.FileNumber, "FileNumber");
        decimal validatedSalary = ValidateNonNegative(dto.Salary, "Salary");
        string validatedJob = ValidateRequiredText(dto.Job, "Job");
        
        FirstName = validatedFirstName;
        LastName = validatedLastName;
        Dni = validatedDni;
        FileNumber = validatedFileNumber;
        Salary = validatedSalary;
        Job = validatedJob;
    }

    public override string ToString()
    {
        string status = IsActive ? "Active" : "Inactive";
        return $"[{FileNumber}] ID: {Id} | DNI: {Dni} | {LastName}, {FirstName} | {Job} | Salary: ${GetTotalSalary():N2} ({status})";
    }
    
    // ! Validation methods
    protected static string ValidateRequiredText(string value, string fieldName)
    {
        string trimmed = (value ?? string.Empty).Trim();
        return string.IsNullOrWhiteSpace(trimmed)
            ? throw new ArgumentException($"{fieldName} field cannot be empty.")
            : trimmed;
    }

    protected static decimal ValidateNonNegative(decimal value, string fieldName)
        => value < 0
            ? throw new ArgumentException($"{fieldName} field cannot be negative.")
            : value;
    
    protected static string ValidateDni(string value)
    {
        string trimmed = (value ?? string.Empty).Trim();
        return string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > 8 || !trimmed.All(char.IsDigit)
            ? throw new ArgumentException("DNI field must be a numeric value of up to 8 digits.")
            : trimmed;
    }
}