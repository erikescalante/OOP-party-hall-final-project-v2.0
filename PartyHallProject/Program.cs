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

        
        // venueManager.AddService(
        //     new ServiceDto("Security", "Access and parking control", 200m)
        // );

        IReadOnlyList<Service> services = venueManager.GetServices();
        // foreach (Service s in services) Console.WriteLine(s);
        
        // venueManager.DeactivateService(services[0].Id);
        // venueManager.ReactivateService(services[0].Id);
        venueManager.UpdateService(
            id:"a83f1c2",
            dto: new ServiceDto( "Security", "Access and parking control", 400m)
        );
    }
}