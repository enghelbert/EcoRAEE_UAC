using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Data;
using EcoRAEE.API.Models;

namespace EcoRAEE.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampañasController : ControllerBase
    {
        private readonly EcoRAEEContext _context;
        private readonly ILogger<CampañasController> _logger;

        public CampañasController(EcoRAEEContext context, ILogger<CampañasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando campañas RAEE.");
            return Ok(await _context.Campañas.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var campaña = await _context.Campañas.FindAsync(id);
            if (campaña == null) return NotFound();
            return Ok(campaña);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Campaña campaña)
        {
            _logger.LogInformation("Registrando campaña: {Nombre}", campaña.Nombre);
            _context.Campañas.Add(campaña);
            await _context.SaveChangesAsync();
            return Ok(campaña);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Campaña campaña)
        {
            if (id != campaña.Id) return BadRequest();
            _context.Entry(campaña).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(campaña);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var campaña = await _context.Campañas.FindAsync(id);
            if (campaña == null) return NotFound();
            _context.Campañas.Remove(campaña);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Campaña eliminada correctamente" });
        }
    }
}