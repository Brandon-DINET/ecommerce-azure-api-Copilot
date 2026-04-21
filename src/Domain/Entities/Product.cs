using EcommerceAzure.Domain.Common;
using EcommerceAzure.Domain.Exceptions;

namespace EcommerceAzure.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string Category { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    // EF Core necesita constructor sin parámetros
    private Product() { }

    // Factory method — la única forma de crear un producto válido
    public static Product Create(string name, string description, decimal price, int stock, string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es requerido");

        if (price <= 0)
            throw new DomainException("El precio debe ser mayor a cero");

        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo");

        return new Product
        {
            Name        = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price       = price,
            Stock       = stock,
            Category    = category.Trim()
        };
    }

    public void Update(string name, string description, decimal price, string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es requerido");

        if (price <= 0)
            throw new DomainException("El precio debe ser mayor a cero");

        Name        = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price       = price;
        Category    = category.Trim();

        SetUpdatedAt();
    }

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero");

        if (Stock < quantity)
            throw new DomainException($"Stock insuficiente. Disponible: {Stock}, solicitado: {quantity}");

        Stock -= quantity;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }
}