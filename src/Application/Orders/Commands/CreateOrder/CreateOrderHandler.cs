using EcommerceAzure.Application.Common.Models;
using EcommerceAzure.Domain.Entities;
using EcommerceAzure.Domain.Exceptions;
using EcommerceAzure.Domain.Interfaces;
using MediatR;

namespace EcommerceAzure.Application.Orders.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<Result<Guid>> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        // Cargar todos los productos de una vez (evita N+1 queries)
        var productItems = new List<(Product product, int quantity)>();

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            productItems.Add((product, item.Quantity));
        }

        // Create en el dominio valida las reglas de negocio
        var order = Order.Create(request.UserId, productItems);

        await _orderRepository.AddAsync(order, cancellationToken);

        // Actualizar stock de cada producto
        foreach (var (product, _) in productItems)
            await _productRepository.UpdateAsync(product, cancellationToken);

        return Result<Guid>.Success(order.Id);
    }
}