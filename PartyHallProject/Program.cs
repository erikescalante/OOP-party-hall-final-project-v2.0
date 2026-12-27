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
            ResolveDataDirectory()
            );

        
    }

    private static string ResolveDataDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, "PartyHallProject", "Data");
            if (Directory.Exists(candidate))
                return candidate;

            string directCandidate = Path.Combine(directory.FullName, "Data");
            if (Directory.Exists(directCandidate) && File.Exists(Path.Combine(directCandidate, "services.json")))
                return directCandidate;

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}