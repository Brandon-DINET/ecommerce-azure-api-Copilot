using EcommerceAzure.Application.Common.Models;
using MediatR;

namespace EcommerceAzure.Application.Products.Queries.GetProducts;

public record GetProductsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Category = null
) : IRequest<PaginatedResult<ProductDto>>;

// DTO — lo que exponemos hacia afuera (nunca la entidad directamente)
public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category,
    bool IsActive,
    DateTime CreatedAt
);