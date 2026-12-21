using PartyHallProject.Domain.Entities;
using PartyHallProject.Persistence;

namespace PartyHallProject;

public class VenueManager
{
    /**** FIELDS ****/
    private readonly JsonFileManager _fileManager;
    private readonly string _servicesPath;
    private readonly string _employeesPath;
    private readonly string _eventsPath;

    private readonly List<Service> _services;
    private readonly List<Employee> _employees;
    private readonly List<Event> _events;

    public VenueManager(JsonFileManager fileManager, string dataDirectory)
    {
        _fileManager = fileManager;

        _servicesPath = Path.Combine(dataDirectory, "services.json");
        _employeesPath = Path.Combine(dataDirectory, "employees.json");
        _eventsPath = Path.Combine(dataDirectory, "events.json");

        _employees = _fileManager.ReadFile<Employee>(_employeesPath);
        _services = _fileManager.ReadFile<Service>(_servicesPath);
        _events = _fileManager.ReadFile<Event>(_eventsPath);
    }

    /**** METHODS ****/
    private void SaveServices() => _fileManager.WriteFile(_servicesPath, _services);
    private void SaveEmployees() => _fileManager.WriteFile(_employeesPath, _employees);
    private void SaveEvents() => _fileManager.WriteFile(_eventsPath, _events);

    // Services
    public void AddService()
    {
        throw new NotImplementedException();
    }
    public void RemoveService(string serviceId)
    {
        throw new NotImplementedException();
    }
    public Service? GetService(string serviceId)
    {
        throw new NotImplementedException();
    }
    public List<Service> GetServices()
    {
        throw new NotImplementedException();
    }
    
    // Employees
    public void AddEmployee()
    {
        throw new NotImplementedException();
    }
    public void RemoveEmployee(string employeeId)
    {
        throw new NotImplementedException();
    }
    public Employee? GetEmployee(string employeeId)
    {
        throw new NotImplementedException();
    }
    public List<Employee> GetEmployees()
    {
        throw new NotImplementedException();
    }
    public List<EventManager> GetManagers()
    {
        throw new NotImplementedException();
    }
    
    // Events
    public Event BookEvent()
    {
        throw new NotImplementedException();
    }
    public CancellationSummary CancelEvent(string eventId, DateOnly cancellationDate)
    {
        throw new NotImplementedException();
    }
    public Event? GetEvent(string eventId)
    {
        throw new NotImplementedException();
    }
    public List<Event> GetEvents()
    {
        throw new NotImplementedException();
    }
    public List<Event> GetEventsByMonth(int year, int month)
    {
        throw new NotImplementedException();
    }
    public List<Client> GetClients()
    {
        throw new NotImplementedException();
    }
}