using Ordering.Domain.Entities;

namespace Contracts.Events;

public class OrderReceived : IEvent
{
    public Guid OrderId { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public OrderStatus Status { get; init; }
    public decimal TotalAmount { get; init; }
    public string? Notes { get; init; }
    public Guid CustomerId { get; init; }
}