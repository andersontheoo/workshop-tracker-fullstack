using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopApi.Data;
using WorkshopApi.Models;
using WorkshopApi.DTOs;

namespace WorkshopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkshopsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/workshops
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Workshop>>> GetWorkshops()
        {
            return await _context.Workshops
                .Include(w => w.ColaboradorWorkshops)
                    .ThenInclude(cw => cw.Colaborador)
                .ToListAsync();
        }

        // GET: api/workshops/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Workshop>> GetWorkshop(int id)
        {
            var workshop = await _context.Workshops
                .Include(w => w.ColaboradorWorkshops)
                    .ThenInclude(cw => cw.Colaborador)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workshop == null)
                return NotFound();

            return workshop;
        }

        // POST: api/workshops
        [HttpPost]
        public async Task<ActionResult<Workshop>> CreateWorkshop(Workshop workshop)
        {
            _context.Workshops.Add(workshop);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkshop), new { id = workshop.Id }, workshop);
        }

        // PUT: api/workshops/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkshop(int id, Workshop workshop)
        {
            if (id != workshop.Id)
                return BadRequest();

            var existingWorkshop = await _context.Workshops.FindAsync(id);

            if (existingWorkshop == null)
                return NotFound();

            existingWorkshop.Nome = workshop.Nome;
            existingWorkshop.DataRealizacao = workshop.DataRealizacao;
            existingWorkshop.Descricao = workshop.Descricao;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/workshops/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkshop(int id)
        {
            var workshop = await _context.Workshops
                .Include(w => w.ColaboradorWorkshops)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workshop == null)
                return NotFound();

            _context.ColaboradorWorkshops.RemoveRange(workshop.ColaboradorWorkshops);
            _context.Workshops.Remove(workshop);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/workshops/{id}/colaboradores
        [HttpGet("{id}/colaboradores")]
        public async Task<IActionResult> GetColaboradores(int id)
        {
            var workshop = await _context.Workshops
                .Include(w => w.ColaboradorWorkshops)
                .ThenInclude(cw => cw.Colaborador)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workshop == null)
                return NotFound();

            var colaboradores = workshop.ColaboradorWorkshops
                .Select(cw => new ColaboradorDto
                {
                    Id = cw.Colaborador.Id,
                    Nome = cw.Colaborador.Nome
                })
                .ToList();

            return Ok(colaboradores);
        }

        // POST: api/workshops/{workshopId}/colaboradores/{colaboradorId}
        [HttpPost("{workshopId}/colaboradores/{colaboradorId}")]
        public async Task<IActionResult> AddColaborador(int workshopId, int colaboradorId)
        {
            var workshop = await _context.Workshops.FindAsync(workshopId);
            if (workshop == null)
                return NotFound("Workshop não encontrado");

            var colaborador = await _context.Colaboradores.FindAsync(colaboradorId);
            if (colaborador == null)
                return NotFound("Colaborador não encontrado");

            var exists = await _context.ColaboradorWorkshops
                .AnyAsync(cw => cw.WorkshopId == workshopId && cw.ColaboradorId == colaboradorId);

            if (exists)
                return BadRequest("Colaborador já está neste workshop");

            var relacao = new ColaboradorWorkshop
            {
                WorkshopId = workshopId,
                ColaboradorId = colaboradorId
            };

            _context.ColaboradorWorkshops.Add(relacao);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // DELETE: api/workshops/{workshopId}/colaboradores/{colaboradorId}
        [HttpDelete("{workshopId}/colaboradores/{colaboradorId}")]
        public async Task<IActionResult> RemoveColaborador(int workshopId, int colaboradorId)
        {
            var relacao = await _context.ColaboradorWorkshops
                .FirstOrDefaultAsync(cw => cw.WorkshopId == workshopId && cw.ColaboradorId == colaboradorId);

            if (relacao == null)
                return NotFound();

            _context.ColaboradorWorkshops.Remove(relacao);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}