
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using RentIt.Models;
using RentIt.Services.Interfaces;
using System.Globalization;
using System.Security.Claims;
using Microsoft.VisualBasic.FileIO;

namespace RentIt.Controllers
{
    public class EquipmentsController : Controller
    {
        private readonly IEquipmentService _equipmentService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EquipmentsController> _logger;

        public EquipmentsController(
            IEquipmentService equipmentService,
            ApplicationDbContext context,
            ILogger<EquipmentsController> logger)
        {
            _equipmentService = equipmentService;
            _context = context;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var query = _context.Equipments
                .Include(e => e.Category)
                .AsQueryable();

            if (User.IsInRole("Owner"))
            {
                int currentUserId = GetCurrentUserId();

                query = query.Where(e =>
                    e.ApplicationUserId == currentUserId);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(e =>
                    e.CategoryId == categoryId.Value);
            }

            var equipments = await query.ToListAsync();

            ViewBag.SelectedCategoryId = categoryId;

            return View(equipments);
        }

        // GET: Equipments/ExportCsv
        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var currentUserId = GetCurrentUserId();

                var equipments = await _context.Equipments
                    .AsNoTracking()
                    .Where(e => e.ApplicationUserId == currentUserId)
                    .ToListAsync();

                var csv = new System.Text.StringBuilder();

                csv.AppendLine(
                    "EquipmentId,Name,Description,DailyRate,DepositAmount,ImageUrl,IsAvailable,CategoryId");

