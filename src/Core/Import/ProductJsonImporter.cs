using System.Text.Json;
using Core.Dto;

namespace Core.Import;

public static class ProductJsonImporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static ImportResult<ProductDto> Load(string path)
    {
        var items = new List<ProductDto>();
        var errors = new List<string>();

        try
        {
            string json = File.ReadAllText(path);
            List<ProductDto> parsed = JsonSerializer.Deserialize<List<ProductDto>>(json, Options) ?? [];

            for (int i = 0; i < parsed.Count; i++)
            {
                ProductDto item = parsed[i];
                int index = i + 1;

                if (string.IsNullOrWhiteSpace(item.Sku) || string.IsNullOrWhiteSpace(item.Name))
                {
                    errors.Add($"елемент {index}: SKU або назва порожні");
                }
                else if (item.Quantity < 0)
                {
                    errors.Add($"елемент {index}: кількість '{item.Quantity}' не є невід'ємною");
                }
                else
                {
                    items.Add(item);
                }
            }
        }
        catch (JsonException ex)
        {
            errors.Add($"Помилка структури JSON: {ex.Message}");
        }

        return new ImportResult<ProductDto>(items, errors);
    }
}
