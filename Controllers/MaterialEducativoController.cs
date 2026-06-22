using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Data;
using EcoRAEE.API.Models;

namespace EcoRAEE.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaterialEducativoController : ControllerBase
    {
        private readonly EcoRAEEContext _context;

        public MaterialEducativoController(EcoRAEEContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? tipo)
        {
            var query = _context.MaterialesEducativos.AsQueryable();
            if (!string.IsNullOrEmpty(tipo))
                query = query.Where(m => m.Tipo == tipo);
            return Ok(await query.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var m = await _context.MaterialesEducativos.FindAsync(id);
            if (m == null) return NotFound();
            return Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Post(MaterialEducativo material)
        {
            _context.MaterialesEducativos.Add(material);
            await _context.SaveChangesAsync();
            return Ok(material);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _context.MaterialesEducativos.FindAsync(id);
            if (m == null) return NotFound();
            _context.MaterialesEducativos.Remove(m);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Material eliminado" });
        }
    }
}