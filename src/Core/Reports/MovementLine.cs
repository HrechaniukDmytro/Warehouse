namespace Core.Reports;

public sealed record MovementLine(
    string Sku,
    string ProductName,
    string MovementId,
    string TypeName,
    int Amount,
    DateTimeOffset At);

public sealed record ProductMovementsSummary(
    string Sku,
    string ProductName,
    int TotalMovements,
    int TotalAmount);
