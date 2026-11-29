namespace Core.Domain;

public sealed record DomainImportResult(
    IReadOnlyList<Product> Items,
    IReadOnlyList<string> Errors);
