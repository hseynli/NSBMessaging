using Contracts.Events;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace OrderProcessor;

internal class OrderCreatedHandler(ILogger<OrderCreatedHandler> log) : IHandleMessages<OrderCreated>
{
    public async Task Handle(OrderCreated message, IMessageHandlerContext context)
    {
        log.LogInformation("I log from OrderCreatedHandler");
        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions() { WriteIndented = true });
        Console.WriteLine(json);
        await Task.CompletedTask;
    }
}
