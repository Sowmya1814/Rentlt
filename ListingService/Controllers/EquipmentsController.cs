
using ListingService.Data;
using ListingService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace ListingService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EquipmentsController : ControllerBase
    {
        private readonly ListingServiceDbContext _context;
        private readonly IDistributedCache _cache;

        private const string CacheKey = "equipment-list";

        public EquipmentsController(
            ListingServiceDbContext context,
            IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipment>>> GetEquipments()
        {
            var cachedData = await _cache.GetStringAsync(CacheKey);

            if (cachedData != null)
            {
                Response.Headers["X-Cache"] = "HIT";

                return Ok(JsonSerializer.Deserialize<List<Equipment>>(
                    cachedData));
            }

            var equipments = await _context.Equipments.ToListAsync();

            await _cache.SetStringAsync(
                CacheKey,
                JsonSerializer.Serialize(equipments),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5)
                });

            Response.Headers["X-Cache"] = "MISS";

            return Ok(equipments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Equipment>> GetEquipment(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment == null)
                return NotFound();

            return equipment;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<ActionResult<Equipment>> CreateEquipment(
            Equipment equipment)
        {
            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();

            await _cache.RemoveAsync(CacheKey);

            return CreatedAtAction(
                nameof(GetEquipment),
                new { id = equipment.EquipmentId },
                equipment);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEquipment(
            int id, Equipment equipment)
        {
            if (id != equipment.EquipmentId)
                return BadRequest();

            var exists = await _context.Equipments
                .AnyAsync(e => e.EquipmentId == id);

            if (!exists)
                return NotFound();

            _context.Entry(equipment).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKey);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment == null)
                return NotFound();

            _context.Equipments.Remove(equipment);

            await _context.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKey);

            return NoContent();
        }
    }
}
