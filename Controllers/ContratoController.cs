using LegalAI.Api.Data;
using LegalAI.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratoController : ControllerBase
    {
        private readonly LegalAIDbContext _context;

        public ContratoController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetContratos()
        {
            return await _context.Contratos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contrato>> GetContrato(int id)
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null)
                return NotFound();
            return contrato;
        }

        [HttpPost]
        public async Task<ActionResult<Contrato>> CreateContrato(Contrato contrato)
        {
            _context.Contratos.Add(contrato);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContrato), new { id = contrato.IdContrato }, contrato);
        }
    }
}
