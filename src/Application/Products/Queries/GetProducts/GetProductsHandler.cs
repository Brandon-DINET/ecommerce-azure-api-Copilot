using EcommerceAzure.Application.Common.Models;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Products.Queries.GetProducts;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, PaginatedResult<ProductDto>>
{
    private readonly IProductRepository _repository;

    public GetProductsHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedResult<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var (items, total) = await _repository.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Category,
            cancellationToken
        );

        var dtos = items.Select(p => new ProductDto(
            p.Id, p.Name, p.Description,
            p.Price, p.Stock, p.Category,
            p.IsActive, p.CreatedAt
        ));

        return new PaginatedResult<ProductDto>
        {
            Items    = dtos,
            Total    = total,
            Page     = request.Page,
            PageSize = request.PageSize
        };
    }
}