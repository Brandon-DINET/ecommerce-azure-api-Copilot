using EcommerceAzure.Application.Common.Models;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Category
) : IRequest<Result<bool>>;