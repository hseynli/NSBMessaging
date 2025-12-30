using AutoMapper;
using Ordering.Data;
using Ordering.Domain.Entities;

namespace Ordering.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync()
        {
            return await _orderRepository.GetOrdersAsync();
        }

        public async Task<Order> GetOrderAsync(Guid id)
        {
            return await _orderRepository.GetOrderAsync(id);
        }


        public async Task<Order> AddOrderAsync(Order order)
        {
            return await _orderRepository.AddOrderAsync(order);

        }

        public async Task<int> UpdateOrderAsync(Order order)
        {
            return await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task DeleteOrderAsync(Guid id)
        {
            await _orderRepository.DeleteOrderAsync(id);
        }

        public async Task<bool> OrderExistsAsync(Guid id)
        {
            return await _orderRepository.OrderExistsAsync(id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _orderRepository.SaveChangesAsync();
        }


    }
}
