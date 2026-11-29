using System.Net;
using System.Net.Http.Json;
using Api.Contracts;
using Core.Dto;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public class ProductApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_CreatesProduct_And_GetByLocation_Returns200()
    {
        // 1. Arrange: готуємо запит на створення
        var uniqueSku = $"TEST-{Guid.NewGuid().ToString()[..8]}";
        var request = new SaveProductRequest(uniqueSku, "Тестовий Товар", "шт", 15);

        // 2. Act: робимо POST на /api/products
        var postResponse = await _client.PostAsJsonAsync("/api/products", request);

        // Assert: перевіряємо статус 201 Created та заголовок Location
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var location = postResponse.Headers.Location;
        Assert.NotNull(location);

        // 3. Act: виконуємо GET за заголовок Location, який повернув POST
        var getResponse = await _client.GetAsync(location);

        // Assert: перевіряємо, що отримуємо 200 OK та коректні дані
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var product = await getResponse.Content.ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.Equal(uniqueSku, product.Sku, ignoreCase: true);
        Assert.Equal("Тестовий Товар", product.Name);
    }
}
