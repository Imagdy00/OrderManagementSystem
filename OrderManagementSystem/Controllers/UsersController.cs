using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.DTOs;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // المسار سيكون /api/users
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // POST /api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            // التحقق من صحة البيانات المدخلة (مثل [Required])
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.RegisterUserAsync(registerDto);

            if (!result)
            {
                // إذا أرجع false، فهذا يعني أن اسم المستخدم موجود بالفعل
                return BadRequest("Username already exists.");
            }

            // عند النجاح، نرجع 201 Created أو 200 OK مع رسالة نجاح
            return StatusCode(201, new { Message = "User registered successfully." });
        }

        // POST /api/users/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = await _userService.LoginUserAsync(loginDto);

            if (token == null)
            {
                // إذا رجع null، فهذا يعني أن بيانات الدخول غير صحيحة
                return Unauthorized("Invalid username or password.");
            }

            // عند النجاح، نرجع التوكن للمستخدم
            return Ok(new { Token = token });
        }
    }
}