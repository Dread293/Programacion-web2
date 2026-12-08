using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica01.Data;
using Practica01.Dto;
using Practica01.Enums;
using Practica01.Services;

namespace Practica01.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] AuthRequestDto ard)
        {
            if (ard is null || string.IsNullOrWhiteSpace(ard.email) || string.IsNullOrWhiteSpace(ard.password))
            {
                return BadRequest(new { message = "Debe enviar email y password." });
            }

            var emailBuscado = ard.email.Trim().ToLower();

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.DeletedAt == null &&
                    u.Email != null &&
                    u.Email.ToLower() == emailBuscado);

            if (user is null || user.Password != ard.password)
            {
                return Unauthorized(new { message = "Credenciales incorrectas." });
            }


            var token = _jwtService.GenerateToken(
                user.Id.ToString(),
                user.Email!,
                "User"
            );

            return Ok(new AuthResponseDto(token));
        }
    }
}