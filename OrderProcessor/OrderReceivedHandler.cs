using Contracts.Events;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace OrderProcessor;

internal class OrderReceivedHandler(ILogger<OrderReceivedHandler> log) : IHandleMessages<OrderReceived>
{
    public async Task Handle(OrderReceived message, IMessageHandlerContext context)
    {
        log.LogInformation("I log from OrderReceivedHandler");
        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions() { WriteIndented = true });
        Console.WriteLine(json);
        await Task.CompletedTask;
    }
}