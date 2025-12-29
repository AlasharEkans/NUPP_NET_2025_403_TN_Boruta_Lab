using lab3.Infrastructure;
using lab3.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Library.REST.Controllers

{
    namespace Library.REST.Controllers
    {
        [ApiController]
        [Route("api/account")]
        public class AccountController : ControllerBase
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly RoleManager<IdentityRole> _roleManager;
            private readonly Lab3Context _context;

            public AccountController(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager,
                Lab3Context context)
            {
                _userManager = userManager;
                _roleManager = roleManager;
                _context = context;
            }

            // ЗАЛИШАЄМО ТІЛЬКИ ЦЕЙ ОДИН МЕТОД РЕЄСТРАЦІЇ
            [HttpPost("register")]
            public async Task<IActionResult> Register([FromBody] UserRegistrationDto dto)
            {

                var user = new ApplicationUser
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    FullName = dto.FullName
                };

                var result = await _userManager.CreateAsync(user, dto.Password);

                if (!result.Succeeded)
                    return BadRequest(result.Errors);

                // 2. Призначення ролі (Admin, Librarian або Reader)
                if (await _roleManager.RoleExistsAsync(dto.Role))
                {
                    await _userManager.AddToRoleAsync(user, dto.Role);
                }


                if (dto.Role == "Reader")
                {
                    var member = new MemberModel
                    {
                        Name = dto.FullName,
                        Age = dto.Age,
                        MembershipNumber = "MEM-" + Guid.NewGuid().ToString().Substring(0, 8),
                        JoinedDate = DateTime.Now,
                        ApplicationUserId = user.Id // Зв'язок із Identity Id
                    };

                    _context.Members.Add(member);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { Message = "User registered successfully and linked to profile." });
            }
        }

        // DTO модель для реєстрації (має бути одна в цьому файлі або в папці Models)
        public class UserRegistrationDto
        {
            [Required] public string Email { get; set; } = null!;
            [Required] public string Password { get; set; } = null!;
            [Required] public string FullName { get; set; } = null!;
            [Required] public int Age { get; set; }
            [Required] public string Role { get; set; } = "Reader";
        }
    }
}