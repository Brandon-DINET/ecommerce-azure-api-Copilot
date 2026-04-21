using EcommerceAzure.Application.Common.Models;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.CreateProduct;

// El Command define QUÉ datos necesita la operación
public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category
) : IRequest<Result<Guid>>;