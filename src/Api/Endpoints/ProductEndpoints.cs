using System.Security.Cryptography;
using Api.Contracts;
using Api.Filters;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProducts(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        // GET /api/products?page=1&pageSize=20&search=цемент&sortBy=sku
        group.MapGet("/", (
            ICatalogStore store,
            int page = 1,
            int pageSize = 20,
            string? search = null,
            string? sortBy = "sku") =>
        {
            IEnumerable<Product> query = store.List();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = sortBy?.ToLowerInvariant() switch
            {
                "name" => query.OrderBy(p => p.Name),
                "quantity" => query.OrderBy(p => p.Quantity),
                "quantity_desc" => query.OrderByDescending(p => p.Quantity),
                _ => query.OrderBy(p => p.Sku)
            };

            var filteredList = query.ToList();
            var total = filteredList.Count;
            var pagedItems = filteredList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => p.ToDto())
                .ToList();

            return TypedResults.Ok(new PagedResult<ProductDto>(pagedItems, total));
        });

        // GET /api/products/{id}
        group.MapGet("/{id}", Results<Ok<ProductDto>, ProblemHttpResult>
            (string id, ICatalogStore store) =>
        {
            if (store.GetById(id) is not { } found)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Id {id}");
            }

            return TypedResults.Ok(found.ToDto());
        });

        // POST /api/products
        group.MapPost("/", Results<Created<ProductDto>, ValidationProblem>
            (SaveProductRequest request, ICatalogStore store) =>
        {
            if (store.List().Any(p => p.Sku.Equals(request.Sku, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DomainException($"Товар з артикулом '{request.Sku}' вже існує на складі!");
            }

            var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
            var created = Product.Create(id, request.Sku, request.Name, request.Unit, request.Quantity);
            store.Add(created);

            return TypedResults.Created($"/api/products/{created.Id}", created.ToDto());
        }).AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

        // PUT /api/products/{id}
        group.MapPut("/{id}", Results<Ok<ProductDto>, ProblemHttpResult, ValidationProblem>
            (string id, SaveProductRequest request, ICatalogStore store) =>
        {
            if (store.GetById(id) is null)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Id {id}");
            }

            var replacement = Product.Create(id, request.Sku, request.Name, request.Unit, request.Quantity);
            store.Update(replacement);

            return TypedResults.Ok(replacement.ToDto());
        }).AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

        // DELETE /api/products/{id}
        group.MapDelete("/{id}", Results<NoContent, ProblemHttpResult>
            (string id, ICatalogStore store) =>
        {
            if (!store.Remove(id))
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Id {id}");
            }

            return TypedResults.NoContent();
        });
    }
}
