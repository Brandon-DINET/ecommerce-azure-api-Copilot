using EcommerceAzure.Application.Products.Queries.GetProducts;
using EcommerceAzure.Domain.Entities;
using EcommerceAzure.Domain.Exceptions;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Products.Queries.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.Category,
            product.IsActive, product.CreatedAt
        );
    }
}