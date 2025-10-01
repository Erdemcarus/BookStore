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
    public class FavoriController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FavoriController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Favori>>> GetFavoriler()
        {
            return await _context.Favoriler.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Favori>> GetFavori(int id)
        {
            var favori = await _context.Favoriler.FindAsync(id);
            if (favori == null)
            {
                return NotFound();
            }
            return favori;
        }

        [HttpPost]
        public async Task<ActionResult<Favori>> PostFavori(Favori favori)
        {
            _context.Favoriler.Add(favori);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetFavori), new { id = favori.Id }, favori);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFavori(int id, Favori favori)
        {
            if (id != favori.Id)
            {
                return BadRequest();
            }

            _context.Entry(favori).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavori(int id)
        {
            var favori = await _context.Favoriler.FindAsync(id);
            if (favori == null)
            {
                return NotFound();
            }

            _context.Favoriler.Remove(favori);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
