using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Helpers;

namespace PartyHallProject.Domain.Entities;

public class Employee(string firstName, string lastName, string dni, string fileNumber, decimal salary, string job)
{
    /**** FIELDS ****/
    public string Id { get; private set; } = Utils.GenerateId();
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string Dni { get; private set; } = dni;
    public string FileNumber { get; private set; } = fileNumber;
    public decimal Salary { get; private set; } = salary;
    public string Job { get; private set; } = job;
    public bool IsActive { get; private set; } = true;

    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public virtual decimal GetTotalSalary() => Salary;

    public virtual void UpdateInfo(EmployeeDto employeeDto)
    {
        FirstName = employeeDto.FirstName;
        LastName = employeeDto.LastName;
        Dni = employeeDto.Dni;
        FileNumber = employeeDto.FileNumber;
        Salary = employeeDto.Salary;
        Job = employeeDto.Job;
    }
}