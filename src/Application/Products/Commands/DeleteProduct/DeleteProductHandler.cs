using EcommerceAzure.Application.Common.Models;
using EcommerceAzure.Domain.Entities;
using EcommerceAzure.Domain.Exceptions;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.DeleteProduct;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
{
    private readonly IProductRepository _repository;

    public DeleteProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        product.Deactivate(); // soft delete
        await _repository.DeleteAsync(product, cancellationToken);

        return Result<bool>.Success(true);
    }
}