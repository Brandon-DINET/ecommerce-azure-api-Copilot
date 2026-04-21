using EcommerceAzure.Application.Common.Models;
using EcommerceAzure.Domain.Entities;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IProductRepository _repository;

    public CreateProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Guid>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.Category
        );

        await _repository.AddAsync(product, cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}