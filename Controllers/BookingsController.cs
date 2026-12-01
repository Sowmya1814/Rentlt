
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentIt.Models;
using System.Text.Json;
namespace RentIt.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // RENTER: Display booking form
        [Authorize(Roles = "Renter")]
        [HttpGet]
        public async Task<IActionResult> Create(int equipmentId, bool fromCart = false)
        {
            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);

            if (equipment == null)
                return NotFound();

            if (!equipment.IsAvailable)
            {
                TempData["BookingError"] =
                    "This equipment is currently unavailable.";

                return RedirectToAction(
                    "Details", "Equipments",
                    new { id = equipmentId });
            }

            ViewBag.Equipment = equipment;
            ViewBag.FromCart = fromCart;

            return View(new Booking
            {
                EquipmentId = equipmentId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        // RENTER: Submit booking request
        [Authorize(Roles = "Renter")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int equipmentId,
            DateTime startDate,
            DateTime endDate,
             bool fromCart = false)
        {
            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);

            if (equipment == null)
                return NotFound();

            ViewBag.Equipment = equipment;
            ViewBag.FromCart = fromCart;

            if (!equipment.IsAvailable)
                ModelState.AddModelError("",
                    "This equipment is unavailable.");

            if (startDate.Date < DateTime.Today)
                ModelState.AddModelError(nameof(startDate),
                    "Start date cannot be in the past.");

            if (endDate.Date < startDate.Date)
                ModelState.AddModelError(nameof(endDate),
                    "End date must be on or after the start date.");

            if (ModelState.IsValid)
            {
                var hasConflict = await _context.Bookings.AnyAsync(b =>
                    b.EquipmentId == equipmentId &&
                    (b.Status == "Pending" ||
                     b.Status == "Approved" ||
                     b.Status == "Confirmed") &&
                    b.StartDate <= endDate.Date &&
                    b.EndDate >= startDate.Date);

                if (hasConflict)
                    ModelState.AddModelError("",
                        "This equipment is already booked for these dates.");
            }

            if (!ModelState.IsValid)
            {
                return View(new Booking
                {
                    EquipmentId = equipmentId,
                    StartDate = startDate,
                    EndDate = endDate
                });
            }

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId))
            {
                return Forbid();
            }

            int days = (endDate.Date - startDate.Date).Days + 1;

            var booking = new Booking
            {
                EquipmentId = equipmentId,
                ApplicationUserId = userId,
                StartDate = startDate.Date,
                EndDate = endDate.Date,
                TotalAmount = equipment.DailyRate * days,
                DepositAmount = equipment.DepositAmount,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            if (fromCart)
            {
                const string CartSessionKey = "RentItCart";

                var cartData = HttpContext.Session.GetString(CartSessionKey);

                if (!string.IsNullOrEmpty(cartData))
                {
                    var cartIds = JsonSerializer.Deserialize<List<int>>(cartData)
                                ?? new List<int>();

                    cartIds.Remove(equipmentId);

                    HttpContext.Session.SetString(
                        CartSessionKey,
                        JsonSerializer.Serialize(cartIds));
                }
            }

            TempData["BookingSuccess"] =
                "Your booking request was submitted successfully.";

            return RedirectToAction(nameof(MyBookings));
        }

        // RENTER: View own bookings
        [Authorize(Roles = "Renter")]
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId))
            {
                return Forbid();
            }

            var bookings = await _context.Bookings
                .Include(b => b.Equipment)
                .Where(b => b.ApplicationUserId == userId)
                .OrderByDescending(b => b.BookingId)
                .ToListAsync();

            return View(bookings);
        }

        // OWNER: View booking requests for own equipment
        [Authorize(Roles = "Owner")]
        [HttpGet]
        public async Task<IActionResult> ManageBookings()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            var bookings = await _context.Bookings
                .Include(b => b.Equipment)
                .Include(b => b.ApplicationUser)
                .Where(b => b.Equipment != null &&
                            b.Equipment.ApplicationUserId == ownerId)
                .OrderByDescending(b => b.BookingId)
                .ToListAsync();

            return View(bookings);
        }

        // OWNER: Approve booking request
        [Authorize(Roles = "Owner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int bookingId)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            var booking = await _context.Bookings
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Equipment == null ||
                booking.Equipment.ApplicationUserId != ownerId)
            {
                return Forbid();
            }

            if (booking.Status != "Pending")
            {
                TempData["BookingError"] =
                    "Only pending booking requests can be approved.";

                return RedirectToAction(nameof(ManageBookings));
            }

            var hasConflict = await _context.Bookings.AnyAsync(b =>
                b.BookingId != bookingId &&
                b.EquipmentId == booking.EquipmentId &&
                (b.Status == "Approved" || b.Status == "Confirmed") &&
                b.StartDate <= booking.EndDate &&
                b.EndDate >= booking.StartDate);

            if (hasConflict)
            {
                TempData["BookingError"] =
                    "Another booking has already been approved for these dates.";

                return RedirectToAction(nameof(ManageBookings));
            }

            booking.Status = "Approved";

            await _context.SaveChangesAsync();

            TempData["BookingSuccess"] =
                "Booking request approved successfully.";

            return RedirectToAction(nameof(ManageBookings));
        }

        // OWNER: Reject booking request
        [Authorize(Roles = "Owner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int bookingId)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            var booking = await _context.Bookings
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Equipment == null ||
                booking.Equipment.ApplicationUserId != ownerId)
            {
                return Forbid();
            }

            if (booking.Status != "Pending")
            {
                TempData["BookingError"] =
                    "Only pending booking requests can be rejected.";

                return RedirectToAction(nameof(ManageBookings));
            }

            booking.Status = "Rejected";

            await _context.SaveChangesAsync();

            TempData["BookingSuccess"] =
                "Booking request rejected.";

            return RedirectToAction(nameof(ManageBookings));
        }
    }
}
