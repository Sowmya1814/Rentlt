
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentIt.Models;

namespace RentIt.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }

        // Display logged-in user's profile
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.ApplicationUserId == userId);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // Display edit profile form
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.ApplicationUserId == userId);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // Save profile changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [Required, StringLength(100)] string fullName,
            [Required, EmailAddress, StringLength(150)] string email,
            [Phone, StringLength(15)] string? phoneNumber)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.ApplicationUserId == userId);

            if (user == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.FullName = fullName;
                ViewBag.Email = email;
                ViewBag.PhoneNumber = phoneNumber;
                return View(user);
            }

            user.FullName = fullName.Trim();
            user.Email = email.Trim();
            user.PhoneNumber = phoneNumber?.Trim();

            await _context.SaveChangesAsync();

            TempData["ProfileSuccess"] = "Profile updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
