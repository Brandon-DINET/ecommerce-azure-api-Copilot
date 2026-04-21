using EcommerceAzure.Application.Common.Models;
using EcommerceAzure.Domain.Entities;
using EcommerceAzure.Domain.Exceptions;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result<bool>>
{
    private readonly IProductRepository _repository;

    public UpdateProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        product.Update(request.Name, request.Description, request.Price, request.Category);

        await _repository.UpdateAsync(product, cancellationToken);

        return Result<bool>.Success(true);
    }
}