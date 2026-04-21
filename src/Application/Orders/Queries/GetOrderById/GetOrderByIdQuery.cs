using MediatR;

namespace EcommerceAzure.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDetailDto?>;

public record OrderDetailDto(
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