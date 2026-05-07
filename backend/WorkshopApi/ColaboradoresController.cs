using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopApi.Models;
using WorkshopApi.Data;
using WorkshopApi.DTOs;

namespace WorkshopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColaboradoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ColaboradoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Colaboradores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Colaborador>>> GetColaboradores()
        {
            return await _context.Colaboradores.ToListAsync();
        }

        // GET: api/Colaboradores/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Colaborador>> GetColaborador(int id)
        {
            var colaborador = await _context.Colaboradores.FindAsync(id);

            if (colaborador == null)
                return NotFound();

            return colaborador;
        }

        // POST: api/Colaboradores
        [HttpPost]
        public async Task<ActionResult<Colaborador>> CreateColaborador(Colaborador colaborador)
        {
            _context.Colaboradores.Add(colaborador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetColaborador), new { id = colaborador.Id }, colaborador);
        }

        // PUT: api/Colaboradores/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateColaborador(int id, Colaborador colaborador)
        {
            if (id != colaborador.Id)
                return BadRequest();

            _context.Entry(colaborador).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Colaboradores/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteColaborador(int id)
        {
            var colaborador = await _context.Colaboradores
                .Include(c => c.ColaboradorWorkshops)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (colaborador == null)
                return NotFound();

            // Remove relacionamentos primeiro
            _context.ColaboradorWorkshops.RemoveRange(colaborador.ColaboradorWorkshops);

            // Remove colaborador
            _context.Colaboradores.Remove(colaborador);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Colaboradores/{id}/workshops
        [HttpGet("{id}/workshops")]
        public async Task<IActionResult> GetWorkshops(int id)
        {
            var colaborador = await _context.Colaboradores
                .Include(c => c.ColaboradorWorkshops)
                .ThenInclude(cw => cw.Workshop)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (colaborador == null)
                return NotFound();

            var workshops = colaborador.ColaboradorWorkshops
                .Select(cw => new WorkshopDto
                {
                    Id = cw.Workshop.Id,
                    Nome = cw.Workshop.Nome
                })
                .ToList();

            return Ok(workshops);
        }
    }
}