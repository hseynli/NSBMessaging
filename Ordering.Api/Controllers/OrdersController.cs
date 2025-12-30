using Contracts.Commands;
using Contracts.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ordering.Domain.Entities;

namespace Ordering.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMessageSession _messageSession;

        public OrdersController(IMessageSession messageSession)
        {
            _messageSession = messageSession;
        }


        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(OrderModel model)
        {
            await _messageSession.Send(new CreateOrder () 
            { 
                Id = model.Id,
                Status = model.Status,
                DeliveryInstructions = model.DeliveryInstructions,
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Email = model.Email,
                OrderItems = model.OrderItems
            });

            return Accepted();
        }
    }
}