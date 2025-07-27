using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrderManagementSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<bool> RegisterUserAsync(RegisterDto registerDto)
        {
            // 1. التحقق مما إذا كان اسم المستخدم موجوداً بالفعل
            var existingUser = await _userRepository.GetByUsernameAsync(registerDto.Username);
            if (existingUser != null)
            {
                return false; // اسم المستخدم موجود بالفعل
            }

            // 2. تشفير كلمة المرور (Hashing)
            // BCrypt هو مكتبة شائعة وقوية جداً لهذا الغرض.
            // أولاً، يجب تثبيت الحزمة: Install-Package BCrypt.Net-Next
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // 3. إنشاء كائن المستخدم الجديد
            var user = new User
            {
                Username = registerDto.Username,
                PasswordHash = passwordHash,
                Role = registerDto.Role
            };

            // 4. إضافة المستخدم إلى قاعدة البيانات
            await _userRepository.AddAsync(user);

            return true;
        }

        public async Task<string> LoginUserAsync(LoginDto loginDto)
        {
            // 1. البحث عن المستخدم بالاسم
            var user = await _userRepository.GetByUsernameAsync(loginDto.Username);
            if (user == null)
            {
                return null; // المستخدم غير موجود
            }

            // 2. التحقق من صحة كلمة المرور
            // نقارن كلمة المرور المدخلة مع الـ Hash المخزن في قاعدة البيانات
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return null; // كلمة المرور غير صحيحة
            }

            // 3. إذا كانت البيانات صحيحة، نقوم بإنشاء التوكن
            return CreateJwtToken(user);
        }

        private string CreateJwtToken(User user)
        {
            // 1. تعريف الـ Claims (المعلومات التي سنضعها في التوكن)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            // 2. جلب المفتاح السري من appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            // 3. إنشاء بيانات التوقيع (Signing Credentials)
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. إنشاء التوكن
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1), // صلاحية التوكن (ساعة واحدة)
                signingCredentials: creds
            );

            // 5. كتابة التوكن كسلسلة نصية وإرجاعه
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}