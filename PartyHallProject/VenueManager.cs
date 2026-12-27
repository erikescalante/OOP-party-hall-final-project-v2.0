using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Entities;
using PartyHallProject.Domain.Enums;
using PartyHallProject.Exceptions;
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
        ArgumentNullException.ThrowIfNull(dto);
        string name = (dto.Name ?? string.Empty).Trim();

        Service? serviceMatch = _services.FirstOrDefault(s =>
            string.Equals(s.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
        
        if (serviceMatch != null)
        {
            throw new DuplicateEntityException(serviceMatch.IsActive 
                ? $"Service with name '{serviceMatch.Name}' already exists." 
                : $"Service with name '{serviceMatch.Name}' already exists and is marked as inactive."
            );
        }

        var service = new Service(
            dto.Name,
            dto.Description,
            dto.UnitPrice
            );
        
        _services.Add(service);
        SaveServices();
        return service;
    }
    public Service? GetService(string id)
    {
        if(string.IsNullOrWhiteSpace(id)) return null;
        
        return _services.FirstOrDefault(service => 
            string.Equals(service.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    public IReadOnlyList<Service> GetServices()
    {
        return _services.AsReadOnly();
    }
    public IReadOnlyList<Service> GetActiveServices()
    {
        return _services.Where(s => s.IsActive).ToList().AsReadOnly();
    }
    public void DeactivateService(string id)
    {
        Service serviceMatch = GetService(id) ??
                  throw new EntityNotFoundException("service", id);
        
        if(!serviceMatch.IsActive)
            throw new BusinessRuleException($"Service with ID '{id}' is already inactive.");
        
        serviceMatch.Deactivate();
        SaveServices();
    }
    public void ReactivateService(string id)
    {
        Service serviceMatch = GetService(id) ??
                               throw new EntityNotFoundException("service", id);
        
        if(serviceMatch.IsActive)
            throw new BusinessRuleException($"Service with ID '{id}' is already active.");
        
        serviceMatch.Activate();
        SaveServices();
    }
    public Service UpdateService(string id, ServiceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        string name = (dto.Name ?? string.Empty).Trim();

        Service serviceMatch = GetService(id) ??
                               throw new EntityNotFoundException("service", id);
        
        if(!serviceMatch.IsActive)
            throw new BusinessRuleException($"Service with ID '{id}' is inactive. Activate it before updating.");
        
        bool conflict = _services.Any(s =>
            s.Id != serviceMatch.Id &&
            string.Equals(s.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));

        if (conflict)
            throw new DuplicateEntityException($"Another service with name '{dto.Name}' already exists.");
        
        serviceMatch.UpdateDetails(dto);
        SaveServices();
        return serviceMatch;
    }
    
    // ! Employees
    public Employee AddEmployee(EmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        string dni = (dto.Dni ?? string.Empty).Trim();
        string fileNumber = (dto.FileNumber ?? string.Empty).Trim();

        Employee? employeeMatch = _employees.FirstOrDefault(e => 
            string.Equals(e.Dni.Trim(), dni, StringComparison.OrdinalIgnoreCase) 
            || string.Equals(e.FileNumber.Trim(), fileNumber, StringComparison.OrdinalIgnoreCase));
        if (employeeMatch != null)
        {
            throw new DuplicateEntityException(employeeMatch.IsActive 
                    ? "There is already an employee with the DNI/FileNumber entered." 
                    : "There is an inactive employee with the DNI/FileNumber entered."
                );
        }   

        Employee employee = dto.SalaryBonus is decimal bonus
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
        
        _employees.Add(employee);
        SaveEmployees();
        return employee;
    }
    public Employee? GetEmployee(string id)
    {
        if(string.IsNullOrWhiteSpace(id)) return null;
        
        return _employees.FirstOrDefault(employee => 
            string.Equals(employee.Id.Trim(), id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    public IReadOnlyList<Employee> GetEmployees()
    {
        return _employees.AsReadOnly();
    }
    public IReadOnlyList<Employee> GetActiveEmployees()
    {
        return _employees.Where(e => e.IsActive).ToList().AsReadOnly();
    }

    public IReadOnlyList<EventManager> GetManagers()
    {
         return _employees.OfType<EventManager>().ToList().AsReadOnly();
    }
    public IReadOnlyList<EventManager> GetActiveManagers()
    {
        return _employees.OfType<EventManager>().Where(m => m.IsActive).ToList().AsReadOnly();
    }
    public void DeactivateEmployee(string id)
    {
        Employee employeeMatch = GetEmployee(id)
                            ?? throw new EntityNotFoundException("employee", id);

        if (!employeeMatch.IsActive)
            throw new BusinessRuleException($"Employee with ID '{id}' is already inactive.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (employeeMatch is EventManager em && _events.Any(ev =>
                ev.Status == EventStatus.Confirmed && ev.Date >= today && ev.ManagerId == em.Id))
        {
            throw new BusinessRuleException(
                $"Employee with ID '{id}' has upcoming confirmed events assigned. Reassign them before deactivating.");
        }

        employeeMatch.Deactivate();
        SaveEmployees();
    }
    public void ReactivateEmployee(string id)
    {
        Employee employeeMatch = GetEmployee(id)
                                 ?? throw new EntityNotFoundException("employee", id);
        
        if (employeeMatch.IsActive)
            throw new BusinessRuleException($"Employee with ID '{id}' is already active.");
        
        employeeMatch.Activate();
        SaveEmployees();
    }
    public Employee UpdateEmployee(string id, EmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        string dni = (dto.Dni ?? string.Empty).Trim();
        string fileNumber = (dto.FileNumber ?? string.Empty).Trim();

        Employee employeeMatch = GetEmployee(id)
                                 ?? throw new EntityNotFoundException("employee", id);

        if (!employeeMatch.IsActive)
            throw new BusinessRuleException($"Employee with ID '{id}' is inactive. Activate them before updating.");
        
        bool conflict = _employees.Any(e =>
            e.Id != employeeMatch.Id &&
            (string.Equals(e.Dni.Trim(), dni, StringComparison.OrdinalIgnoreCase) ||
             string.Equals(e.FileNumber.Trim(), fileNumber, StringComparison.OrdinalIgnoreCase)));

        if (conflict)
            throw new DuplicateEntityException("Another employee already has the DNI or FileNumber entered.");
        
        employeeMatch.UpdateInfo(dto); 
        SaveEmployees();
        return employeeMatch;
    }
    
    // ! Events
    public Event BookEvent(EventDto dto, IReadOnlyCollection<(string ServiceId, int Quantity)>? initialServices = null)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (_events.Any(e => Equals(e.Date, dto.Date) && e.Status == EventStatus.Confirmed))
            throw new DateAlreadyBookedException(dto.Date);
        
        if (GetEmployee(dto.ManagerId) is not EventManager { IsActive: true })
            throw new BusinessRuleException($"The ManagerId '{dto.ManagerId}' belongs to an event manager that does not exist or is currently inactive.");

        List<ContractedService> contractedServices = [];
        if (initialServices is { Count: > 0 })
        {
            var seenServiceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (serviceId, quantity) in initialServices)
            {
                if (quantity <= 0)
                    throw new ArgumentOutOfRangeException(nameof(initialServices), "Service quantity must be greater than zero.");

                Service serviceMatch = GetService(serviceId)
                    ?? throw new EntityNotFoundException("service", serviceId);

                if (!serviceMatch.IsActive)
                    throw new BusinessRuleException($"Service '{serviceMatch.Name}' is inactive and cannot be added.");

                if (!seenServiceIds.Add(serviceMatch.Id.Trim()))
                    throw new DuplicateEntityException($"Service '{serviceMatch.Name}' is duplicated in the booking request.");

                contractedServices.Add(ContractedService.FromService(serviceMatch, quantity));
            }
        }

        var newEvent = new Event(
            dto.Client,
            dto.Date,
            dto.Time,
            dto.Type,
            dto.ManagerId,
            dto.Deposit
            );

        foreach (ContractedService contracted in contractedServices)
            newEvent.AddService(contracted);

        _events.Add(newEvent);
        SaveEvents();
        return newEvent;
    }
    public Event? GetEvent(string id)
    {
        if(string.IsNullOrWhiteSpace(id)) return null;
        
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
    public Event UpdateEvent(string id, EventDto dto)
    {
        Event eventMatch = GetEvent(id)
                            ?? throw new EntityNotFoundException("event", id);
        
        if (eventMatch.Status == EventStatus.Cancelled)
            throw new BusinessRuleException(
                $"The event with ID '{id}' is cancelled. Re-confirm it before updating.");

        if (_events.Any(e => 
                e.Id != eventMatch.Id && Equals(e.Date, dto.Date) && e.Status == EventStatus.Confirmed))
            throw new DateAlreadyBookedException(dto.Date);

        if (GetEmployee(dto.ManagerId) is not EventManager { IsActive: true })
            throw new BusinessRuleException($"The ManagerId '{dto.ManagerId}' belongs to an event manager that does not exist or is currently inactive.");
        
        eventMatch.UpdateDetails(dto);
        SaveEvents();
        return eventMatch;
    }
    public void MarkEventAsConfirmed(string id)
    {
        Event eventMatch = GetEvent(id)
                        ?? throw new EntityNotFoundException("event", id);
        
        if(eventMatch.Status == EventStatus.Confirmed)
            throw new BusinessRuleException($"Event with ID '{id}' is already marked as confirmed.");
        
        if (_events.Any(e => e.Id != eventMatch.Id && e.Date == eventMatch.Date && e.Status == EventStatus.Confirmed))
            throw new DateAlreadyBookedException(eventMatch.Date, $"Another event is already confirmed for the date '{eventMatch.Date:yyyy-MM-dd}'.");

        if (GetEmployee(eventMatch.ManagerId) is not EventManager { IsActive: true })
            throw new BusinessRuleException($"Assigned manager '{eventMatch.ManagerId}' does not exist or is inactive.");
        
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if(eventMatch.Date < today)
            throw new BusinessRuleException($"The event with ID '{id}' has already passed its confirmation date.");
        
        eventMatch.MarkAsConfirmed();
        SaveEvents();
    }
    public void AddServiceToEvent(string eventId, string serviceId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        Event eventMatch = GetEvent(eventId)
                           ?? throw new EntityNotFoundException("event", eventId);

        if (eventMatch.Status == EventStatus.Cancelled)
            throw new BusinessRuleException($"Cannot add services to cancelled event '{eventId}'.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (eventMatch.Date < today)
            throw new BusinessRuleException($"Cannot add services to a past event ('{eventId}').");

        Service serviceMatch = GetService(serviceId)
                               ?? throw new EntityNotFoundException("service", serviceId);

        if (!serviceMatch.IsActive)
            throw new BusinessRuleException($"Service '{serviceMatch.Name}' is inactive and cannot be added.");

        if (eventMatch.Services.Any(s => string.Equals(s.ServiceId.Trim(), serviceMatch.Id.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateEntityException($"Service '{serviceMatch.Name}' is already added to event '{eventId}'.");

        ContractedService contracted = ContractedService.FromService(serviceMatch, quantity);
        eventMatch.AddService(contracted);
        SaveEvents();
    }
    public void RemoveServiceFromEvent(string eventId, string serviceId)
    {
        Event eventMatch = GetEvent(eventId)
                           ?? throw new EntityNotFoundException("event", eventId);

        if (eventMatch.Status == EventStatus.Cancelled)
            throw new BusinessRuleException($"Cannot remove services from cancelled event '{eventId}'.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (eventMatch.Date < today)
            throw new BusinessRuleException($"Cannot remove services from a past event ('{eventId}').");

        eventMatch.RemoveService(serviceId);
        SaveEvents();
    }
    public void UpdateServiceQuantityInEvent(string eventId, string serviceId, int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity must be greater than zero.");

        Event eventMatch = GetEvent(eventId)
                           ?? throw new EntityNotFoundException("event", eventId);

        if (eventMatch.Status == EventStatus.Cancelled)
            throw new BusinessRuleException($"Cannot update services in cancelled event '{eventId}'.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (eventMatch.Date < today)
            throw new BusinessRuleException($"Cannot update services in a past event ('{eventId}').");

        eventMatch.UpdateServiceQuantity(serviceId, newQuantity);
        SaveEvents();
    }
    public CancellationSummary CancelEvent(string id, DateOnly cancellationDate)
    {
        Event eventMatch = GetEvent(id)
                           ?? throw new EntityNotFoundException("event", id);

        if (eventMatch.Status == EventStatus.Cancelled)
            throw new BusinessRuleException($"Event with ID '{id}' is already marked as cancelled.");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (eventMatch.Date < today)
            throw new BusinessRuleException($"Cannot cancel an event whose date has already passed.");

        if (cancellationDate > eventMatch.Date)
            throw new BusinessRuleException("Cancellation date cannot be after the event date.");

        bool moreThanOneMonthNotice = cancellationDate < eventMatch.Date.AddMonths(-1);
        CancellationSummary summary;

        if (moreThanOneMonthNotice)
        {
            summary = new CancellationSummary(
                DepositRefunded: false,
                RefundedAmount: 0m,
                AmountDue: 0m,
                Reason: "Cancelled more than one month in advance. Deposit is not refunded."
            );
        }
        else
        {
            decimal amountDue = Math.Max(0m, eventMatch.TotalAmount - eventMatch.Deposit);
            summary = new CancellationSummary(
                DepositRefunded: false,
                RefundedAmount: 0m,
                AmountDue: amountDue,
                Reason: "Cancelled one month or less in advance. Remaining balance of the full event is due."
            );
        }

        eventMatch.MarkAsCancelled();
        SaveEvents();
        return summary;
    }
    public IReadOnlyList<Client> GetClients()
    {
        return _events
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Time)
            .Select(e => e.Client)
            .DistinctBy(c => c.Dni.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }
}