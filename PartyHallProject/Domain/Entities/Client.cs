namespace PartyHallProject.Domain.Entities;

public record Client
{
    public string Dni { get; }
    public string FullName { get; }

    public Client(string dni, string fullName)
    {
        string trimmedDni = (dni ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmedDni) || trimmedDni.Length > 8 || !trimmedDni.All(char.IsDigit))
            throw new ArgumentException("Client DNI must be a numeric value of up to 8 digits.", nameof(dni));

        string trimmedName = (fullName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmedName))
            throw new ArgumentException("Client full name cannot be empty.", nameof(fullName));

        Dni = trimmedDni;
        FullName = trimmedName;
    }
}