using PartyHallProject.Domain.DTOs;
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
    public Service AddService(ServiceDto dto)
    {
        throw new NotImplementedException();
    }
    public void RemoveService(string id)
    {
        throw new NotImplementedException();
    }
    public Service? GetService(string id)
    {
        throw new NotImplementedException();
    }
    public List<Service> GetServices()
    {
        throw new NotImplementedException();
    }
    public Service UpdateService(string id, ServiceDto dto)
    {
        throw new NotImplementedException();
    }
    
    // Employees
    public Employee AddEmployee(EmployeeDto dto)
    {
        Employee? employee = _employees.FirstOrDefault(e => 
            string.Equals(e.Dni.Trim(), dto.Dni.Trim(), StringComparison.OrdinalIgnoreCase) 
            || string.Equals(e.FileNumber.Trim(), dto.FileNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        if (employee != null)
        {
            throw new InvalidOperationException(employee.IsActive 
                    ? "There is already an employee with the DNI/FileNumber entered" 
                    : "There is an inactive employee with the DNI/FileNumber entered"
                );
        }   

        Employee newEmployee = dto.SalaryBonus is decimal bonus
            ? new EventManager(
                dto.FirstName, 
                dto.LastName, 
                dto.Dni, 
                dto.FileNumber, 
                dto.Salary, 
                dto.Job, 
                bonus
                )
            : new Employee(
                dto.FirstName, 
                dto.LastName, 
                dto.Dni, 
                dto.FileNumber, 
                dto.Salary, 
                dto.Job
                );
        
        _employees.Add(newEmployee);
        SaveEmployees();
        return newEmployee;
    }
    public void RemoveEmployee(string id)
    {
        throw new NotImplementedException();
    }
    public Employee? GetEmployee(string id)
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
    public Service UpdateEmployee(string id, EmployeeDto dto)
    {
        throw new NotImplementedException();
    }
    
    // Events
    public Event BookEvent(EventDto dto)
    {
        throw new NotImplementedException();
    }
    public CancellationSummary CancelEvent(string id, DateOnly cancellationDate)
    {
        throw new NotImplementedException();
    }
    public Event? GetEvent(string id)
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
    public Service UpdateEvent(string id, EventDto dto)
    {
        throw new NotImplementedException();
    }
    public List<Client> GetClients()
    {
        throw new NotImplementedException();
    }
}