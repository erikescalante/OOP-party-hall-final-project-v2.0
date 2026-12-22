using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Entities;
using PartyHallProject.Persistence;

namespace PartyHallProject;

public static class Program
{
    private static void Main(string[] args)
    {
        var venueManager = new VenueManager(
            new JsonFileManager(),
            "./PartyHallProject/Data/"
            );

        // venueManager.AddEmployee(
        //     new EmployeeDto(
        //         FirstName: "",
        //         LastName: "",
        //         Dni: "",
        //         FileNumber: "",
        //         Salary: 0m,
        //         Job: "",
        //         SalaryBonus: 0m
        //         )
        //     );
        
        // venueManager.DeactivateEmployee("b73c9d2");

        IReadOnlyList<Employee> employees = venueManager.GetEmployees();
        // foreach (Employee e in employees)
        // {
        //     Console.WriteLine(e); 
        // }
        //
        Employee employee = venueManager.GetEmployee(employees[0].Id)!;
        // Console.WriteLine(employee); 
        
        venueManager.UpdateEmployee( employee.Id, 
        new EmployeeDto(
            FirstName: "Luciano",
            LastName: "Fernandez",
            Dni: "30124567",
            FileNumber: "PH-001",
            Salary: 1800,
            Job: "Receptionist"
            )
        );
    }
}