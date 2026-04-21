using EcommerceAzure.Domain.Interfaces;
using MediatR;
using EcommerceAzure.Application.Orders.Queries.GetOrdersByUser;

namespace EcommerceAzure.Application.Orders.Queries.GetOrdersByUser;

public class GetOrdersByUserIdHandler : IRequestHandler<GetOrdersByUserIdQuery, IEnumerable<OrderSummaryDto>>
{
    private readonly IOrderRepository _repository;

    public GetOrdersByUserIdHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<OrderSummaryDto>> Handle(
        GetOrdersByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _repository.GetByUserIdAsync(request.UserId, cancellationToken);

        return orders.Select(order => new OrderSummaryDto(
            order.Id,
            order.UserId,
            order.Status.ToString(),
            order.Total,
            order.CreatedAt,
            order.Items.Select(item => new OrderItemDto(
                item.ProductId,
                item.UnitPrice,
                item.Quantity,
                item.Subtotal
            )).ToList()
        ));
    }
}