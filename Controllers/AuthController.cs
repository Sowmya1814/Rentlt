
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentIt.Models;
using RentIt.Services;
using System.ComponentModel.DataAnnotations;

namespace RentIt.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(
            ApplicationDbContext context,
            IPasswordHasher<ApplicationUser> passwordHasher,
            JwtTokenService jwtTokenService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.ApplicationUsers
                .SingleOrDefaultAsync(u =>
                    u.Email == request.Email.Trim());

            if (user == null ||
                string.IsNullOrEmpty(user.PasswordHash))
                return Unauthorized("Invalid email or password.");

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid email or password.");

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new
            {
                token = token,
                role = user.Role,
                expiresIn = 1800
            });
        }
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}
