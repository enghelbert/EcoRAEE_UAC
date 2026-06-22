using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Data;
using EcoRAEE.API.Models;

namespace EcoRAEE.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecoleccionRAEEController : ControllerBase
    {
        private readonly EcoRAEEContext _context;

        public RecoleccionRAEEController(EcoRAEEContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? campañaId)
        {
            var query = _context.RecoleccionesRAEE.Include(r => r.Campaña).AsQueryable();
            if (campañaId.HasValue)
                query = query.Where(r => r.CampañaId == campañaId.Value);
            return Ok(await query.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post(RecoleccionRAEE recoleccion)
        {
            _context.RecoleccionesRAEE.Add(recoleccion);
            await _context.SaveChangesAsync();
            return Ok(recoleccion);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _context.RecoleccionesRAEE.FindAsync(id);
            if (r == null) return NotFound();
            _context.RecoleccionesRAEE.Remove(r);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Registro eliminado" });
        }
    }
}