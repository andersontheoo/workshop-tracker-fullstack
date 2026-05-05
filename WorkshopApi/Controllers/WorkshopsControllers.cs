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
            return await _context.Workshops.ToListAsync();
        }

        // GET: api/workshops/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Workshop>> GetWorkshop(int id)
        {
            // Usamos Include e ThenInclude para trazer os colaboradores vinculados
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

            _context.Entry(workshop).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/workshops/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkshop(int id)
        {
            var workshop = await _context.Workshops.FindAsync(id);

            if (workshop == null)
                return NotFound();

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
    }
}