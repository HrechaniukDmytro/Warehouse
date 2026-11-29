namespace Core.Reports;

public enum MovementType { Arrival, Issue }

public sealed record StockMovement(
    string MovementId,
    string ProductId,
    MovementType Type,
    int Amount,
    DateTimeOffset At);