                foreach (var equipment in equipments)
                {
                    csv.AppendLine(string.Join(",",
                        equipment.EquipmentId,
                        $"\"{(equipment.Name ?? "").Replace("\"", "\"\"")}\"",
                        $"\"{(equipment.Description ?? "").Replace("\"", "\"\"")}\"",
                        equipment.DailyRate.ToString(CultureInfo.InvariantCulture),
                        equipment.DepositAmount.ToString(CultureInfo.InvariantCulture),
                        $"\"{(equipment.ImageUrl ?? "").Replace("\"", "\"\"")}\"",
                        equipment.IsAvailable,
                        equipment.CategoryId
                    ));
                }

                var bytes = System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString()))
                    .ToArray();

                return File(bytes, "text/csv", "Equipments.csv");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting equipment CSV.");
                TempData["Error"] = "Unable to export equipment data.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Equipments/ImportCsv
        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportCsv(IFormFile? csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["Error"] = "Please select a CSV file.";
                return RedirectToAction(nameof(Index));
            }

            if (!Path.GetExtension(csvFile.FileName)
                .Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Please upload a CSV file.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var currentUserId = GetCurrentUserId();

                var importedEquipments = new List<Equipment>();

                var existingIds = await _context.Equipments
                    .Select(e => e.EquipmentId)
                    .ToHashSetAsync();

                var categoryIds = await _context.Categories
                    .Select(c => c.CategoryId)
                    .ToHashSetAsync();

                using var parser = new TextFieldParser(
                    csvFile.OpenReadStream());

                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;
                parser.TrimWhiteSpace = false;

                // Skip CSV header
                if (!parser.EndOfData)
                    parser.ReadFields();

                while (!parser.EndOfData)
                {
                    var fields = parser.ReadFields();

                    if (fields == null || fields.Length != 8)
                        continue;

                    // EquipmentId is optional for new records.
                    // Skip the row only when its ID already exists.
                    int.TryParse(fields[0], out var equipmentId);

                    if (equipmentId > 0 &&
                        existingIds.Contains(equipmentId))
                    {
                        continue;
                    }

                    if (!decimal.TryParse(
                            fields[3],
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out var dailyRate) ||
                        !decimal.TryParse(
                            fields[4],
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out var depositAmount) ||
                        !bool.TryParse(fields[6], out var isAvailable) ||
                        !int.TryParse(fields[7], out var categoryId))
                    {
                        continue;
                    }

                    if (!categoryIds.Contains(categoryId))
                        continue;

                    var equipmentName = fields[1].Trim();

                    if (string.IsNullOrWhiteSpace(equipmentName))
                        continue;

                    var equipment = new Equipment
                    {
                        Name = equipmentName,
                        Description = fields[2],
                        DailyRate = dailyRate,
                        DepositAmount = depositAmount,
                        ImageUrl = fields[5],
                        IsAvailable = isAvailable,
                        CategoryId = categoryId,
                        ApplicationUserId = currentUserId
                    };

                    importedEquipments.Add(equipment);

                    // Avoid duplicate IDs within the same CSV.
                    if (equipmentId > 0)
                        existingIds.Add(equipmentId);
                }

                if (importedEquipments.Count == 0)
                {
                    TempData["Error"] =
                        "No new valid equipment records found. Check the CSV data and Category IDs.";

                    return RedirectToAction(nameof(Index));
                }

                await _context.Equipments.AddRangeAsync(
                    importedEquipments);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    $"{importedEquipments.Count} equipment records imported successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing equipment CSV.");

                TempData["Error"] =
                    "Unable to import equipment data. Check the CSV file.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
                return NotFound();

            return View(equipment);
        }

        [HttpGet("/equipments/search")]
        public async Task<IActionResult> Search(
            string? search,
            string? category,
            string? availability)
        {
            var query = _context.Equipments
                .Include(e => e.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    (e.Category != null &&
                     e.Category.Name.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(e =>
                    e.Category != null &&
                    e.Category.Name == category);
            }

            if (availability == "available")
                query = query.Where(e => e.IsAvailable);
            else if (availability == "unavailable")
                query = query.Where(e => !e.IsAvailable);

            var equipments = await query.ToListAsync();

            return PartialView("_EquipmentCards", equipments);
        }

        [Authorize(Roles = "Owner")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name");

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Description,DailyRate,DepositAmount,IsAvailable,CategoryId")]
            Equipment equipment,
            IFormFile? imageFile)
        {
            try
            {
                var imagePath = await SaveEquipmentImageAsync(imageFile);

                if (imagePath == null)
                {
                    ModelState.AddModelError(
                        "imageFile",
                        "Please upload an equipment photo.");
                }
                else
                {
                    equipment.ImageUrl = imagePath;
                    ModelState.Remove(nameof(Equipment.ImageUrl));
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("imageFile", ex.Message);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    equipment.ApplicationUserId = GetCurrentUserId();

                    await _equipmentService.AddAsync(equipment);

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex,
                        "Database error occurred while adding equipment: {EquipmentName}",
                        equipment.Name);

                    ModelState.AddModelError(
                        string.Empty,
                        "Unable to save equipment. Please try again.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Unexpected error occurred while adding equipment: {EquipmentName}",
                        equipment.Name);

                    ModelState.AddModelError(
                        string.Empty,
                        "Something went wrong. Please try again later.");
                }
            }

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
                return NotFound();

            int currentUserId = GetCurrentUserId();

            if (equipment.ApplicationUserId != currentUserId)
                return Forbid();

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("EquipmentId,Name,Description,DailyRate,DepositAmount,IsAvailable,CategoryId")]
            Equipment equipment,
            IFormFile? imageFile)
        {
            if (id != equipment.EquipmentId)
                return NotFound();

            var existing = await _equipmentService.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            int currentUserId = GetCurrentUserId();

            if (existing.ApplicationUserId != currentUserId)
                return Forbid();

            equipment.ApplicationUserId = existing.ApplicationUserId;
            equipment.ImageUrl = existing.ImageUrl;

            ModelState.Remove(nameof(Equipment.ImageUrl));

            try
            {
                var imagePath = await SaveEquipmentImageAsync(imageFile);

                if (imagePath != null)
                    equipment.ImageUrl = imagePath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("imageFile", ex.Message);
            }

            if (ModelState.IsValid)
            {
                await _equipmentService.UpdateAsync(equipment);

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        // GET: Equipments/Delete/5
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
                return NotFound();

            int currentUserId = GetCurrentUserId();

            if (equipment.ApplicationUserId != currentUserId)
                return Forbid();

            return View(equipment);
        }

        // POST: Equipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _equipmentService.GetByIdAsync(id);

            if (equipment == null)
                return NotFound();

            int currentUserId = GetCurrentUserId();

            if (equipment.ApplicationUserId != currentUserId)
                return Forbid();

            await _equipmentService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        // Save uploaded image to wwwroot/uploads/equipment
        private async Task<string?> SaveEquipmentImageAsync(
            IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException(
                    "Image size must be 5 MB or less.");
            }

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(
                imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    "Upload a JPG, PNG, or WEBP image.");
            }

            var folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "equipment");

            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folder, fileName);

            await using (var stream = new FileStream(
                fullPath,
                FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/equipment/{fileName}";
        }

        // Remote validation: Verify equipment name
        [HttpGet("/equipments/verify-name")]
        public async Task<IActionResult> VerifyEquipmentName(
            string name,
            int? equipmentId)
        {
            bool exists = await _context.Equipments.AnyAsync(e =>
                e.Name.ToLower() == name.ToLower() &&
                e.EquipmentId != (equipmentId ?? 0));

            if (exists)
                return Json("Equipment name already exists.");

            return Json(true);
        }
    }
}
