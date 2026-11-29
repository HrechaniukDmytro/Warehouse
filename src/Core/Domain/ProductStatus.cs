namespace Core.Domain;

public enum ProductStatus
{
    InStock,
    Reserved,
    Dispatched,
    WrittenOff
}

public static class ProductStatusExtensions
{
    public static bool CanTransitionTo(this ProductStatus current, ProductStatus target)
    {
        return (current, target) switch
        {
            (ProductStatus.InStock, ProductStatus.Reserved) => true,
            (ProductStatus.InStock, ProductStatus.WrittenOff) => true,
            (ProductStatus.Reserved, ProductStatus.Dispatched) => true,
            (ProductStatus.Reserved, ProductStatus.InStock) => true,
            _ => false
        };
    }
}
