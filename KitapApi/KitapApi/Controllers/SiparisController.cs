using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitapApi.DbContexts;
using KitapApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KitapApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparisController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SiparisController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Siparis>>> GetSiparisler()
        {
            return await _context.Siparisler.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Siparis>> GetSiparis(int id)
        {
            var siparis = await _context.Siparisler.FindAsync(id);
            if (siparis == null)
            {
                return NotFound();
            }
            return siparis;
        }

        [HttpPost]
        public async Task<ActionResult<Siparis>> PostSiparis(Siparis siparis)
        {
            _context.Siparisler.Add(siparis);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSiparis), new { id = siparis.Id }, siparis);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutSiparis(int id, Siparis siparis)
        {
            if (id != siparis.Id)
            {
                return BadRequest();
            }

            _context.Entry(siparis).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSiparis(int id)
        {
            var siparis = await _context.Siparisler.FindAsync(id);
            if (siparis == null)
            {
                return NotFound();
            }

            _context.Siparisler.Remove(siparis);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
