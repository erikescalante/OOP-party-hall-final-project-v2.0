using PartyHallProject.Domain.DTOs;
using PartyHallProject.Domain.Entities;
using PartyHallProject.Persistence;
using PartyHallProject.UI;

namespace PartyHallProject;

public static class Program
{
    private static void Main(string[] args)
    {
        var venueManager = new VenueManager(
            new JsonFileManager(),
            ResolveDataDirectory()
        );

        RunMainMenu(venueManager);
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

    // ! Menus
    private static void RunMainMenu(VenueManager venueManager)
    {
        bool exit = false;
        while (!exit)
        {
            ConsoleHelper.WriteHeader("Party Hall Management System");
            Console.WriteLine("1. Services Management");
            Console.WriteLine("2. Employees Management");
            Console.WriteLine("3. Events Management");
            Console.WriteLine("4. Reports & Printing");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    RunServicesMenu(venueManager);
                    break;
                case "2":
                    RunEmployeesMenu(venueManager);
                    break;
                case "3":
                    RunEventsMenu(venueManager);
                    break;
                case "4":
                    RunReportsMenu(venueManager);
                    break;
                case "0":
                    exit = true;
                    Console.Clear();
                    ConsoleHelper.WriteSuccess("Goodbye!");
                    break;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private static void RunServicesMenu(VenueManager venueManager)
    {
        bool back = false;
        while (!back)
        {
            ConsoleHelper.WriteHeader("Services Management");
            Console.WriteLine("1. List all services");
            Console.WriteLine("2. List active services");
            Console.WriteLine("3. View service details");
            Console.WriteLine("4. Add service");
            Console.WriteLine("5. Update service");
            Console.WriteLine("6. Deactivate service");
            Console.WriteLine("7. Reactivate service");
            Console.WriteLine("0. Back");
            Console.Write("\nSelect an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListAllServices(venueManager); break;
                case "2": ListActiveServices(venueManager); break;
                case "3": ViewServiceDetails(venueManager); break;
                case "4": AddService(venueManager); break;
                case "5": UpdateService(venueManager); break;
                case "6": DeactivateService(venueManager); break;
                case "7": ReactivateService(venueManager); break;
                case "0": back = true; break;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private static void RunEmployeesMenu(VenueManager venueManager)
    {
        bool back = false;
        while (!back)
        {
            ConsoleHelper.WriteHeader("Employees Management");
            Console.WriteLine("1. List all employees");
            Console.WriteLine("2. List active employees");
            Console.WriteLine("3. List all event managers");
            Console.WriteLine("4. List active event managers");
            Console.WriteLine("5. View employee details");
            Console.WriteLine("6. Add employee / event manager");
            Console.WriteLine("7. Update employee / event manager");
            Console.WriteLine("8. Deactivate employee");
            Console.WriteLine("9. Reactivate employee");
            Console.WriteLine("0. Back");
            Console.Write("\nSelect an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListAllEmployees(venueManager); break;
                case "2": ListActiveEmployees(venueManager); break;
                case "3": ListAllManagers(venueManager); break;
                case "4": ListActiveManagers(venueManager); break;
                case "5": ViewEmployeeDetails(venueManager); break;
                case "6": AddEmployee(venueManager); break;
                case "7": UpdateEmployee(venueManager); break;
                case "8": DeactivateEmployee(venueManager); break;
                case "9": ReactivateEmployee(venueManager); break;
                case "0": back = true; break;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private static void RunEventsMenu(VenueManager venueManager)
    {
        bool back = false;
        while (!back)
        {
            ConsoleHelper.WriteHeader("Events Management");
            Console.WriteLine("1. List all events");
            Console.WriteLine("2. View event details");
            Console.WriteLine("3. Book a new event");
            Console.WriteLine("4. Update event");
            Console.WriteLine("5. Re-confirm a cancelled event");
            Console.WriteLine("6. Cancel event");
            Console.WriteLine("7. Add service to event");
            Console.WriteLine("8. Update service quantity in event");
            Console.WriteLine("9. Remove service from event");
            Console.WriteLine("0. Back");
            Console.Write("\nSelect an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListAllEvents(venueManager); break;
                case "2": ViewEventDetails(venueManager); break;
                case "3": BookEvent(venueManager); break;
                case "4": UpdateEvent(venueManager); break;
                case "5": ConfirmEvent(venueManager); break;
                case "6": CancelEvent(venueManager); break;
                case "7": AddServiceToEvent(venueManager); break;
                case "8": UpdateServiceQuantityInEvent(venueManager); break;
                case "9": RemoveServiceFromEvent(venueManager); break;
                case "0": back = true; break;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private static void RunReportsMenu(VenueManager venueManager)
    {
        bool back = false;
        while (!back)
        {
            ConsoleHelper.WriteHeader("Reports & Printing");
            Console.WriteLine("1. List all events");
            Console.WriteLine("2. List events by month");
            Console.WriteLine("3. List clients");
            Console.WriteLine("4. List employees");
            Console.WriteLine("5. List event managers");
            Console.WriteLine("6. List services");
            Console.WriteLine("0. Back");
            Console.Write("\nSelect an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListAllEvents(venueManager); break;
                case "2": ListEventsByMonth(venueManager); break;
                case "3": ListClients(venueManager); break;
                case "4": ListAllEmployees(venueManager); break;
                case "5": ListAllManagers(venueManager); break;
                case "6": ListAllServices(venueManager); break;
                case "0": back = true; break;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please try again.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    // ! Services Handlers
    private static void ListAllServices(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("All Services");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintServices(venueManager.GetServices(), "All Services"));
        ConsoleHelper.Pause();
    }

    private static void ListActiveServices(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Active Services");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintServices(venueManager.GetActiveServices(), "Active Services"));
        ConsoleHelper.Pause();
    }

    private static void ViewServiceDetails(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Service Details");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintServices(venueManager.GetServices(), "All Services");
            string id = ConsoleHelper.ReadRequiredString("Enter service ID");
            Service? service = venueManager.GetService(id);

            if (service is null)
            {
                ConsoleHelper.WriteError($"No service with ID '{id}' was found.");
                return;
            }

            Console.WriteLine();
            ConsoleHelper.WriteInfo(service.ToString());
        });
        ConsoleHelper.Pause();
    }

    private static void AddService(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Add Service");
        ConsoleHelper.RunSafely(() =>
        {
            string name = ConsoleHelper.ReadRequiredString("Service name");
            string description = ConsoleHelper.ReadRequiredString("Description");
            decimal unitPrice = ConsoleHelper.ReadDecimal("Unit price", min: 0m);

            Service created = venueManager.AddService(new ServiceDto(name, description, unitPrice));
            ConsoleHelper.WriteSuccess($"\nService '{created.Name}' created successfully (ID: {created.Id}).");
        });
        ConsoleHelper.Pause();
    }

    private static void UpdateService(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Update Service");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintServices(venueManager.GetActiveServices(), "Active Services");
            string id = ConsoleHelper.ReadRequiredString("Enter service ID to update");
            Service? existing = venueManager.GetService(id);

            if (existing is null)
            {
                ConsoleHelper.WriteError($"No service with ID '{id}' was found.");
                return;
            }

            ConsoleHelper.WriteWarning("Press Enter to keep the current value.");
            string name = ConsoleHelper.ReadOptionalString("Name", existing.Name);
            string description = ConsoleHelper.ReadOptionalString("Description", existing.Description);
            decimal unitPrice = ConsoleHelper.ReadDecimal("Unit price", min: 0m, currentValue: existing.UnitPrice);

            Service updated = venueManager.UpdateService(id, new ServiceDto(name, description, unitPrice));
            ConsoleHelper.WriteSuccess($"\nService '{updated.Name}' updated successfully.");
        });
        ConsoleHelper.Pause();
    }

    private static void DeactivateService(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Deactivate Service");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintServices(venueManager.GetActiveServices(), "Active Services");
            string id = ConsoleHelper.ReadRequiredString("Enter service ID to deactivate");

            venueManager.DeactivateService(id);
            ConsoleHelper.WriteSuccess($"\nService '{id}' deactivated successfully.");
        });
        ConsoleHelper.Pause();
    }

    private static void ReactivateService(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Reactivate Service");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintServices(venueManager.GetServices(), "All Services");
            string id = ConsoleHelper.ReadRequiredString("Enter service ID to reactivate");

            venueManager.ReactivateService(id);
            ConsoleHelper.WriteSuccess($"\nService '{id}' reactivated successfully.");
        });
        ConsoleHelper.Pause();
    }

    // ! Employees Handlers
    private static void ListAllEmployees(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("All Employees");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintEmployees(venueManager.GetEmployees(), "All Employees"));
        ConsoleHelper.Pause();
    }

    private static void ListActiveEmployees(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Active Employees");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintEmployees(venueManager.GetActiveEmployees(), "Active Employees"));
        ConsoleHelper.Pause();
    }

    private static void ListAllManagers(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("All Event Managers");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintManagers(venueManager.GetManagers(), "All Event Managers"));
        ConsoleHelper.Pause();
    }

    private static void ListActiveManagers(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Active Event Managers");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintManagers(venueManager.GetActiveManagers(), "Active Event Managers"));
        ConsoleHelper.Pause();
    }

    private static void ViewEmployeeDetails(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Employee Details");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEmployees(venueManager.GetEmployees(), "All Employees");
            string id = ConsoleHelper.ReadRequiredString("Enter employee ID");
            Employee? employee = venueManager.GetEmployee(id);

            if (employee is null)
            {
                ConsoleHelper.WriteError($"No employee with ID '{id}' was found.");
                return;
            }

            Console.WriteLine();
            ConsoleHelper.WriteInfo(employee.ToString());
        });
        ConsoleHelper.Pause();
    }

    private static void AddEmployee(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Add Employee / Event Manager");
        ConsoleHelper.RunSafely(() =>
        {
            string firstName = ConsoleHelper.ReadRequiredString("First name");
            string lastName = ConsoleHelper.ReadRequiredString("Last name");
            string dni = ConsoleHelper.ReadDni("DNI");
            string fileNumber = ConsoleHelper.ReadRequiredString("File number (e.g. PH-021)");
            decimal salary = ConsoleHelper.ReadDecimal("Base salary", min: 0m);
            string job = ConsoleHelper.ReadRequiredString("Job title");
            bool isManager = ConsoleHelper.ReadYesNo("Is this employee an Event Manager?");
            decimal? bonus = isManager ? ConsoleHelper.ReadDecimal("Salary bonus", min: 0m) : null;

            Employee created = venueManager.AddEmployee(
                new EmployeeDto(firstName, lastName, dni, fileNumber, salary, job, bonus));

            string role = created is EventManager ? "Event Manager" : "Employee";
            ConsoleHelper.WriteSuccess($"\n{role} '{created.FirstName} {created.LastName}' added successfully (ID: {created.Id}).");
        });
        ConsoleHelper.Pause();
    }

    private static void UpdateEmployee(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Update Employee / Event Manager");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEmployees(venueManager.GetActiveEmployees(), "Active Employees");
            string id = ConsoleHelper.ReadRequiredString("Enter employee ID to update");
            Employee? existing = venueManager.GetEmployee(id);

            if (existing is null)
            {
                ConsoleHelper.WriteError($"No employee with ID '{id}' was found.");
                return;
            }

            ConsoleHelper.WriteWarning("Press Enter to keep the current value.");
            string firstName = ConsoleHelper.ReadOptionalString("First name", existing.FirstName);
            string lastName = ConsoleHelper.ReadOptionalString("Last name", existing.LastName);
            string dni = ConsoleHelper.ReadDni("DNI", existing.Dni);
            string fileNumber = ConsoleHelper.ReadOptionalString("File number", existing.FileNumber);
            decimal salary = ConsoleHelper.ReadDecimal("Base salary", min: 0m, currentValue: existing.Salary);
            string job = ConsoleHelper.ReadOptionalString("Job title", existing.Job);
            decimal? bonus = existing is EventManager manager
                ? ConsoleHelper.ReadDecimal("Salary bonus", min: 0m, currentValue: manager.SalaryBonus)
                : null;

            Employee updated = venueManager.UpdateEmployee(
                id,
                new EmployeeDto(firstName, lastName, dni, fileNumber, salary, job, bonus));

            ConsoleHelper.WriteSuccess($"\nEmployee '{updated.FirstName} {updated.LastName}' updated successfully.");
        });
        ConsoleHelper.Pause();
    }

