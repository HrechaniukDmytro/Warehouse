using System.Runtime.CompilerServices;
using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

public sealed class JsonCatalogImporter : ICatalogImporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<Product>> LoadAsync(string path, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл не знайдено: {path}", path);

        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);

        List<ProductDto>? dtos;
        try
        {
            dtos = await JsonSerializer.DeserializeAsync<List<ProductDto>>(stream, Options, cancellationToken: ct);
        }
        catch (JsonException ex)
        {
            throw new DomainException($"Файл {Path.GetFileName(path)} має некоректний формат JSON.", ex);
        }

        if (dtos is null || dtos.Count == 0)
            throw new DomainException($"Файл {Path.GetFileName(path)} не містить списку.");

        var result = new List<Product>(dtos.Count);
        for (var i = 0; i < dtos.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                result.Add(Product.FromDto(dtos[i]));
            }
            catch (ArgumentException ex)
            {
                throw new DomainException($"Запис {i + 1}: {ex.Message}", ex);
            }
        }

        return result;
    }

    public async IAsyncEnumerable<Product> ReadAsync(
        string path,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл не знайдено: {path}", path);

        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);

        IAsyncEnumerable<ProductDto?> dtos;

        try
        {
            dtos = JsonSerializer.DeserializeAsyncEnumerable<ProductDto>(stream, Options, cancellationToken: ct);
        }
        catch (JsonException ex)
        {
            throw new DomainException($"Файл {Path.GetFileName(path)} має некоректний формат JSON.", ex);
        }

        int index = 0;
        await foreach (var dto in dtos.WithCancellation(ct))
        {
            index++;
            if (dto is null) continue;

            Product product;
            try
            {
                product = Product.FromDto(dto);
            }
            catch (ArgumentException ex)
            {
                throw new DomainException($"Запис {index}: {ex.Message}", ex);
            }

            yield return product;
        }
    }
}
