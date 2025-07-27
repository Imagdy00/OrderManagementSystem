using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;
using OrderManagementSystem.Services;
using System; // مهمة لـ Exception
using System.Security.Claims;
using System.Threading.Tasks;

namespace OrderManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // كل العمليات هنا تتطلب تسجيل الدخول
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IOrderRepository _orderRepository;
        private readonly IEmailService _emailService; // <-- 1. تم إضافة حقل الخدمة

        // 2. تم تحديث الـ Constructor ليقبل IEmailService
        public OrdersController(
            IOrderService orderService,
            IOrderRepository orderRepository,
            IEmailService emailService)
        {
            _orderService = orderService;
            _orderRepository = orderRepository;
            _emailService = emailService; // 3. تم تعيين الخدمة
        }

        // POST /api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest orderRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdOrder = await _orderService.CreateOrderAsync(orderRequest);
                return CreatedAtAction(nameof(GetOrderById), new { orderId = createdOrder.OrderId }, createdOrder);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/orders/{orderId}
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
            {
                return NotFound($"Order with ID {orderId} not found.");
            }

            // يمكنك إضافة منطق الصلاحيات هنا إذا أردت

            return Ok(order);
        }

        // GET /api/orders
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllAsync();
            return Ok(orders);
        }

        // PUT /api/orders/{orderId}/status
        [HttpPut("{orderId}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateStatusDto statusDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // نستخدم GetByIdAsync الذي يجلب معه تفاصيل العميل
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                return NotFound($"Order with ID {orderId} not found.");
            }

            // التحقق من أن بيانات العميل موجودة قبل إرسال الإيميل
            if (order.Customer == null)
            {
                return BadRequest("Customer details not found for this order, cannot send email.");
            }

            order.Status = statusDto.Status;
            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            // 4. !! هنا نستدعي خدمة الإيميلات !!
            await _emailService.SendOrderStatusUpdateEmailAsync(order.Customer.Email, order.OrderId, order.Status);

            return NoContent();
        }
    }
}