using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopApi.Data;
using WorkshopApi.Models;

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

    // POST: api/workshops
    [HttpPost]
    public async Task<ActionResult<Workshop>> CreateWorkshop(Workshop workshop)
    {
        _context.Workshops.Add(workshop);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetWorkshops), new { id = workshop.Id }, workshop);
    }

    // PUT: api/workshops/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWorkshop(int id, Workshop workshop)
    {
        if (id != workshop.Id)
            return BadRequest();

        _context.Entry(workshop).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/workshops/5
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

    [HttpGet("{id}")]
    public async Task<ActionResult<Workshop>> GetWorkshop(int id)
    {
    var workshop = await _context.Workshops.FindAsync(id);

    if (workshop == null)
        return NotFound();

    return workshop;
    }
}