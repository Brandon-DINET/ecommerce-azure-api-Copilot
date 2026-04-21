using MediatR;

namespace EcommerceAzure.Application.Orders.Queries.GetOrdersByUser;

public record GetOrdersByUserIdQuery(Guid UserId) : IRequest<IEnumerable<OrderSummaryDto>>;

public record OrderSummaryDto(
    Guid Id,
    Guid UserId,
    string Status,
    decimal Total,
    DateTime CreatedAt,
    List<OrderItemDto> Items
);

public record OrderItemDto(
    Guid ProductId,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal
);