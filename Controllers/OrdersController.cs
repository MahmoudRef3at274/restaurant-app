using Microsoft.AspNetCore.Mvc;
using restaurant_app.Models;

namespace restaurant_app.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new List<Order>();
        private static int _nextId = 1;

        [HttpPost]
        public ActionResult<Order> CreateOrder(Order order)
        {
            order.Id = _nextId++;
            _orders.Add(order);
            return CreatedAtAction(nameof(CreateOrder), new { id = order.Id }, order);
        }
    }
}
