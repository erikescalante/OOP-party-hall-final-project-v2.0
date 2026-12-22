using PartyHallProject.Domain.DTOs;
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
        
        venueManager.DeactivateEmployee("b73c9d2");
    }
}