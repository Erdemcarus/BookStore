using Microsoft.AspNetCore.Mvc;
using KitapApi.DbContexts;
using KitapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace KitapApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitapController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KitapController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kitap>>> GetKitaplar()
        {
            return await _context.Kitap.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Kitap>> GetKitap(int id)
        {
            var kitap = await _context.Kitap.FindAsync(id);
            if (kitap == null) return NotFound();
            return kitap;
        }

        [HttpPost]
        public async Task<ActionResult<Kitap>> PostKitap(Kitap kitap)
        {
            _context.Kitap.Add(kitap);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetKitap), new { id = kitap.Id }, kitap);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutKitap(int id, Kitap kitap)
        {
            if (id != kitap.Id) return BadRequest();
            _context.Entry(kitap).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKitap(int id)
        {
            var kitap = await _context.Kitap.FindAsync(id);
            if (kitap == null) return NotFound();
            _context.Kitap.Remove(kitap);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
