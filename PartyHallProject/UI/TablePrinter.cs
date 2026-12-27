using BetterConsoles.Tables;
using BetterConsoles.Tables.Configuration;
using PartyHallProject.Domain.Entities;
using PartyHallProject.Domain.Enums;

namespace PartyHallProject.UI;

public static class TablePrinter
{
    public static void PrintServices(IReadOnlyList<Service> services, string title = "Services")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({services.Count}) ---");
        if (services.Count == 0)
        {
            ConsoleHelper.WriteWarning("No services found.");
            return;
        }

        Table table = new("ID", "Name", "Description", "Unit Price", "Status");
        foreach (Service service in services)
        {
            table.AddRow(
                service.Id,
                service.Name,
                service.Description,
                $"${service.UnitPrice:N2}",
                service.IsActive ? "Active" : "Inactive"
            );
        }

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }

    public static void PrintEmployees(IReadOnlyList<Employee> employees, string title = "Employees")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({employees.Count}) ---");
        if (employees.Count == 0)
        {
            ConsoleHelper.WriteWarning("No employees found.");
            return;
        }

        Table table = new("ID", "File #", "Name", "DNI", "Job", "Role", "Base Salary", "Bonus", "Total Salary", "Status");
        foreach (Employee emp in employees)
        {
            bool isManager = emp is EventManager;
            string bonus = emp is EventManager manager ? $"${manager.SalaryBonus:N2}" : "-";
            table.AddRow(
                emp.Id,
                emp.FileNumber,
                $"{emp.LastName}, {emp.FirstName}",
                emp.Dni,
                emp.Job,
                isManager ? "Manager" : "Employee",
                $"${emp.Salary:N2}",
                bonus,
                $"${emp.GetTotalSalary():N2}",
                emp.IsActive ? "Active" : "Inactive"
            );
        }

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }

    public static void PrintManagers(IReadOnlyList<EventManager> managers, string title = "Event Managers")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({managers.Count}) ---");
        if (managers.Count == 0)
        {
            ConsoleHelper.WriteWarning("No event managers found.");
            return;
        }

        Table table = new("ID", "File #", "Name", "DNI", "Job", "Base Salary", "Bonus", "Total Salary", "Status");
        foreach (EventManager manager in managers)
        {
            table.AddRow(
                manager.Id,
                manager.FileNumber,
                $"{manager.LastName}, {manager.FirstName}",
                manager.Dni,
                manager.Job,
                $"${manager.Salary:N2}",
                $"${manager.SalaryBonus:N2}",
                $"${manager.GetTotalSalary():N2}",
                manager.IsActive ? "Active" : "Inactive"
            );
        }

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }

    public static void PrintEvents(IReadOnlyList<Event> events, VenueManager venueManager, string title = "Events")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({events.Count}) ---");
        if (events.Count == 0)
        {
            ConsoleHelper.WriteWarning("No events found.");
            return;
        }

        Table table = new("ID", "Date", "Time", "Type", "Client", "Manager", "Services", "Deposit", "Total", "Status");
        foreach (Event ev in events)
        {
            Employee? manager = venueManager.GetEmployee(ev.ManagerId);
            string managerName = manager is not null
                ? $"{manager.FirstName} {manager.LastName}"
                : ev.ManagerId;

            table.AddRow(
                ev.Id,
                ev.Date.ToString("yyyy-MM-dd"),
                ev.Time.ToString("HH:mm"),
                ev.Type,
                $"{ev.Client.FullName} ({ev.Client.Dni})",
                managerName,
                ev.Services.Count,
                $"${ev.Deposit:N2}",
                $"${ev.TotalAmount:N2}",
                ev.Status.ToString()
            );
        }

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }

    public static void PrintEventDetails(Event ev, VenueManager venueManager)
    {
        Employee? manager = venueManager.GetEmployee(ev.ManagerId);
        string managerLabel = manager is not null
            ? $"{manager.FirstName} {manager.LastName} (ID: {manager.Id})"
            : ev.ManagerId;

        ConsoleHelper.WriteInfo($"Event ID: {ev.Id}");
        Console.WriteLine($"Client:   {ev.Client.FullName} (DNI: {ev.Client.Dni})");
        Console.WriteLine($"Date:     {ev.Date:yyyy-MM-dd} at {ev.Time:HH:mm}");
        Console.WriteLine($"Type:     {ev.Type}");
        Console.WriteLine($"Manager:  {managerLabel}");

        Console.ForegroundColor = ev.Status == EventStatus.Confirmed ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"Status:   {ev.Status}");
        Console.ResetColor();

        Console.WriteLine($"Deposit:  ${ev.Deposit:N2}");
        Console.WriteLine($"Total:    ${ev.TotalAmount:N2}");
        Console.WriteLine($"Balance:  ${Math.Max(0m, ev.TotalAmount - ev.Deposit):N2}");
        Console.WriteLine();

        PrintContractedServices(ev.Services);
    }

    public static void PrintContractedServices(IReadOnlyList<ContractedService> services, string title = "Contracted Services")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({services.Count}) ---");
        if (services.Count == 0)
        {
            ConsoleHelper.WriteWarning("No services contracted for this event.");
            return;
        }

        Table table = new("Service ID", "Name", "Unit Price", "Quantity", "Subtotal");
        foreach (ContractedService service in services)
        {
            table.AddRow(
                service.ServiceId,
                service.Name,
                $"${service.UnitPrice:N2}",
                service.Quantity,
                $"${service.SubTotal:N2}"
            );
        }

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }

    public static void PrintClients(IReadOnlyList<Client> clients, string title = "Clients")
    {
        ConsoleHelper.WriteInfo($"--- {title} ({clients.Count}) ---");
        if (clients.Count == 0)
        {
            ConsoleHelper.WriteWarning("No clients found.");
            return;
        }

        Table table = new("DNI", "Full Name");
        foreach (Client client in clients)
            table.AddRow(client.Dni, client.FullName);

        table.Config = TableConfig.MySqlSimple();
        Console.WriteLine(table.ToString());
    }
}
