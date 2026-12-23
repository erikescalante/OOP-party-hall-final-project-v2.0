using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Entities;
using PartyHallProject.Domain.Enums;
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
    
    /**** CONSTRUCTOR ****/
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
    
    // ! Persistence 
    private void SaveServices() => _fileManager.WriteFile(_servicesPath, _services);
    private void SaveEmployees() => _fileManager.WriteFile(_employeesPath, _employees);
    private void SaveEvents() => _fileManager.WriteFile(_eventsPath, _events);

    // ! Services
    public Service AddService(ServiceDto dto)
    {
        Service? service = _services.FirstOrDefault(s =>
            string.Equals(s.Name.Trim(), dto.Name.Trim(), StringComparison.OrdinalIgnoreCase));
        
        if (service != null)
        {
            throw new InvalidOperationException(service.IsActive 
                ? $"Service with name '{service.Name}' already exists." 
                : $"Service with name '{service.Name}' already exists and is marked as inactive."
            );
        }

        var newService = new Service(
            dto.Name,
            dto.Description,
            dto.UnitPrice
            );
        
        _services.Add(newService);
        SaveServices();
        return newService;
    }
    public Service? GetService(string id)
    {
        return _services.FirstOrDefault(service => 
            string.Equals(service.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    public IReadOnlyList<Service> GetServices()
    {
        return _services.AsReadOnly();
    }
    public void DeactivateService(string id)
    {
        Service service = GetService(id) ??
                  throw new KeyNotFoundException($"No service with ID '{id}' was found.");
        
        if(!service.IsActive)
            throw new InvalidOperationException($"Service with ID '{id}' is already inactive.");
        
        service.Deactivate();
        SaveServices();
    }
    public void ReactivateService(string id)
    {
        Service service = GetService(id) ??
                          throw new KeyNotFoundException($"No service with ID '{id}' was found.");
        
        if(service.IsActive)
            throw new InvalidOperationException($"Service with ID '{id}' is already active.");
        
        service.Activate();
        SaveServices();
    }
    public Service UpdateService(string id, ServiceDto dto)
    {
        Service service = GetService(id) ??
                          throw new KeyNotFoundException($"No service with ID '{id}' was found.");
        
        if(!service.IsActive)
            throw new InvalidOperationException($"Service with ID '{id}' is inactive. Activate it before updating.");
        
        bool conflict = _services.Any(s =>
            s.Id != service.Id &&
            string.Equals(s.Name.Trim(), dto.Name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (conflict)
            throw new InvalidOperationException($"Another service with name '{dto.Name}' already exists.");
        
        service.UpdateDetails(dto);
        SaveServices();
        return service;
    }
    
    // ! Employees
    public Employee AddEmployee(EmployeeDto dto)
    {
        Employee? employee = _employees.FirstOrDefault(e => 
            string.Equals(e.Dni.Trim(), dto.Dni.Trim(), StringComparison.OrdinalIgnoreCase) 
            || string.Equals(e.FileNumber.Trim(), dto.FileNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        if (employee != null)
        {
            throw new InvalidOperationException(employee.IsActive 
                    ? "There is already an employee with the DNI/FileNumber entered." 
                    : "There is an inactive employee with the DNI/FileNumber entered."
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
    public Employee? GetEmployee(string id)
    {
        return _employees.FirstOrDefault(employee => 
            string.Equals(employee.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    public IReadOnlyList<Employee> GetEmployees()
    {
        return _employees.AsReadOnly();
    }

    public IReadOnlyList<EventManager> GetManagers()
    {
         return _employees.OfType<EventManager>().ToList().AsReadOnly();
    }
    public void DeactivateEmployee(string id)
    {
        Employee employee = GetEmployee(id)
                            ?? throw new KeyNotFoundException($"No employee with ID '{id}' was found.");

        if (!employee.IsActive)
            throw new InvalidOperationException($"Employee with ID '{id}' is already inactive.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (employee is EventManager em && _events.Any(ev =>
                ev.Status == EventStatus.Confirmed && ev.Date >= today && ev.ManagerId == em.Id))
        {
            throw new InvalidOperationException(
                $"Employee with ID '{id}' has upcoming confirmed events assigned. Reassign them before deactivating.");
        }

        employee.Deactivate();
        SaveEmployees();
    }
    public void ReactivateEmployee(string id)
    {
        Employee employee = GetEmployee(id)
                            ?? throw new KeyNotFoundException($"No employee with ID '{id}' was found.");
        
        if (employee.IsActive)
            throw new InvalidOperationException($"Employee with ID '{id}' is already active.");
        
        employee.Activate();
        SaveEmployees();
    }
    public Employee UpdateEmployee(string id, EmployeeDto dto)
    {
        Employee employee = GetEmployee(id)
                            ?? throw new KeyNotFoundException($"No employee with ID '{id}' was found.");

        if (!employee.IsActive)
            throw new InvalidOperationException($"Employee with ID '{id}' is inactive. Activate them before updating.");
        
        bool conflict = _employees.Any(e =>
            e.Id != employee.Id &&
            (string.Equals(e.Dni.Trim(), dto.Dni.Trim(), StringComparison.OrdinalIgnoreCase) ||
             string.Equals(e.FileNumber.Trim(), dto.FileNumber.Trim(), StringComparison.OrdinalIgnoreCase)));

        if (conflict)
            throw new InvalidOperationException("Another employee already has the DNI or FileNumber entered.");
        
        employee.UpdateInfo(dto); 
        SaveEmployees();
        return employee;
    }
    
    // ! Events
    public Event BookEvent(EventDto dto)
    {
        throw new NotImplementedException();
    }
    public Event? GetEvent(string id)
    {
        return _events.FirstOrDefault(e => 
            string.Equals(e.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    public IReadOnlyList<Event> GetEvents()
    {
        return _events
            .OrderBy(e => e.Date)
            .ThenBy(e => e.Time)
            .ToList()
            .AsReadOnly();
    }
    public IReadOnlyList<Event> GetEventsByMonth(int year, int month)
    {
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
        
        return _events
            .Where(e => e.Date.Year == year && e.Date.Month == month)
            .OrderBy(e => e.Date)
            .ThenBy(e => e.Time)
            .ToList()
            .AsReadOnly();
    }
    public CancellationSummary CancelEvent(string id, DateOnly cancellationDate)
    {
        throw new NotImplementedException();
    }
    public Event UpdateEvent(string id, EventDto dto)
    {
        Event anEvent = GetEvent(id)
                            ?? throw new KeyNotFoundException($"No event with ID '{id}' was found.");
        
        if (anEvent.Status == EventStatus.Cancelled)
            throw new InvalidOperationException(
                $"The event with ID '{id}' is marked as cancelled. Confirm it before updating.");

        if (_events.Any(e => e.Id != anEvent.Id && Equals(e.Date, dto.Date)))
            throw new InvalidOperationException($"An event is already booked for the date '{anEvent.Date}'");

        if (GetEmployee(dto.ManagerId) is not EventManager { IsActive: true })
            throw new InvalidOperationException($"The ManagerId '{dto.ManagerId}' belongs to an event manager that does not exist or is currently inactive");
        
        anEvent.UpdateDetails(dto);
        SaveEvents();
        return anEvent;
    }

    public void MarkEventAsConfirmed(string id)
    {
        Event anEvent = GetEvent(id)
                        ?? throw new KeyNotFoundException($"No event with ID '{id}' was found.");
        
        if(anEvent.Status == EventStatus.Confirmed)
            throw new InvalidOperationException($"Event with ID '{id}' is already marked as confirmed.");
        
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if(anEvent.Date < today)
            throw new InvalidOperationException($"The event with ID '{id}' has already passed its confirmation date.");
        
        anEvent.MarkAsConfirmed();
        SaveEvents();
    }
    public void MarkEventAsCancelled(string id)
    {
        Event anEvent = GetEvent(id)
                        ?? throw new KeyNotFoundException($"No event with ID '{id}' was found.");
        
        if(anEvent.Status == EventStatus.Cancelled)
            throw new InvalidOperationException($"Event with ID '{id}' is already marked as cancelled.");
        
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if(anEvent.Date < today)
            throw new InvalidOperationException($"The event with ID '{id}' has already passed its confirmation date.");
        
        anEvent.MarkAsCancelled();
        SaveEvents();
    }
    public IReadOnlyList<Client> GetClients()
    {
        return _events
            .Select(e => e.Client)
            .DistinctBy(c => c.Dni.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }
}