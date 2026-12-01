
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using RentIt.Models;
using RentIt.Services;

namespace RentIt.Controllers
{
    [Authorize]
    public class MicroservicesController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly JwtTokenService _jwtTokenService;
        private readonly ApplicationDbContext _context;

        public MicroservicesController(
            IHttpClientFactory clientFactory,
            JwtTokenService jwtTokenService,
            ApplicationDbContext context)
        {
            _clientFactory = clientFactory;
            _jwtTokenService = jwtTokenService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int id))
                return Unauthorized();

            var user = await _context.ApplicationUsers
                .FindAsync(id);

            if (user == null)
                return Unauthorized();

            var token = _jwtTokenService.GenerateToken(user);

            var client = _clientFactory.CreateClient(
                "RentItGateway");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var equipments = await client
                    .GetFromJsonAsync<List<Equipment>>(
                        "api/listing/Equipments");

                return View(equipments ?? new List<Equipment>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Listing service is unavailable.";
                return View(new List<Equipment>());
            }
        }
    }
}
