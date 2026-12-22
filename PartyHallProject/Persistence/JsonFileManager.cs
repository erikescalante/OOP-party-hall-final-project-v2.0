using System.Text.Json;
using System.Text.Json.Serialization;

namespace PartyHallProject.Persistence;

public class JsonFileManager
{
    /**** FIELDS ****/
    private static readonly JsonSerializerOptions OptionsWrite =
        new()
        {
            WriteIndented = true, 
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, 
            Converters = { new JsonStringEnumConverter() }
        };
    
    private static readonly JsonSerializerOptions OptionsRead =
        new()
        {
            PropertyNameCaseInsensitive = true, 
            Converters = { new JsonStringEnumConverter() }
        };
    
    /**** METHODS ****/
    public void WriteFile<T>(string path, List<T> data)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(data, OptionsWrite);
        File.WriteAllText(path, json);
    }
    
    public List<T> ReadFile<T>(string path)
    {
        if (!File.Exists(path))
            return [];

        string json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        return JsonSerializer.Deserialize<List<T>>(json, OptionsRead)
               ?? throw new InvalidDataException($"The file '{path}' does not contain valid data.");
    }
}