using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Data;
using EcoRAEE.API.Models;

namespace EcoRAEE.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantesController : ControllerBase
    {
        private readonly EcoRAEEContext _context;
        private readonly ILogger<ParticipantesController> _logger;

        public ParticipantesController(EcoRAEEContext context, ILogger<ParticipantesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? campañaId)
        {
            var query = _context.Participantes.Include(p => p.Campaña).AsQueryable();
            if (campañaId.HasValue)
                query = query.Where(p => p.CampañaId == campañaId.Value);
            return Ok(await query.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.Participantes.Include(x => x.Campaña).FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Participante participante)
        {
            _logger.LogInformation("Registrando participante: {Nombres}", participante.Nombres);
            _context.Participantes.Add(participante);
            await _context.SaveChangesAsync();
            return Ok(participante);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Participantes.FindAsync(id);
            if (p == null) return NotFound();
            _context.Participantes.Remove(p);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Participante eliminado" });
        }
    }
}