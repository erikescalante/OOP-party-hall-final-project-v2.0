namespace PartyHallProject.Domain.Entities;

public record CancellationSummary(
    bool DepositRefunded, 
    decimal RefundedAmount, 
    decimal AmountDue, 
    string Reason
    );