    private static void DeactivateEmployee(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Deactivate Employee");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEmployees(venueManager.GetActiveEmployees(), "Active Employees");
            string id = ConsoleHelper.ReadRequiredString("Enter employee ID to deactivate");

            venueManager.DeactivateEmployee(id);
            ConsoleHelper.WriteSuccess($"\nEmployee '{id}' deactivated successfully.");
        });
        ConsoleHelper.Pause();
    }

    private static void ReactivateEmployee(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Reactivate Employee");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEmployees(venueManager.GetEmployees(), "All Employees");
            string id = ConsoleHelper.ReadRequiredString("Enter employee ID to reactivate");

            venueManager.ReactivateEmployee(id);
            ConsoleHelper.WriteSuccess($"\nEmployee '{id}' reactivated successfully.");
        });
        ConsoleHelper.Pause();
    }

    // ! Events Handlers
    private static void ListAllEvents(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("All Events");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events"));
        ConsoleHelper.Pause();
    }

    private static void ListEventsByMonth(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Events by Month");
        ConsoleHelper.RunSafely(() =>
        {
            int year = ConsoleHelper.ReadInt("Year", min: 2000, max: 2100, currentValue: DateTime.Today.Year);
            int month = ConsoleHelper.ReadInt("Month (1-12)", min: 1, max: 12);

            IReadOnlyList<Event> events = venueManager.GetEventsByMonth(year, month);
            TablePrinter.PrintEvents(events, venueManager, $"Events in {year}-{month:D2}");
        });
        ConsoleHelper.Pause();
    }

    private static void ViewEventDetails(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Event Details");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string id = ConsoleHelper.ReadRequiredString("Enter event ID");
            Event? ev = venueManager.GetEvent(id);

            if (ev is null)
            {
                ConsoleHelper.WriteError($"No event with ID '{id}' was found.");
                return;
            }

            Console.WriteLine();
            TablePrinter.PrintEventDetails(ev, venueManager);
        });
        ConsoleHelper.Pause();
    }

    private static void BookEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Book a New Event");
        ConsoleHelper.RunSafely(() =>
        {
            IReadOnlyList<EventManager> activeManagers = venueManager.GetActiveManagers();
            if (activeManagers.Count == 0)
            {
                ConsoleHelper.WriteError("There are no active event managers available.");
                return;
            }

            IReadOnlyList<Service> activeServices = venueManager.GetActiveServices();
            if (activeServices.Count == 0)
            {
                ConsoleHelper.WriteError("There are no active services available to contract.");
                return;
            }

            string clientName = ConsoleHelper.ReadRequiredString("Client full name");
            string clientDni = ConsoleHelper.ReadDni("Client DNI");
            DateOnly date = ConsoleHelper.ReadDate("Event date");
            TimeOnly time = ConsoleHelper.ReadTime("Event time");
            string type = ConsoleHelper.ReadRequiredString("Event type (e.g. Wedding, 15th Birthday)");
            decimal deposit = ConsoleHelper.ReadDecimal("Deposit amount", min: 0m);

            Console.WriteLine();
            TablePrinter.PrintManagers(activeManagers, "Available Event Managers");
            string managerId = ConsoleHelper.ReadRequiredString("Assigned manager ID");

            var selectedServices = new List<(string ServiceId, int Quantity)>();
            Console.WriteLine();
            TablePrinter.PrintServices(activeServices, "Available Services");

            do
            {
                string serviceId = ConsoleHelper.ReadRequiredString("Service ID to include");
                int quantity = ConsoleHelper.ReadInt("Quantity", min: 1);
                selectedServices.Add((serviceId, quantity));
            } while (ConsoleHelper.ReadYesNo("Add another service?"));

            var dto = new EventDto(new Client(clientDni, clientName), date, time, type, managerId, deposit);
            Event booked = venueManager.BookEvent(dto, selectedServices);

            ConsoleHelper.WriteSuccess($"\nEvent booked successfully! (ID: {booked.Id}, Total: ${booked.TotalAmount:N2})");
        });
        ConsoleHelper.Pause();
    }

    private static void UpdateEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Update Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string id = ConsoleHelper.ReadRequiredString("Enter event ID to update");
            Event? existing = venueManager.GetEvent(id);

            if (existing is null)
            {
                ConsoleHelper.WriteError($"No event with ID '{id}' was found.");
                return;
            }

            ConsoleHelper.WriteWarning("Press Enter to keep the current value.");
            string clientName = ConsoleHelper.ReadOptionalString("Client full name", existing.Client.FullName);
            string clientDni = ConsoleHelper.ReadDni("Client DNI", existing.Client.Dni);
            DateOnly date = ConsoleHelper.ReadDate("Event date", existing.Date);
            TimeOnly time = ConsoleHelper.ReadTime("Event time", existing.Time);
            string type = ConsoleHelper.ReadOptionalString("Event type", existing.Type);
            decimal deposit = ConsoleHelper.ReadDecimal("Deposit amount", min: 0m, currentValue: existing.Deposit);

            Console.WriteLine();
            TablePrinter.PrintManagers(venueManager.GetActiveManagers(), "Active Event Managers");
            string managerId = ConsoleHelper.ReadOptionalString("Manager ID", existing.ManagerId);

            var dto = new EventDto(new Client(clientDni, clientName), date, time, type, managerId, deposit);
            Event updated = venueManager.UpdateEvent(id, dto);

            ConsoleHelper.WriteSuccess($"\nEvent '{updated.Id}' updated successfully.");
        });
        ConsoleHelper.Pause();
    }

    private static void ConfirmEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Re-confirm Cancelled Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string id = ConsoleHelper.ReadRequiredString("Enter event ID to re-confirm");

            venueManager.MarkEventAsConfirmed(id);
            ConsoleHelper.WriteSuccess($"\nEvent '{id}' marked as Confirmed.");
        });
        ConsoleHelper.Pause();
    }

    private static void CancelEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Cancel Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string id = ConsoleHelper.ReadRequiredString("Enter event ID to cancel");
            DateOnly cancellationDate = ConsoleHelper.ReadDate(
                "Cancellation date",
                DateOnly.FromDateTime(DateTime.Today));

            CancellationSummary summary = venueManager.CancelEvent(id, cancellationDate);

            Console.WriteLine();
            ConsoleHelper.WriteWarning($"Event '{id}' has been cancelled.");
            Console.WriteLine($"Reason:           {summary.Reason}");
            Console.WriteLine($"Deposit Refunded: {(summary.DepositRefunded ? "Yes" : "No")}");
            Console.WriteLine($"Refunded Amount:  ${summary.RefundedAmount:N2}");
            Console.WriteLine($"Amount Due:       ${summary.AmountDue:N2}");
        });
        ConsoleHelper.Pause();
    }

    private static void AddServiceToEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Add Service to Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string eventId = ConsoleHelper.ReadRequiredString("Enter event ID");

            Console.WriteLine();
            TablePrinter.PrintServices(venueManager.GetActiveServices(), "Active Services");
            string serviceId = ConsoleHelper.ReadRequiredString("Enter service ID to add");
            int quantity = ConsoleHelper.ReadInt("Quantity", min: 1);

            venueManager.AddServiceToEvent(eventId, serviceId, quantity);
            ConsoleHelper.WriteSuccess($"\nService '{serviceId}' added to event '{eventId}'.");
        });
        ConsoleHelper.Pause();
    }

    private static void UpdateServiceQuantityInEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Update Service Quantity in Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string eventId = ConsoleHelper.ReadRequiredString("Enter event ID");
            Event? ev = venueManager.GetEvent(eventId);

            if (ev is null)
            {
                ConsoleHelper.WriteError($"No event with ID '{eventId}' was found.");
                return;
            }

            Console.WriteLine();
            TablePrinter.PrintContractedServices(ev.Services);
            string serviceId = ConsoleHelper.ReadRequiredString("Enter service ID to update");
            int newQuantity = ConsoleHelper.ReadInt("New quantity", min: 1);

            venueManager.UpdateServiceQuantityInEvent(eventId, serviceId, newQuantity);
            ConsoleHelper.WriteSuccess($"\nService '{serviceId}' quantity updated to {newQuantity} in event '{eventId}'.");
        });
        ConsoleHelper.Pause();
    }

    private static void RemoveServiceFromEvent(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Remove Service from Event");
        ConsoleHelper.RunSafely(() =>
        {
            TablePrinter.PrintEvents(venueManager.GetEvents(), venueManager, "All Events");
            string eventId = ConsoleHelper.ReadRequiredString("Enter event ID");
            Event? ev = venueManager.GetEvent(eventId);

            if (ev is null)
            {
                ConsoleHelper.WriteError($"No event with ID '{eventId}' was found.");
                return;
            }

            Console.WriteLine();
            TablePrinter.PrintContractedServices(ev.Services);
            string serviceId = ConsoleHelper.ReadRequiredString("Enter service ID to remove");

            venueManager.RemoveServiceFromEvent(eventId, serviceId);
            ConsoleHelper.WriteSuccess($"\nService '{serviceId}' removed from event '{eventId}'.");
        });
        ConsoleHelper.Pause();
    }

    // ! Clients Handlers
    private static void ListClients(VenueManager venueManager)
    {
        ConsoleHelper.WriteHeader("Clients");
        ConsoleHelper.RunSafely(() => TablePrinter.PrintClients(venueManager.GetClients(), "Clients"));
        ConsoleHelper.Pause();
    }
}
