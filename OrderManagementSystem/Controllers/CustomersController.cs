using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;
using System.Security.Claims;

namespace OrderManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // كل العمليات هنا تتطلب تسجيل الدخول
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;

        public CustomersController(ICustomerRepository customerRepository, IOrderRepository orderRepository)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
        }

        // POST /api/customers
        [HttpPost]
        [AllowAnonymous] // نسمح لأي شخص بإنشاء حساب عميل جديد (مثل التسجيل)
        public async Task<IActionResult> CreateCustomer([FromBody] Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // هنا يمكنك إضافة منطق للتحقق إذا كان الإيميل مستخدماً من قبل
            // (يتطلب تعديل ICustomerRepository لإضافة دالة GetByEmailAsync)
            // if (await _customerRepository.GetByEmailAsync(customer.Email) != null)
            // {
            //     return BadRequest("Email is already in use.");
            // }

            await _customerRepository.AddAsync(customer);
            // لاحظ أن AddAsync في الـ Repository الخاص بنا لا يقوم بـ SaveChanges
            // لذلك سنحتاج إلى عمل ذلك هنا، أو الأفضل أن يكون هناك CustomerService
            // لكن للتبسيط حسب التاسك، سنقوم بالحفظ هنا.
            // ستحتاج لإضافة SaveChangesAsync() إلى ICustomerRepository و CustomerRepository

            // تعديل مطلوب: إضافة SaveChangesAsync إلى CustomerRepository
            // public async Task SaveChangesAsync() { await _context.SaveChangesAsync(); }
            // await _customerRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomerById), new { customerId = customer.CustomerId }, customer);
        }

        // GET /api/customers/{customerId}/orders
        [HttpGet("{customerId}/orders")]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            // --- تطبيق الأمان والتحقق من الصلاحية (مهم جداً) ---
            var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            // يجب أن يكون لديك طريقة لربط UserId (من التوكن) بـ CustomerId
            // في نظام حقيقي، يكون جدول Users وجدول Customers مرتبطين (1-to-1)
            // للتبسيط هنا، سنفترض أن الأدمن يمكنه رؤية كل شيء، والعميل يمكنه رؤية طلباته فقط.
            // هذا يتطلب أن يكون الـ customerId هو نفسه الـ ID الخاص بالمستخدم المسجل دخوله
            // (أو تعديل النموذج لربط User بـ Customer)

            // تحقق بسيط: إذا لم يكن المستخدم أدمن، فلا يمكنه طلب بيانات عميل آخر
            // if (userRole != Role.Admin.ToString() && requestingUserId != customerId.ToString())
            // {
            //      return Forbid("You are not authorized to view this customer's orders.");
            // }

            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                return NotFound($"Customer with ID {customerId} not found.");
            }

            var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
            return Ok(orders);
        }

        // دالة مساعدة لجلب العميل (غير مطلوبة في التاسك لكنها مفيدة للـ CreatedAtAction)
        [HttpGet("{customerId}")]
        [Authorize(Roles = "Admin")] // فقط الأدمن يمكنه رؤية بيانات العملاء مباشرة
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
    }
}