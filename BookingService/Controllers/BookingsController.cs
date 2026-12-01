
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingService.Data;
using BookingService.Models;
using Microsoft.AspNetCore.Authorization;
using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace BookingService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(
            BookingDbContext context,
            IConfiguration configuration,
            ILogger<BookingsController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _context.Bookings.ToListAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(Booking booking)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (booking.EndDate <= booking.StartDate)
                return BadRequest("End date must be after start date.");

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            var connection =
                _configuration["ServiceBus:ConnectionString"];

            if (!string.IsNullOrWhiteSpace(connection))
            {
                try
                {
                    await using var client =
                        new ServiceBusClient(connection);

                    await using var sender =
                        client.CreateSender("booking-created");

                    var message = new ServiceBusMessage(
                        JsonSerializer.Serialize(booking))
                    {
                        Subject = "BookingCreated",
                        ContentType = "application/json",
                        MessageId = $"booking-{booking.BookingId}"
                    };

                    await sender.SendMessageAsync(message);

                    _logger.LogInformation(
                        "BookingCreated event published: {Id}",
                        booking.BookingId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Booking saved but event publishing failed.");
                }
            }
            else
            {
                _logger.LogWarning(
                    "Service Bus not configured. Event not published.");
            }

            return CreatedAtAction(
                nameof(GetBooking),
                new { id = booking.BookingId },
                booking);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(
            int id, Booking booking)
        {
            if (id != booking.BookingId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (booking.EndDate <= booking.StartDate)
                return BadRequest("End date must be after start date.");

            if (!await _context.Bookings.AnyAsync(
                b => b.BookingId == id))
                return NotFound();

            _context.Entry(booking).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
