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
        private readonly IConfiguration _configuration;

        public MicroservicesController(
            IHttpClientFactory clientFactory,
            JwtTokenService jwtTokenService,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _clientFactory = clientFactory;
            _jwtTokenService = jwtTokenService;
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            return await LoadData<Equipment>(
                "api/listing/Equipments", "Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Bookings()
        {
            return await LoadData<BookingDto>(
                "api/booking/Bookings", "Bookings");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deposits()
        {
            return await LoadData<DepositDto>(
                "api/deposit/Deposits", "Deposits");
        }

        private async Task<IActionResult> LoadData<T>(
            string endpoint, string viewName)
        {
            if (!_configuration.GetValue<bool>("FeatureManagement:MicroservicesDashboard", true))
                return NotFound("Microservices Dashboard is disabled.");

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
                using var response = await client.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        $"API request failed: {(int)response.StatusCode}";

                    return View(viewName, new List<T>());
                }

                var data = await response.Content
                    .ReadFromJsonAsync<List<T>>();

                return View(viewName, data ?? new List<T>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Microservice is unavailable.";
                return View(viewName, new List<T>());
            }
            catch (TaskCanceledException)
            {
                ViewBag.Error = "API request timed out.";
                return View(viewName, new List<T>());
            }
        }
    }
}
