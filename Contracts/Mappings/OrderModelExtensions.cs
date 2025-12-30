using Contracts.Models;
using Ordering.Domain.Entities;

namespace Contracts.Mappings;

public static class CreateOrderRequestExtensions
{
    public static Customer ToCustomer(this OrderModel model)
    {
        return new Customer
        {
            Id = Guid.NewGuid(),
            Name = model.CustomerName,
            Phone = model.Phone,
            Email = model.Email
        };
    }

    public static Order ToOrder(this OrderModel model)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            Customer = model.ToCustomer(),
            DeliveryInstructions = model.DeliveryInstructions,
            OrderItems = model.OrderItems.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }
}