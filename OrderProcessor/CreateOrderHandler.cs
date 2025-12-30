using Contracts.Commands;
using Contracts.Events;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Entities;
using System.Text.Json;

namespace OrderProcessor;

public class CreateOrderHandler(ILogger<CreateOrderHandler> log) : IHandleMessages<CreateOrder>
{
    public async Task Handle(CreateOrder message, IMessageHandlerContext context)
    {
        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);

        var order = new Order();

        await context.Publish(new OrderReceived
        {
            OrderId = message.Id,
            CreatedAt = DateTime.UtcNow
        });

        await context.Publish(new OrderCreated
        {
            CustomerId = order.CustomerId,
            CreatedAt = DateTime.UtcNow,
            Currency = "USD",
            OrderId = message.Id,
            TotalAmount = order.Total
        });

        await Task.CompletedTask;
    }
}
