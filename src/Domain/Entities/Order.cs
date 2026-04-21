using EcommerceAzure.Domain.Common;
using EcommerceAzure.Domain.Enums;
using EcommerceAzure.Domain.Exceptions;

namespace EcommerceAzure.Domain.Entities;

public class Order : BaseEntity
{
    private readonly List<OrderItem> _items = new();

    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public decimal Total { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public static Order Create(Guid userId, List<(Product product, int quantity)> items)
    {
        if (!items.Any())
            throw new DomainException("La orden debe tener al menos un producto");

        var order = new Order { UserId = userId };

        foreach (var (product, quantity) in items)
        {
            product.ReduceStock(quantity); // valida y reduce stock
            order._items.Add(OrderItem.Create(order.Id, product.Id, product.Price, quantity));
        }

        order.Total = order._items.Sum(i => i.Subtotal);
        return order;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            throw new DomainException("No se puede cancelar una orden ya enviada o entregada");

        Status = OrderStatus.Cancelled;
        SetUpdatedAt();
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Solo se pueden confirmar órdenes pendientes");

        Status = OrderStatus.Confirmed;
        SetUpdatedAt();
    }
}