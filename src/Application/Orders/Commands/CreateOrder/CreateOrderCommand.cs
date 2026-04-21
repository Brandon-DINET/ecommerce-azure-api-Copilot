using EcommerceAzure.Application.Common.Models;
using MediatR;

namespace EcommerceAzure.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid UserId,
    List<OrderItemRequest> Items
) : IRequest<Result<Guid>>;

public record OrderItemRequest(Guid ProductId, int Quantity);