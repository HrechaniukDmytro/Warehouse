namespace Core.Domain;

public sealed class StorageLocation
{
    private readonly List<Product> _storedProducts = [];

    public string Code { get; }
    public string Zone { get; }
    public int Capacity { get; }

    public IReadOnlyList<Product> StoredProducts => _storedProducts.AsReadOnly();
    public int CurrentStoredQuantity => _storedProducts.Sum(p => p.Quantity);

    private StorageLocation(string code, string zone, int capacity)
    {
        Code = code;
        Zone = zone;
        Capacity = capacity;
    }

    public static StorageLocation Create(string code, string zone, int capacity)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Код локації обов'язковий", nameof(code));
        if (string.IsNullOrWhiteSpace(zone))
            throw new ArgumentException("Зона обов'язкова", nameof(zone));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Місткість локації має бути більшою за нуль");

        return new StorageLocation(code.Trim(), zone.Trim(), capacity);
    }

    public void PlaceProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (CurrentStoredQuantity + product.Quantity > Capacity)
        {
            throw new InvalidOperationException(
                $"Локація '{Code}' переповнена: місткість {Capacity}, поточне навантаження {CurrentStoredQuantity}, спроба додати {product.Quantity}");
        }

        _storedProducts.Add(product);
    }
}
