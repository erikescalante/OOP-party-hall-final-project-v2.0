using PartyHallProject.Domain.DTOs;
using PartyHallProject.Persistence;

namespace PartyHallProject;

public static partial class Program
{
    private static void Main(string[] args)
    {
        var venueManager = new VenueManager(
            new JsonFileManager(),
            "./PartyHallProject/Data/"
            );

        // venueManager.AddEmployee(
        //     new EmployeeDto(
        //         FirstName: "Andrés",
        //         LastName: "Lopilato",
        //         Dni: "23456789",
        //         FileNumber: "PH-003",
        //         Salary: 1_500m,
        //         Job: "Chef",
        //         SalaryBonus: 600m
        //         )
        //     );
    }
}