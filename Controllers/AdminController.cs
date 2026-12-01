using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentIt.Models;

namespace RentIt.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.ApplicationUsers.CountAsync();

            ViewBag.TotalOwners = await _context.ApplicationUsers
                .CountAsync(u => u.Role == "Owner");

            ViewBag.TotalRenters = await _context.ApplicationUsers
                .CountAsync(u => u.Role == "Renter");

            ViewBag.TotalEquipment = await _context.Equipments.CountAsync();

            ViewBag.TotalBookings = await _context.Bookings.CountAsync();

            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.ApplicationUsers
                .AsNoTracking()
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> Equipments()
        {
            var equipments = await _context.Equipments
                .Include(e => e.Category)
                .Include(e => e.Owner)
                .AsNoTracking()
                .OrderBy(e => e.Name)
                .ToListAsync();

            return View(equipments);
        }

        public async Task<IActionResult> Categories()
{
    var categories = await _context.Categories
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .ToListAsync();

    return View(categories);
}
    }
}