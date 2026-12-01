
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DepositService.Data;
using DepositService.Models;
using Microsoft.AspNetCore.Authorization;

namespace DepositService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DepositsController : ControllerBase
    {
        private readonly DepositDbContext _context;

        public DepositsController(DepositDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDeposits()
        {
            return Ok(await _context.Deposits.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeposit(int id)
        {
            var deposit = await _context.Deposits.FindAsync(id);

            if (deposit == null)
                return NotFound();

            return Ok(deposit);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDeposit(Deposit deposit)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Deposits.Add(deposit);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetDeposit),
                new { id = deposit.DepositId },
                deposit);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeposit(int id, Deposit deposit)
        {
            if (id != deposit.DepositId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _context.Deposits.AnyAsync(d => d.DepositId == id))
                return NotFound();

            _context.Entry(deposit).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeposit(int id)
        {
            var deposit = await _context.Deposits.FindAsync(id);

            if (deposit == null)
                return NotFound();

            _context.Deposits.Remove(deposit);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
