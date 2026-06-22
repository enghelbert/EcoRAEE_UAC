using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Data;

namespace EcoRAEE.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly EcoRAEEContext _context;

        public ReportesController(EcoRAEEContext context)
        {
            _context = context;
        }

        [HttpGet("participantes-por-campaña")]
        public async Task<IActionResult> ParticipantesPorCampaña()
        {
            var resultado = await _context.Campañas
                .Select(c => new {
                    Campaña = c.Nombre,
                    Fecha = c.Fecha,
                    Lugar = c.Lugar,
                    TotalParticipantes = _context.Participantes.Count(p => p.CampañaId == c.Id)
                }).ToListAsync();
            return Ok(resultado);
        }

        [HttpGet("raee-recolectados")]
        public async Task<IActionResult> RAEERecolectados()
        {
            var resultado = await _context.RecoleccionesRAEE
                .GroupBy(r => r.TipoResiduo)
                .Select(g => new {
                    TipoResiduo = g.Key,
                    TotalKg = g.Sum(r => r.CantidadKg),
                    CantidadRegistros = g.Count()
                }).ToListAsync();
            return Ok(resultado);
        }

        [HttpGet("indicadores-impacto")]
        public async Task<IActionResult> IndicadoresImpacto()
        {
            var resultado = new
            {
                TotalCampañas = await _context.Campañas.CountAsync(),
                CampañasActivas = await _context.Campañas.CountAsync(c => c.Estado == "Activa"),
                TotalParticipantes = await _context.Participantes.CountAsync(),
                Estudiantes = await _context.Participantes.CountAsync(p => p.Tipo == "Estudiante"),
                Docentes = await _context.Participantes.CountAsync(p => p.Tipo == "Docente"),
                Ciudadanos = await _context.Participantes.CountAsync(p => p.Tipo == "Ciudadano"),
                TotalRAEEKg = await _context.RecoleccionesRAEE.SumAsync(r => r.CantidadKg),
                TotalMaterialesPublicados = await _context.MaterialesEducativos.CountAsync()
            };
            return Ok(resultado);
        }
    }
}