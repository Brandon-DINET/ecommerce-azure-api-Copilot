using MediatR;
using EcommerceAzure.Application.Products.Queries.GetProducts;

namespace EcommerceAzure.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;