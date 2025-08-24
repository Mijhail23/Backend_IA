using LegalAI.Api.Data;
using LegalAI.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultaController : ControllerBase
    {
        private readonly LegalAIDbContext _context;

        public ConsultaController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Consulta>> CreateConsulta([FromBody] Consulta consulta)
        {
            consulta.FechaCreacion = DateTime.UtcNow;
            _context.Consultas.Add(consulta);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetConsulta), new { id = consulta.IdConsulta }, consulta);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetConsulta(int id)
        {
            var consulta = await _context.Consultas.FindAsync(id);
            if (consulta == null)
                return NotFound();

            var respuestas = await _context.Respuestas
                .Where(r => r.IdConsulta == id)
                .ToListAsync();

            return new
            {
                Consulta = consulta,
                Respuestas = respuestas
            };
        }
    }
}
