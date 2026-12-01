using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using RentIt.Models;

namespace RentIt.Controllers
{
    [Authorize(Roles = "Renter")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "RentItCart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Cart
        public async Task<IActionResult> Index()
        {
            var cartIds = GetCartItems();

            var equipments = await _context.Equipments
                .Include(e => e.Category)
                .Where(e => cartIds.Contains(e.EquipmentId))
                .ToListAsync();

            return View(equipments);
        }

        // Add Equipment to Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int equipmentId)
        {
            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);

            if (equipment == null || !equipment.IsAvailable)
            {
                TempData["CartMessage"] = "This equipment is not available.";
                return RedirectToAction("Index", "Equipments");
            }

            var cartIds = GetCartItems();

            if (!cartIds.Contains(equipmentId))
            {
                cartIds.Add(equipmentId);
                SaveCartItems(cartIds);
                TempData["CartMessage"] = "Equipment added to your cart.";
            }
            else
            {
                TempData["CartMessage"] = "This equipment is already in your cart.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Remove Equipment from Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int equipmentId)
        {
            var cartIds = GetCartItems();

            cartIds.Remove(equipmentId);
            SaveCartItems(cartIds);

            TempData["CartMessage"] = "Equipment removed from your cart.";

            return RedirectToAction(nameof(Index));
        }

        private List<int> GetCartItems()
        {
            var cartData = HttpContext.Session.GetString(CartSessionKey);

            return string.IsNullOrEmpty(cartData)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(cartData) ?? new List<int>();
        }

        private void SaveCartItems(List<int> cartIds)
        {
            HttpContext.Session.SetString(
                CartSessionKey,
                JsonSerializer.Serialize(cartIds));
        }
    }
}