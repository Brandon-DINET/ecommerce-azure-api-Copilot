using EcommerceAzure.Application.Common.Models;
using MediatR;

namespace EcommerceAzure.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest<Result<bool>>;